using LL.Refound.Cainiao.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    /// <summary>
    /// 销毁包裹通用
    /// </summary>
    public class CNReportDestroy : BaseCNReport, ICNReport
    {
        public override string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null    )
        {
            L2CRequestParcelHKDestroy report = new L2CRequestParcelHKDestroy();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
            }
        }

        public override string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelHKDestroy report = new L2CRequestParcelHKDestroy();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
            }
        }


        public override string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelHKDestroy report = new L2CRequestParcelHKDestroy();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HZ");
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
            }
        }
    }
}