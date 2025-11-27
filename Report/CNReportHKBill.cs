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
    /// 推送运输信息
    /// </summary>
    public class CNReportHKBill : BaseCNReport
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
            L2CRequestOutBill report = new L2CRequestOutBill();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK",order.Trans.ATD);
            //report.totalParcelNo = 
            report.parcelCount = order.TotalQty;
            report.masterWayBill = order.Trans.MasterBill;
            report.bigBagNo = p.PackageNo;
            report.transportType = ((int)order.Trans.Type).ToString();
            report.transportNo = order.Trans.Voyages;
            report.transportToolName = order.Trans.Name;
            report.carLicenseNumber = order.Trans.TruckCarNo;
            //report.weight = p.CnOrderInfo.totalWeight;
            //report.weightUnit = "g";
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
            L2CRequestOutBill report = new L2CRequestOutBill();
            report.SetBaseInfo(p.CNParcel.CnOrderInfo, option, "HK", order.Trans.ATD);
            //report.totalParcelNo = 
            report.parcelCount = order.TotalQty;
            report.masterWayBill = order.Trans.MasterBill;
            report.bigBagNo = p.PackageNo;
            report.transportType = ((int)order.Trans.Type).ToString();
            report.transportNo = order.Trans.Voyages;
            report.transportToolName = order.Trans.Name;
            report.carLicenseNumber = order.Trans.TruckCarNo;
            //report.weight = p.CnOrderInfo.totalWeight;
            //report.weightUnit = "g";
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