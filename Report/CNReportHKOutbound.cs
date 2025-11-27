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
    /// 退运到国内或者小包裹香港本地派送
    /// </summary>
    public class CNReportHKOutbound : BaseCNReport
    {
        public override string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelOutbound report = new L2CRequestParcelOutbound();
            report.opLocation = "香港";
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            if (p.ParcelCNStatus == ParcelCNStatus.本地小包裹 || p.ParcelCNStatus == ParcelCNStatus.线下处理)
            {
                report.carrier = p.LocalCarrier;
                report.carrierWaybillNo = p.LocalCarrierTrackingNo;
            }
            report.weight = p.CNParcel.CnOrderInfo.totalWeight;
            report.weightUnit = "g";
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                //return JsonConvert.SerializeObject(report);

                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
            }
        }

        public override string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelOutbound report = new L2CRequestParcelOutbound();
            report.opLocation = "香港";
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
           
            report.weight = (int)p.Weight;
            report.weightUnit = "g";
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
            L2CRequestParcelOutbound report = new L2CRequestParcelOutbound();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            report.opLocation = "杭州";
            if (p.ParcelCNStatus == HZParcelCNStatus.本地退小包)
            {
                report.carrier = p.LocalCarrier;
                report.carrierWaybillNo = p.LocalCarrierTrackingNo;
            }
            report.weight = p.CNParcel.CnOrderInfo.totalWeight;
            report.weightUnit = "g";
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                //return JsonConvert.SerializeObject(report);

                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
            }
        }
    }
}