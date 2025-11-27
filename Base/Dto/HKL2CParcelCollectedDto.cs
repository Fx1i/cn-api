
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{
    public class L2CRequestParcelCollected : CNAPIBaseRequestReportDto
    {
        public string processType { get; set; } = "01";
        public string cpCode { get; set; }
        public string mailOrder { get; set; }

        public DateTime? pickUpTime;

        public int? packageWeight;

        public string senderCity { get; set; }
        public string receiverCity { get; set; }
        

    }

    public class L2CResponseParcelCollected : CNAPIBaseResponseDto
    {

    }
}
