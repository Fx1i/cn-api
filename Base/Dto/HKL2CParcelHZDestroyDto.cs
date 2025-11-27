
using System;

namespace LL.Refound.Cainiao.Application.Service
{

    public class HZL2CRequestParcelDiscard
    {
        public string imgUrl { get; set; }
        public string opTime { get; set; }
        public string trackingDescription { get; set; }
        public string logisticsOrderCode { get; set; }
        public string timeZone { get; set; }
        public string opCode { get; set; }
        public string trackingNumber { get; set; }
        public string opRemark { get; set; }
        public string @perator { get; set; }
}


    public class L2CRequestParcelHZDestroy : CNAPIBaseRequestReportDto
    {
        public string imgUrl { get; set; }
        public string opRemark { get; set; }
        public string trackingDescription { get; set; }
    }


    public class L2CResponseParcelHZDestroy : CNAPIBaseResponseDto
    {

    }






    public class HZL2CResponseParcelDiscard : CNAPIBaseResponseDto
{

}
}
