using Furion;
using Furion.DatabaseAccessor;
using Furion.DatabaseAccessor.Extensions;
using Furion.DependencyInjection;
using Furion.EventBus;
using Furion.FriendlyException;
using LL.Refound.Cainiao.Core;
using LL.Refound.Cainiao.Core.Service;
using LL.Refound.Cainiao.Entity;
using LL.Refound.Core;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using Serilog;
using StackExchange.Profiling.Internal;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using UAParser;

namespace LL.Refound.Cainiao.Application.Service
{
    [ApiDescriptionSettings(Name = "Cn", Order = 151)]
    public class CNOpenApiService : BaseController, ITransient
    {
        private ICNService _cNService;
        private IPackageHKService _packageService;
        private IParcelHZLocalService _parcelHZLocalService;
        private ISysCacheService _sysCacheService;
        private readonly IRepository<HKStockParcel> _repository;
        private readonly IOptions<SystemConfigOption> _option;
        private readonly IEventPublisher _eventPublisher;
        private readonly ICNParcelService _cNParcelService;
        public CNOpenApiService(IRepository<HKStockParcel> repository, ICNService cNService, IPackageHKService packageHKService, IParcelHZLocalService parcelHZLocalService, ISysCacheService sysCacheService,ICNParcelService cNParcelService, IEventPublisher eventPublisher, IOptions<SystemConfigOption> option)
        {
            _repository = repository;
            _cNService = cNService;
            _packageService = packageHKService;
            _parcelHZLocalService = parcelHZLocalService;
            _sysCacheService = sysCacheService;
            _option = option;
            _eventPublisher = eventPublisher;
            _cNParcelService = cNParcelService;
        }


        static ConcurrentQueue<string> concurrentQueue = new ConcurrentQueue<string>();

