using Furion.DependencyInjection;
using LL.Refound.Cainiao.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    public class CNReportFitExcetion : Exception
    {

    }



    public class CNReportFactory
    {

        public static ICNReport Create(string method, string subtype = null)
        {

            switch (method)
            {
                case CNApiMethod.RequestHKParcelDestroy: return new CNReportDestroy();
                case CNApiMethod.RequestHKParcelInBound: return new CNReportHKInbound();
                case CNApiMethod.RequestHKParcelOutBound: return new CNReportHKOutbound();
                case CNApiMethod.RequestHKBill: return new CNReportHKBill();
                case CNApiMethod.RequestHKArrival: return new CNReportHKArrival();
                case CNApiMethod.RequestParcelTransferTrace:return new CNReportTransferTrace();
                case CNApiMethod.RequestHZCollectOrSign:
                    {
                        if (subtype == CNApiMethod.Subtype.Collected)
                            return new CNReportHZCollected();
                        else if (subtype ==  CNApiMethod.Subtype.Signed)
                            return new CNReportHZSigned();
                        break;
                    }
                    //case CNApiMethod.RequestHZSubParcelDestroy: return new CNReportHZDestroy();
            }

            return null;

        }
    }


    public abstract class BaseCNReport : ICNReport
    {
        public bool Valid(object model, out List<ValidationResult> validationResults)
        {
            validationResults = new List<ValidationResult>();

            return Validator.TryValidateObject(model, new ValidationContext(model), validationResults);

        }



        public virtual string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            return null;
        }

        /// <summary>
        /// 通过订单信息生成报文用于
        /// </summary>
        /// <param name="order"></param>
        /// <param name="p"></param>
        /// <param name="method"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public virtual string GetHKReportByHKOutOrder(HKOutOrder order, HKStockParcel p, string method, CNOption option, string opLocation = null)
        {
            return null;
        }

        /// <summary>
        /// 通过订单信息生成报文用于
        /// </summary>
        /// <param name="order"></param>
        /// <param name="p"></param>
        /// <param name="method"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public virtual string GetHKXTReportByHKOutOrder(HKOutOrder order, HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            return null;
        }

        public virtual string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null)
        {
            throw new NotImplementedException();
        }

        public virtual string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null)
        {
            throw new NotImplementedException();
        }
    }

}