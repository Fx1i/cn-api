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
    /// 
    /// </summary>
    public class CNReportHZSigned : BaseCNReport, ICNReport
    {


        public override string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            L2CRequestParcelSigned report = new L2CRequestParcelSigned();
            report.processType = CNApiMethod.Subtype.Signed;
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HZCollectOrSign");
            report.cpCode =p.LocalCarrier;
            report.mailOrder =p.LocalCarrierTrackingNo;
            report.signedTime= p.SignedTime;
           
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