        [HttpPost("Link")]
        [AllowAnonymous]
        [ServiceFilter(typeof(CainiaoFilterAttribute))]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<CNContentResult> Ling([FromForm] CNAPIBaseRequestDto input)
        {
            // 这里如果菜鸟并发推送数据太多，会造成系统处理不过来，宕机。处理方式：这个采用redis，将菜鸟推送过来的数据先记录到redis的list中，然后异步去消费list中的数据(消费时，如果有处理失败的，可以记录到数据库中，可以添加一个页面展示这个数据，人工可删除，这样能精确的知道哪些数据处理失败)。

            CNAPIBaseResponseDto result = new CNAPIBaseResponseDto();

            CNApiLog log = new CNApiLog();
            log.RequestTime = DateTime.UtcNow;
            log.RequestReport = JsonConvert.SerializeObject(input);
            log.Method = input.msg_type;
            log.CNApiDirectionStatus = CNApiDirectionStatus.C2L;
            log.Warehouse = "HZ";
            try
            {
                if (!_cNService.Valid(input))
                {
                    throw Oops.Oh(ErrorCode.DSC1001);
                }

                //var confirmResult = input.logistics_interface.Adapt<ReceiveCNConfirmedInput>();
                if (input.msg_type == CNApiMethod.ReceiveHKConfimed)
                {
                    await Scoped.Create(async (_, scope) =>
                    {
                        var confirmResultABC = JsonConvert.DeserializeObject<ReceiveHKBatchConfirmedInput>(input.logistics_interface);

                        var service = scope.ServiceProvider.GetService(typeof(IPackageHKService)) as IPackageHKService;
                        await service.DoReceiveConfirmed(confirmResultABC);
                        log.TrackingNo = confirmResultABC?.batchNo;
                    });

                    //await _packageService.DoReceiveConfirmed(confirmResult);
                }
                else if (input.msg_type == CNApiMethod.ReceiveHZConfimed)
                {
                    var confirmResult = JsonConvert.DeserializeObject<ReceiveHZConfirmedInput>(input.logistics_interface);
                    var parcel = await _parcelHZLocalService.DoReceiveConfirmed(confirmResult);
                    log.TrackingNo = parcel.TrackingNo;
                }
                else if (input.msg_type == CNApiMethod.ReceiveOrderInfo)
                {
                    //针对菜鸟推送信息并发过高，导致服务器处理不过来，宕机的问题。解决方式：同步数据记录缓存，异步处理数据
                    //1：先尝试redis
                    try
                    {
                        var cacheData = GetLogData();
                        cacheData.Add("logistics_interface", input.logistics_interface);
                        concurrentQueue.Enqueue(JsonConvert.SerializeObject(cacheData));
                        Log.Information("菜鸟推送订单信息，存本地队列成功");
                        result.success = true;
                        return new CNContentResult() { StatusCode = 200, IsCache = true, Content = JsonConvert.SerializeObject(result) };


                        /*var flag = await _sysCacheService.LPush(CNApiMethod.ReceiveOrderInfo, JsonConvert.SerializeObject(cacheData), false);
                        if (flag)
                        {
                            Log.Error("uuid = " + uuid + " >> 存redis缓存成功");
                            result.success = true;
                            return new CNContentResult() { StatusCode = 200, IsCache = true, Content = JsonConvert.SerializeObject(result) };
                        }
                        Log.Error("uuid = " + uuid + " >> 存redis缓存失败");*/
                        //存入失败,走原逻辑
                    }
                    catch (Exception ex)
                    {
                        //redis 存储失败，继续向下走
                        Log.Error("菜鸟推送订单信息，存本地队列异常：" + ex.Message);
                    }

                    //缓存 无法使用  使用原来的方式
                    await Scoped.Create(async (_, scope) =>
                    {
                        Log.Information("菜鸟推送订单信息，存本地队列失败：开始走原逻辑");
                        var service = scope.ServiceProvider.GetService(typeof(IParcelHKCNNotifyService)) as IParcelHKCNNotifyService;
                        var parcel = await service.ReceiveOrderInfo(input.logistics_interface);
                        log.TrackingNo = parcel.CnOrderInfo.trackingNumber;
                    });
                }
                else if (input.msg_type == CNApiMethod.ReceiveOrderProcessCodeInfo)
                {
                    await Scoped.Create(async (_, scope) =>
                    {
                        //var confirmResultABC = JsonConvert.DeserializeObject<ReceiveHKBatchConfirmedInput>(input.logistics_interface);

                        var service = scope.ServiceProvider.GetService(typeof(IParcelHKCNNotifyService)) as IParcelHKCNNotifyService;
                        var parcel = await service.ReceiveOrderProcessCode(input.logistics_interface);
                        log.TrackingNo = parcel.CnOrderInfo.trackingNumber;
                    });
                }
                else
                {
                    throw new Exception("不支持的方法");
                }

                log.CNApiStatus = CNApiStatus.Success;
                log.Success = true;
                result.success = true;
            }
            catch (AppFriendlyException ex)
            {
                log.Note = ex.Message;
                log.CNApiStatus = CNApiStatus.Fail;
                log.Success = false;
                result.success = false;
                result.errorCode = ex.ErrorCode.ToString();
                result.errorMsg = ex.ErrorMessage.ToString();
            }
            catch (Exception ex)
            {
                log.Note = ex.Message;
                log.CNApiStatus = CNApiStatus.Fail;
                log.Success = false;
                result.success = false;
                result.errorCode = "1024";
                result.errorMsg = "内部异常";//ex.Message替换错误 替换成内部异常
            }
            log.ResponseTime = DateTime.UtcNow;
            log.ResponseReport = JsonConvert.SerializeObject(result);
            //var confirmPackage =
            log.Insert();
            return new CNContentResult() { StatusCode = 200, Content = JsonConvert.SerializeObject(result) };
        }

        [HttpPost("Test")]
        [AllowAnonymous]
        public async Task<string> CnApiTest(CNAPITestDto input)
        {
            switch (input.MethodType)
            {
                case "0":
                    {
                        return await _cNService.GetStrScanHKCNParcel(new L2CRequestParcelTrackings()
                        {
                            trackingNumber = input.TrackingNo,
                            opCode = "0",
                            opTime = DateTime.Now
                        });
                    }
                case "1":
                    var parcel = _repository.Include(r => r.CNParcel).Where(r => r.TrackingNo == input.TrackingNo).FirstOrDefault();

                    return await _cNService.GetStrScanHKCNParcelSecond(new L2CRequestParcelSecond()
                    {
                        logisticsOrderCode = parcel.CNParcel.CnOrderInfo.logisticsOrderCode,
                        trackingNumber = parcel.CNParcel.CnOrderInfo.trackingNumber,
                        opCode = "0",
                        opTime = DateTime.Now
                    });
                default: return await Task.FromResult("系统未实现改方法");
            }
        }


