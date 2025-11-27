using LL.Refound.Cainiao.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    public interface ICNReport
    {
        string GetHKReport(HKStockParcel p, string method, CNOption option, string opLocation = null);

        
        string GetHKXTReport(HKXTStockParcel p, string method, CNOption option, string opLocation = null);


        string GetHKReportByHKOutOrder(HKOutOrder order, HKStockParcel p, string method, CNOption option, string opLocation = null);

        string GetHKXTReportByHKOutOrder(HKOutOrder order, HKXTStockParcel p, string method, CNOption option, string opLocation = null);

        string GetHZReport(HZStockParcel p, string method, CNOption option, string opLocation = null);

    }
}