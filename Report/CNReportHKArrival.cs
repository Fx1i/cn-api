using Furion.JsonSerialization;
using LL.Refound.Cainiao.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    /// <summary>
    /// 从香港运抵到国内港口的报文
    /// </summary>   
    public class CNReportHKArrival : BaseCNReport
    {
        public override string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            throw new CNReportFitExcetion();
        }
        public override string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            throw new CNReportFitExcetion();
        }

        public override string GetHKReportByHKOutOrder(HKOutOrder order, HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            HKL2COutArrival report = new HKL2COutArrival();
         
            report.opLocation =order.Trans.OpLocation;
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK",order.Trans.ATA);
            if (p.ParcelCNStatus == ParcelCNStatus.本地小包裹|| p.ParcelCNStatus == ParcelCNStatus.线下处理)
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

        public override string GetHKXTReportByHKOutOrder(HKOutOrder order, HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            HKL2COutArrival report = new HKL2COutArrival();

            report.opLocation = order.Trans.OpLocation;
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK", order.Trans.ATA);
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