        /// <summary>
        /// 重新执行菜鸟推送给乐链的 包裹信息任务
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("dotest")]
        [AllowAnonymous]
        [NonAction]
        public async Task dotest()
        {
            Serilog.Log.Information("开始执行修复");
            var lists = _repository.Change<CNApiLog>().Where(r => r.CreatedTime < DateTimeOffset.Now && r.Method == CNApiMethod.ReceiveOrderInfo && r.Success == true).ToList();
            Serilog.Log.Information($"总共有{lists.Count}条数据需要处理");
            int i = 0;
            foreach (var log in lists)
            {
                try
                {
                    await Scoped.Create(async (_, scope) =>
                    {
                        //var confirmResultABC = JsonConvert.DeserializeObject<ReceiveHKBatchConfirmedInput>(input.logistics_interface);

                        var service = scope.ServiceProvider.GetService(typeof(IParcelHKCNNotifyService)) as IParcelHKCNNotifyService;

                        var input = log.RequestReport.ToObject<CNAPIBaseRequestDto>();

                        var parcel = await service.ReDoReceiveOrderInfo(input.logistics_interface);
                        log.TrackingNo = parcel.CnOrderInfo.trackingNumber;
                    });
                    i++;

                }
                catch
                {
                }
            }
            Serilog.Log.Information($"{i}个数据处理成功");
        }


        /// <summary>
        /// 异步执行推送本地缓存到redis
        /// </summary>
        /// <returns></returns>
        [ManualCommit]
        public async Task SendLocalDataToReids()
        {
            //使用无限循环去持续消费本地缓存中的菜鸟通知数据
            List<string> data = new List<string>();
            string temp;

            while (true)
            {
                try
                {
                    while (concurrentQueue.TryDequeue(out temp))
                    {
                        data.Add(temp);

                        if (data.Count == 500)
                        {
                            await sendOrdDealdata(data);
                        }
                    }

                    await sendOrdDealdata(data);

                    Thread.Sleep(200);
                }
                catch (Exception ex)
                {

                }
            }

        }


