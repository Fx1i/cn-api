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
    /// 销毁杭州作废
    /// </summary>
    public class CNReportHZCollected : BaseCNReport, ICNReport
    {


        public override string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelCollected report = new L2CRequestParcelCollected();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HZCollectOrSign");
            report.processType = CNApiMethod.Subtype.Collected;
            report.cpCode =p.LocalCarrier;
            report.mailOrder =p.LocalCarrierTrackingNo;
            report.senderCity ="杭州";
            report.pickUpTime= p.PickUpTime;
            report.packageWeight = p.PackageWeight;
            report.receiverCity =p.ReceiverCity;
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