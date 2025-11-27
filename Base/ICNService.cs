using LL.Refound.Cainiao.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    public interface ICNService
    {
        /// <summary>
        /// 异步线程提交数据到菜鸟，并且异步更新结果
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        Task SubmitByApiLogAsync(CNApiLog log);


        Task SubmitByApiLog(CNApiLog log);
        //Task TestLog(Test log);


        /// <summary>
        /// 重新发送入库请求用于菜鸟的临时需求
        /// </summary>
        /// <param name="hzstock"></param>
        /// <returns></returns>
        Task<(string,string)> SubmitInWarehouseTest(HZStockParcel hzstock);


        /// <summary>
        /// 扫描请求数据
        /// </summary>
        /// <param name="requestorder"></param>
        /// <returns></returns>
        Task<L2CResponseParcelTrackings> ScanHKCNParcel(L2CRequestParcelTrackings requestorder);

        /// <summary>
        /// 获取菜鸟一扫数据字符串
        /// </summary>
        /// <param name="requestorder"></param>
        /// <returns></returns>
        Task<string> GetStrScanHKCNParcel(L2CRequestParcelTrackings requestorder);
        /// <summary>
        /// 临时获取数据使用
        /// </summary>
        /// <param name="requestorder"></param>
        /// <returns></returns>
        Task<L2CResponseParcelTrackings> ScanHKCNParcelTest(L2CRequestParcelTrackings requestorder);

        Task<string> ScanHKCNParcelTest1(L2CRequestParcelTrackings requestorder);


        Task<string> SendCnPreData();

        Task<string> SendCnPreData2(int index);

        /// <summary>
        /// 获取菜鸟二扫数据字符串
        /// </summary>
        /// <param name="requestorder"></param>
        /// <returns></returns>
        Task<string> GetStrScanHKCNParcelSecond(L2CRequestParcelSecond requestorder);
        /// <summary>
        /// 二次扫描
        /// </summary>
        /// <param name="requestorder"></param>
        /// <returns></returns>
        Task<L2CResponseParcelSecond> ScanHKCNParcelSecond(L2CRequestParcelSecond requestorder);
        bool Valid(CNAPIBaseRequestDto input);

        CNOption GetCNOption();




        Task<L2CResponseNewTN> ScanAndReplaceTN(L2CRequestNewTN requestorder);
    }
}