using Furion.FriendlyException;
using Furion.JsonSerialization;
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
    public class CNReportHKInbound : BaseCNReport
    {
        public override string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelInbound report = new L2CRequestParcelInbound();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            report.opLocation ="香港";
            ///消退按照不可达走的时候，需要称重
            if (p.Weight!=0)
            { 
                report.weight = (int)p.Weight;
                report.weightUnit = "g";
            }
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
                //return JsonConvert.SerializeObject(report);
            }
        }


        public override string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelInbound report = new L2CRequestParcelInbound();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK");
            report.opLocation = "香港";
            report.weight = (int)p.Weight;
            if (p.Weight==0)
            {
                throw Oops.Oh("消退小包裹必须包含重量信息");
            }
            report.weightUnit = "g";
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
                //return JsonConvert.SerializeObject(report);
            }
        }

        public override string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelInbound report = new L2CRequestParcelInbound();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HZ");
            report.opLocation ="杭州";

            //这里添加 杭州仓发送指令 添加重量信息(如果存在)
            if (p.Weight != null &&  p.Weight != 0)
            {
                report.weight = (int)p.Weight;
                report.weightUnit = "g";
            }
            List<ValidationResult> validationResults;
            if (!Valid(report, out validationResults))
            {
                throw new Exception(JsonConvert.SerializeObject(validationResults));
            }
            else
            {
                return JsonConvert.SerializeObject(report, new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
                //return JsonConvert.SerializeObject(report);
            }
        }
    }
}