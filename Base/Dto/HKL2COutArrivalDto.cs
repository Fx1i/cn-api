
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{
    public class HKL2COutArrival : CNAPIBaseRequestReportDto
    {
        public string batchNo { get; set; }
        public string trackingDescription { get; set; }

        public long weight { get; set; }
       
        public string weightUnit { get; set; } = "g";
        public string opRemark { get; set; }
        public string carrierWaybillNo { get; set; }
        public string carrier { get; set; }

        public string opLocation { get; set; }
    }

}
