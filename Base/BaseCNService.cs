using Furion;
using Furion.DatabaseAccessor;
using Furion.DatabaseAccessor.Extensions;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.JsonSerialization;
using LL.Refound.Cainiao.Core;
using LL.Refound.Cainiao.Core.Service;
using LL.Refound.Cainiao.Entity;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LL.Refound.Cainiao.Application.Service
{

    /// <summary>
    /// 发送给菜鸟的API
    /// </summary>
    public class CNApiMethod
    {
        /// <summary>
        /// 对应第一次扫描
        /// </summary>
        public const string RequestHKParcel = "CAINIAO_GLOBAL_SORTINGCENTER_UR_ORDERINFO_CALLBACK";
        /// <summary>
        /// 发送入库信息
        /// </summary>
        public const string RequestHKParcelInBound = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURN_INBOUND_CALLBACK";

        /// <summary>
        /// 发送销毁信息
        /// </summary>
        public const string RequestHKParcelDestroy = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURN_DISCARD_CALLBACK";
        /// <summary>
        /// 发送出库信息
        /// </summary>
        public const string RequestHKParcelOutBound = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURN_OUTBOUND_CALLBACK";

        /// <summary>
        /// 新增一个关务核心信息回传,上传国内关务需要的一些关键信息
        /// </summary>
        public const string RequestHKBill = "CAINIAO_GLOBAL_SORTINGCENTER_UR_BATCH_OUTBOUND_CALLBACK";

        /// <summary>
        /// 船期到目的港了
        /// </summary>
        //public const string RequestHKArrival = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURN_HANDOVEROUT_CALLBACK ";

        public const string RequestHKArrival = "CAINIAO_GLOBAL_SORTINGCENTER_UR_HANDOVEROUT_CALLBACK";

        /// <summary>
        /// 收到审核结果信息
        /// </summary>
        public const string ReceiveHKConfimed = "CAINIAO_GLOBAL_SORTINGCENTER_UR_BATCH_AUDITED_NOTIFY";


        /// <summary>
        /// 二次扫描
        /// </summary>
        public const string RequestHKParcelSecond = "CAINIAO_GLOBAL_SORTINGCENTER_UR_CUSTOMS_AUDIT_INFO_CALLBACK";



        /// <summary>
        /// 请求打印数据
        /// </summary>
        public const string RequestHZNewTN = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURNPROCESS_CALLBACK";


        /// <summary>
        /// 杭州仓小包收到审核可以发货信息
        /// </summary>
        public const string ReceiveHZConfimed = "CAINIAO_GLOBAL_REAPPLY_UNREACHABLERETURN_NOTIFY";


        /// <summary>
        /// 菜鸟主动通知我们订单信息
        /// </summary>
        public const string ReceiveOrderInfo = "CAINIAO_GLOBAL_COMMON_UR_ORDER_INFO_NOTIFY";

        /// <summary>
        /// 菜鸟通知我们报关信息
        /// </summary>
        public const string ReceiveOrderProcessCodeInfo = "CAINIAO_GLOBAL_COMMON_UR_PROCESS_INFO_NOTIFY";

        /// <summary>
        /// 杭州发送调拨信息（出运/抵达） （逆向调拨轨迹回告）
        /// </summary>
        public const string RequestParcelTransferTrace = "GLOBAL_LOGISTICS_REVERSE_PARCEL_TRANSFER_TRACE_CALLBACK";

        /// <summary>
        /// 杭州发送出库信息 与 香港一样
        /// </summary>
        public const string RequestHZParcelInBound = RequestHKParcelInBound;

        /// <summary>
        /// 杭州发送出库信息 与 香港一样
        /// </summary>
        public const string RequestHZParcelOutBound = RequestHKParcelOutBound;


        /// <summary>
        /// 发送子包销毁信息到菜鸟 
        /// </summary>
        public const string RequestHZSubParcelDestroy = "CAINIAO_GLOBAL_SORTINGCENTER_UNREACHABLERETURN_DISCARD_CALLBACK";


        /// <summary>
        /// 杭州仓发送揽收和签收
        /// </summary>
        public const string RequestHZCollectOrSign = "CAINIAO_GLOBAL_EXPRESS_UNREACHABLERETURN_CALLBACK";

        public class Subtype {
            public const string Collected = "01";
            public const string Signed = "02";
        }

    }


    public abstract class BaseCNService
    {
        protected IOptions<CNOption> _option;
        protected ISysCacheService _sysCacheService;
        public BaseCNService(IOptions<CNOption> option, ISysCacheService sysCacheService)
        {
            _option = option;
            _sysCacheService = sysCacheService;
        }
        private string login()
        {
            return "";
            //string token = await _sysCacheService.GetAsync<string>(_option.Value.CNTokenKey);

            //if (string.IsNullOrWhiteSpace(token))
            //{
            //    var client = new RestClient(GetCNOption().BaseUrl);

            //    IRestRequest restRequest = new RestRequest(_option.Value.LoginPath, Method.POST);

            //    var json = new { loginName = _option.Value.LoginName, passWord = _option.Value.PassWord };

            //    restRequest.AddParameter("application/json; charset=utf-8", JSON.Serialize(json));

            //    var res = client.Execute(restRequest);

            //    var loginResult = JSON.Deserialize<CNLoginOutput>(res.Content);

            //    await _sysCacheService.Set(_option.Value.CNTokenKey, loginResult.token, (loginResult.expired.AddMinutes(-1) - DateTime.Now));
            //    token = loginResult.token;
            //}
            //return token;
        }

        public CNOption GetCNOption()
        {
            //查询缓存
            var cnOption = GlobalConfigUtil.GetValue<CNOption>("CNOption");
            if (cnOption != null)
            {
                //缓存中不存在，直接取配置文件中数据
                return cnOption;
            }

            return _option.Value;
        }

        protected async Task<string> Excute(string method, string report, string trackingNo, string Warehouse)
        {
            CNApiLog log = new CNApiLog();
            log.RequestTime = DateTime.UtcNow;
            log.RequestReport = report;
            log.Method = method;
            log.TrackingNo = trackingNo;
            log.Warehouse = Warehouse;
            try
            {
                RestClient client = new RestClient(GetCNOption().BaseUrl);

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);
                restRequest.AlwaysMultipartFormData = false;
                restRequest.AddParameter("logistics_interface", report);//请求报文内容
                restRequest.AddParameter("logistic_provider_id", GetCNOption().logistic_provider_id[Warehouse]);//来源CP编号(即控制台上APPKEY绑定的资源编码)
                restRequest.AddParameter("msg_type", method);//消息类型(即API名称)
                string sign = getSign(report, Encoding.UTF8, GetCNOption().keys);
                restRequest.AddParameter("data_digest", sign);//签名
                
                // restRequest.AddParameter("to_code", "CNGFC_ENGINE");  //这个to_code 在2025-09-11  调试预报新增字段reverseOrderType 时，罗健(速卖通的人) 通知的，后续不需要这个参数了
                //restRequest.AddParameter("to_code", report);//目的方编码（可选，如不填使用该msg_type默认目的方）
                //restRequest.AddParameter("Content-type", "application/x-www-form-urlencoded;charset=utf-8", ParameterType.HttpHeader);
                //restRequest.OnBeforeRequest = (http) =>
                //{
                //    var a = http.WebRequestConfigurator = (web) =>
                //    {
                //        var d = web.Headers;
                //    };
                //};

                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    log.ResponseTime = DateTime.UtcNow;
                    log.ResponseReport = re.Content;
                    log.CNApiStatus = CNApiStatus.Success;
                    log.Success = true;
                    CNAPIBaseResponseDto responseDto = JsonConvert.DeserializeObject<CNAPIBaseResponseDto>(re.Content);
                    log.Success = responseDto.success;

                    Scoped.Create((_, scope) =>
                    {
                        var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                        rep.InsertNow(log);
                    });

                    return re.Content;
                }
                else
                {

                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                log.ResponseTime = DateTime.UtcNow;
                log.ResponseReport = ex.Message;
                log.CNApiStatus = CNApiStatus.Fail;
                log.Success = false;
                Scoped.Create((_, scope) =>
                {
                    var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                    rep.InsertNow(log);
                });
                throw ex;
            }
        }


        protected async Task<string> ExcuteWithNoLog(string method, string report, string trackingNo, string Warehouse)
        {

            try
            {
                RestClient client = new RestClient(GetCNOption().BaseUrl);

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);
                restRequest.AlwaysMultipartFormData = false;
                restRequest.AddParameter("logistics_interface", report);//请求报文内容
                restRequest.AddParameter("logistic_provider_id",GetCNOption().logistic_provider_id[Warehouse]);//来源CP编号(即控制台上APPKEY绑定的资源编码)
                restRequest.AddParameter("msg_type", method);//消息类型(即API名称)
                string sign = getSign(report, Encoding.UTF8, GetCNOption().keys);
                restRequest.AddParameter("data_digest", sign);//签名

                // restRequest.AddParameter("to_code", "CNGFC_ENGINE");  //这个to_code 在2025-09-11  调试预报新增字段reverseOrderType 时，罗健(速卖通的人) 通知的，后续不需要这个参数了//目的方编码（可选，如不填使用该msg_type默认目的方）
                //restRequest.AddParameter("Content-type", "application/x-www-form-urlencoded;charset=utf-8", ParameterType.HttpHeader);
                //restRequest.OnBeforeRequest = (http) =>
                //{
                //    var a = http.WebRequestConfigurator = (web) =>
                //    {
                //        var d = web.Headers;
                //    };
                //};

                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {


                    return re.Content;
                }
                else
                {

                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

     

        protected async Task ExcuteAsync(CNApiLog log)
        {

            log.RequestTime = DateTime.UtcNow;
            log.RepeatQty++;
            //log.RequestReport = report;
            try
            {
                RestClient client = new RestClient(GetCNOption().BaseUrl);

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);
                restRequest.AddParameter("logistics_interface", log.RequestReport);//请求报文内容
                restRequest.AddParameter("logistic_provider_id",GetCNOption().logistic_provider_id[log.Warehouse]);//来源CP编号(即控制台上APPKEY绑定的资源编码)
                restRequest.AddParameter("msg_type", log.Method);//消息类型(即API名称)
                string sign = getSign(log.RequestReport, Encoding.UTF8, GetCNOption().keys);
                restRequest.AddParameter("data_digest", sign);//签名
               // restRequest.AddParameter("to_code", "CNGFC_ENGINE");  //这个to_code 在2025-09-11  调试预报新增字段reverseOrderType 时，罗健(速卖通的人) 通知的，后续不需要这个参数了
                //restRequest.AddParameter("to_code", report);//目的方编码（可选，如不填使用该msg_type默认目的方）
                //restRequest.AddParameter("Content-type", "application/x-www-form-urlencoded;charset=utf-8", ParameterType.HttpHeader);
                //restRequest.OnBeforeRequest = (http) =>
                //{
                //    var a = http.Headers;
                //};

                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    log.ResponseTime = DateTime.UtcNow;
                    log.ResponseReport = re.Content;
                    log.CNApiStatus = CNApiStatus.Success;

                    CNAPIBaseResponseDto responseDto = JsonConvert.DeserializeObject<CNAPIBaseResponseDto>(re.Content);
                    log.Success = responseDto.success;

                    Scoped.Create((_, scope) =>
                    {
                        var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                        rep.UpdateIncludeNow(log, new[] { "Success", "CNApiStatus", "RequestTime", "ResponseTime", "ResponseReport", "RepeatQty" });
                    });

                    //return re.Content;
                }
                else
                {
                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                log.ResponseTime = DateTime.UtcNow;
                log.ResponseReport = ex.Message;
                log.CNApiStatus = CNApiStatus.Fail;
                log.Success = false;


                Scoped.Create((_, scope) =>
                {
                    var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                    rep.UpdateIncludeNow(log, new[] { "CNApiStatus", "RequestTime", "ResponseTime", "ResponseReport", "RepeatQty" });
                });
            }
        }



        /// <summary>
        /// 同步执行
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        protected async Task Excute(CNApiLog log)
        {

            log.RequestTime = DateTime.UtcNow;
            log.RepeatQty++;
            //log.RequestReport = report;
            try
            {
                RestClient client = new RestClient(GetCNOption().BaseUrl);

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);
                restRequest.AddParameter("logistics_interface", log.RequestReport);//请求报文内容
                restRequest.AddParameter("logistic_provider_id",GetCNOption().logistic_provider_id[log.Warehouse]);//来源CP编号(即控制台上APPKEY绑定的资源编码)
                restRequest.AddParameter("msg_type", log.Method);//消息类型(即API名称)
                string sign = getSign(log.RequestReport, Encoding.UTF8, GetCNOption().keys);
                restRequest.AddParameter("data_digest", sign);//签名
               // restRequest.AddParameter("to_code", "CNGFC_ENGINE");  //这个to_code 在2025-09-11  调试预报新增字段reverseOrderType 时，罗健(速卖通的人) 通知的，后续不需要这个参数了
                //restRequest.AddParameter("to_code", report);//目的方编码（可选，如不填使用该msg_type默认目的方）
                //restRequest.AddParameter("Content-type", "application/x-www-form-urlencoded;charset=utf-8", ParameterType.HttpHeader);
                //restRequest.OnBeforeRequest = (http) =>
                //{
                //    var a = http.Headers;
                //};

                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    log.ResponseTime = DateTime.UtcNow;
                    log.ResponseReport = re.Content;
                    log.CNApiStatus = CNApiStatus.Success;

                    Log.Information("请求结果："+re.Content);

                    try
                    {
                        CNAPIBaseResponseDto responseDto = JsonConvert.DeserializeObject<CNAPIBaseResponseDto>(re.Content);
                        log.Success = responseDto.success;
                    }
                    catch
                    {
                        //可能是XML响应，尝试转换
                        CNAPIBaseResponseDto responseDto = ConvertXmlToDtoWithLinq(re.Content);
                        log.Success = responseDto.success;
                    }


                    //Scoped.Create((_, scope) =>
                    //{
                    //    var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                    //    rep.UpdateIncludeNow(log, new[] { "Success", "CNApiStatus", "RequestTime", "ResponseTime", "ResponseReport", "RepeatQty" });
                    //});

                    //return re.Content;
                }
                else
                {
                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                log.ResponseTime = DateTime.UtcNow;
                log.ResponseReport = ex.Message;
                log.CNApiStatus = CNApiStatus.Fail;
                log.Success = false;
                //Scoped.Create((_, scope) =>
                //{
                //    var rep = scope.ServiceProvider.GetService(typeof(IRepository<CNApiLog>)) as IRepository<CNApiLog>;
                //    rep.UpdateIncludeNow(log, new[] { "CNApiStatus", "RequestTime", "ResponseTime", "ResponseReport", "RepeatQty" });
                //});
            }
        }

        public static CNAPIBaseResponseDto ConvertXmlToDtoWithLinq(string xmlString)
        {
            XDocument doc = XDocument.Parse(xmlString);
            XElement root = doc.Root;

            return new CNAPIBaseResponseDto
            {
                success = (bool)root.Element("success"),
                errorCode = (string)root.Element("errorCode"),
                errorMsg = (string)root.Element("errorMsg"),
            };
        }

        private string getSign(string report, Encoding encode, string keys)
        {
            try
            {
                string content = report + keys;
                var md5En = MD5.Create();
                var md5Bytes = md5En.ComputeHash(encode.GetBytes(content));

                return Convert.ToBase64String(md5Bytes);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