        private async Task sendOrdDealdata(List<string> datas)
        {
            if (datas.Count == 0)
            {
                return;
            }
            Log.Information("队列数据开始存redis缓存");
            try
            {
                var flag = await _sysCacheService.LPushBatch(CNApiMethod.ReceiveOrderInfo, datas.ToArray(), false);
                if (flag)
                {
                    Log.Information("本地队列数据，存redis缓存成功");

                    datas.Clear();

                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Error("队列数据存Redis缓存异常, 发企业微信通知 >> " + ex.Message);

                WXAINotice(ex.Message);
            }


            //走本地处理数据
            foreach (var data in datas)
            {
                await DealData(data);
            }

            datas.Clear();
        }

        /// <summary>
        /// 异步执行菜鸟推送订单
        /// </summary>
        /// <returns></returns>
        [ManualCommit]
        public async Task CNReceiveOrderInfoExecute()
        {
            //使用无限循环去持续消费缓存中的菜鸟通知数据
            while (true)
            {
                PrintLog("StartProcessingCNData", "开始消费Redis中菜鸟推送的订单", 10 * 60);

                string dataStr = null; //待消费数据
                try
                {
                    //从缓存中取数据
                    var isConnectd = await _sysCacheService.IsConnect();
                    if (isConnectd)
                    {
                        dataStr = await _sysCacheService.RPop(CNApiMethod.ReceiveOrderInfo);

                        if (dataStr == null)
                        {
                            PrintLog("EmptyData", "Redis中没有需要消费的数据，等待一段时间之后重试", 5 * 60);

                            //缓存中没有数据时，休眠时间30秒
                            Thread.Sleep(30 * 1000);
                        }
                        else
                        {
                            PrintLog("AvailableData", "Redis缓存获取数据成功，开始处理业务", 10 * 60);

                            await DealData(dataStr);
                        }
                    }
                    else
                    {
                        Log.Error("连接Redis失败，无法消费Redis数据，发企业微信通知");
                        WXAINotice("无法连接Redis服务器", false);
                        Thread.Sleep(5 * 60 * 1000);
                    }
                }
                catch (Exception ex)
                {
                    WXAINotice(ex.Message, false);
                    if (!string.IsNullOrEmpty(dataStr))
                    {
                        Log.Error("Redis缓存获取数据成功，处理业务异常，数据重新存入缓存，等待处理 >> " + ex.Message);
                        //针对消费失败的，重新存入缓存
                        try
                        {
                            await _sysCacheService.LPush(CNApiMethod.ReceiveOrderInfo, dataStr, true);
                        }
                        catch (Exception e)
                        {
                            Log.Error("Redis缓存获取数据成功，处理业务异常，数据重新存入缓存异常 >> " + e.Message);
                        }
                    }
                    else
                    {
                        Log.Error("Redis缓存获取数据失败 >> " + ex.Message);
                    }
                    Thread.Sleep(5 * 60 * 1000);
                }
            }
        }

        // 记录打印信息
        static Dictionary<string, DateTime> logPrintDataDic = new Dictionary<string, DateTime>();

        /// <summary>
        /// 对比是否可以打印日志
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="printMsg">打印信息</param>
        /// <param name="printInterval">打印间隔</param>
        /// <returns>是否打印</returns>    
        private void PrintLog(string key, string printMsg, int printInterval)
        {
            try
            {
                if (logPrintDataDic.ContainsKey(key))
                {
                    //上一次打印时间
                    DateTime oldPrintTime = logPrintDataDic[key];
                    if (Math.Abs(DateTime.Now.Subtract(oldPrintTime).TotalSeconds) >= printInterval)
                    {
                        Log.Information("{@msg} , 消息打印间隔：{@printInterval} 秒", printMsg, printInterval);
                        logPrintDataDic[key] = DateTime.Now;
                    }
                }
                else
                {
                    //首次打印
                    Log.Information("{@msg} , 消息打印间隔：{@printInterval} 秒", printMsg, printInterval);
                    logPrintDataDic.Add(key, DateTime.Now);
                }
            }
            catch (Exception ex)
            {
                Log.Error("记录打印日志异常：{@message}，key：{@key}，间隔：{@printInterval} >> ", ex.Message, key, printInterval);
            }
        }

        private async Task DealData(string report)
        {
            using (var transaction = _repository.Database.BeginTransaction())
            {
                Log.Information("开始消费菜鸟数据");
                try
                {
                    var sw = new Stopwatch();
                    sw.Start();
                    Dictionary<string, string> data = JsonConvert.DeserializeObject<Dictionary<string, string>>(report);

                    string logistics_interface = data["logistics_interface"];

                    //记录日志
                    CNApiLog log = new CNApiLog();
                    log.RequestTime = DateTime.UtcNow;
                    log.CNApiDirectionStatus = CNApiDirectionStatus.C2L;
                    log.Warehouse = "HZ";
                    log.RequestReport = logistics_interface;
                    log.Method = CNApiMethod.ReceiveOrderInfo;

                    //开始处理菜鸟通知信息
                    var orderInfo = logistics_interface.ToObject<CnOrderInfo>();

                    CNParcel parcel = _repository.Change<CNParcel>().Where(r => r.CnOrderInfo.logisticsOrderCode == orderInfo.logisticsOrderCode).FirstOrDefault();

                    var dy = logistics_interface.ToObject<dynamic>();
                    List<CNParcelGood> cNParcelGoods = new List<CNParcelGood>();
                    string goodsStr = JsonConvert.SerializeObject(dy.goodsList);
                    cNParcelGoods = goodsStr.ToObject<List<CNParcelGood>>();

                    bool checkExtraTracking = !string.Equals(orderInfo.allForwardMailNo, parcel?.CnOrderInfo?.allForwardMailNo, StringComparison.OrdinalIgnoreCase);

                    bool goodsCategory = false; //是否需要判定商品是否为电子

                    if (parcel == null)
                    {
                        parcel = new CNParcel();
                        parcel.CnOrderInfo = orderInfo;
                        parcel.CNParcelGoods = cNParcelGoods;
                        await _repository.Change<CNParcel>().InsertAsync(parcel);

                        if(cNParcelGoods != null && cNParcelGoods.Count > 0)
                        {
                            goodsCategory = true;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(orderInfo.trackingNumber) && !string.Equals(orderInfo?.trackingNumber, parcel?.CnOrderInfo?.trackingNumber, StringComparison.OrdinalIgnoreCase))
                        {
                            _cNParcelService.UnmatchedStock(parcel,orderInfo.trackingNumber);
                        }

                        var processCode = parcel.CnOrderInfo.processCode;
                        var returnCustomsCP = parcel.CnOrderInfo.returnCustomsCP;
                        var returnCustomsCPName = parcel.CnOrderInfo.returnCustomsCPName;
                        var returnImportCustoms = parcel.CnOrderInfo.returnImportCustoms;
                        var batchNo = parcel.CnOrderInfo.batchNo;
                        var processReason = parcel.CnOrderInfo.processReason;

                        orderInfo.Adapt(parcel.CnOrderInfo);
                        parcel.CnOrderInfo.processCode = processCode;
                        parcel.CnOrderInfo.returnCustomsCP = returnCustomsCP;
                        parcel.CnOrderInfo.returnCustomsCPName = returnCustomsCPName;
                        parcel.CnOrderInfo.returnImportCustoms = returnImportCustoms;
                        parcel.CnOrderInfo.batchNo = batchNo;
                        parcel.CnOrderInfo.processReason = processReason;
                    }

                    log.TrackingNo = parcel.CnOrderInfo.trackingNumber;
                    log.CNApiStatus = CNApiStatus.Success;
                    log.Success = true;
                    log.ResponseTime = DateTime.UtcNow;
                    await _repository.Change<CNApiLog>().InsertAsync(log);
                    sw.Stop();
                    var logCN = new SysLogCN()
                    {
                        Success = YesOrNot.Y,
                        Ip = data["IP"],
                        Location = data["Location"],
                        Browser = data["Browser"],
                        Os = data["Os"],
                        Url = "/api/cn/Link",
                        ClassName = "LL.Refound.Cainiao.Application.Service.CNOpenApiService",
                        MethodName = "ling",
                        ReqMethod = "POST",
                        Param = logistics_interface,
                        ExecuteTime = sw.ElapsedMilliseconds,
                        OpTime = DateTimeOffset.Parse(data["OpTime"]),
                    };
                    await _repository.Change<SysLogCN>().InsertAsync(logCN);

                    _repository.SaveNow();

                    if (checkExtraTracking)
                    {
                        await _cNParcelService.CreateExtraTracking(parcel);

                        _repository.SaveNow();
                    }

                    transaction.Commit();

                    if (goodsCategory)
                    {
                        _cNParcelService.ClassifyProductAsync(parcel);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("消费菜鸟信息异常：" + ex);
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    //清除跟踪的实体，避免内存泄露
                    _repository.Context.ChangeTracker.Clear();
                }
            }
        }

        /// <summary>
        /// 企业微信发送通知
        /// </summary>
        /// <param name="content"></param>
        /// <param name="pushRedis">当前打印是否是存redis</param>
        /// <returns></returns>
        private void WXAINotice(string content, bool pushRedis = true)
        {
            var customerWXAIInput = new CustomerWXAIInput();

          var  cont = $"菜鸟预报包裹信息 <font color=\"red\">" + (pushRedis ? "存Redis" : "消费") + " </font>异常通知";

#if DEBUG

            content = cont + "(本地测试)：\n" +
                $"  "+content;
#else
            content = cont + "：\n" +
                $"  "+content;
#endif

            customerWXAIInput.markdown = new Markdown()
            {
                content = content
            };

            string jsonRequestBody = customerWXAIInput.ToJson();

            //当配置文件中没有配置时，默认发送到redis测试服务通知群
            var url = _sysCacheService.GetCacheOption().RedisWXAIUrl ?? "https://qyapi.weixin.qq.com/cgi-bin/webhook/send?key=4639d997-f710-4e78-8216-f4977cf5306f";
            IRestRequest restRequest = new RestRequest(url, Method.POST);
            restRequest.AddParameter("application/json; charset=utf-8", jsonRequestBody, ParameterType.RequestBody);
            var client = new RestClient();
            try
            {
                var response = client.Execute(restRequest);
            }
            catch (Exception ex)
            {
                Log.Error("发送企业微信信息异常  >>  " + ex.Message);
            }
        }


        /// <summary>
        /// 生成请求日志的部分信息
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, string> GetLogData()
        {
            var httpContext = App.HttpContext;
            var httpRequest = httpContext.Request;
            var headers = httpContext.Request.Headers;
            var clientInfo = headers.ContainsKey("User-Agent") ? Parser.GetDefault().Parse(headers["User-Agent"]) : null;
            Dictionary<string, string> logData = new Dictionary<string, string>();
            string Ip = "";
            try
            {
#if DEBUG
                Ip = httpContext.GetRemoteIpAddressToIPv4();
#else
                        Ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
#endif
            }
            catch
            {

            }
            logData.Add("IP", Ip);
            logData.Add("Location", httpRequest.GetRequestUrlAddress());
            logData.Add("Browser", clientInfo?.UA.Family + clientInfo?.UA.Major);
            logData.Add("Os", clientInfo?.OS.Family + clientInfo?.OS.Major);
            logData.Add("OpTime", DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            return logData;
        }
    }
}
