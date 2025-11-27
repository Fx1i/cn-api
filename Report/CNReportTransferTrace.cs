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
    public class CNReportTransferTrace : BaseCNReport
    {

        public override string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            throw new CNReportFitExcetion();
        }

        public override string GetHKReportByHKOutOrder(HKOutOrder order, HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelTransferTrace report = new L2CRequestParcelTransferTrace();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK", order.Trans.ATD);
            report.opLocation = "香港";
            report.toPortCode = order.CBFlowDirection.ToString();
            if (order.Status == HKOutOrderStatus.已离港)
            {
                //已离港，按照实际情况来说，离港和运抵的操作中间会存在时间差，所以这里按照状态进行判断是发出运还是抵达
                //发调拨出运指令
                report.opType = "1";
            }
            else if(order.Status == HKOutOrderStatus.已运抵)
            {
                report.opType = "2";
                report.opTime = (DateTime)order.Trans.ATA;
            }
            
            
            //这里重量优先传预报重量，如果预报重量不存在，传称重重量
            if (p.CNParcel != null && p.CNParcel.CnOrderInfo?.totalWeight != null && p.CNParcel.CnOrderInfo.totalWeight > 0)
            {
                report.weight = (int)p.CNParcel.CnOrderInfo.totalWeight;
            }
            else
            {
                report.weight = p.Weight;
            }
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
            L2CRequestParcelTransferTrace report = new L2CRequestParcelTransferTrace();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK", order.Trans.ATD);
            report.opType = "1";
            report.opLocation = "香港";
            //这里重量优先传预报重量，如果预报重量不存在，传称重重量
            if (p.CNParcel != null && p.CNParcel.CnOrderInfo?.totalWeight != null && p.CNParcel.CnOrderInfo.totalWeight > 0)
            {
                report.weight = (int)p.CNParcel.CnOrderInfo.totalWeight;
            }
            else
            {
                report.weight = p.Weight;
            }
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


        public override string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelTransferTrace report = new L2CRequestParcelTransferTrace();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HZ");
            report.opLocation ="杭州";
            if(p.ReceivedTime != null)
            {
                report.opTime = ((DateTime)p.ReceivedTime).ToLocalTime();
            }

            //这里重量优先传预报重量，如果预报重量不存在，传称重重量
            if(p.CNParcel!= null && p.CNParcel.CnOrderInfo?.totalWeight != null && p.CNParcel.CnOrderInfo.totalWeight > 0)
            {
                report.weight = (int)p.CNParcel.CnOrderInfo.totalWeight;
            }
            else
            {
                report.weight = (int)(p.Weight ?? 0);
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