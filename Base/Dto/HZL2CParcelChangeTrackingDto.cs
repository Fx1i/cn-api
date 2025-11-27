
using System;

namespace LL.Refound.Cainiao.Application.Service
{
    public class HZL2CRequestParcelChangeTrackingDto
    {
        public string bigBagDimensionUnit { get; set; }
        public string bigBagWidth { get; set; }
        public string bigBagWeightUnit { get; set; }
        public string trackingDescription { get; set; }
        public string nodeCode { get; set; }
        public string bigBagLength { get; set; }
        public string logisticsOrderCode { get; set; }
        public string timeZone { get; set; }
        public string bigBagWeight { get; set; }
        public string opRemark { get; set; }
        public string @operator { get; set; }
        public string carrierWaybillNo { get; set; }
        public string imgUrl { get; set; }
        public string carrier { get; set; }
        public string opTime { get; set; }
        public string bigBagID { get; set; }
        public string opCode { get; set; }
        public string processType { get; set; }
        public string trackingNumber { get; set; }
        public string bigBagHeight { get; set; }
    }
    public class HZL2CResponseParcelChangeTrackingDto : CNAPIBaseResponseDto
    {
        public string printUrl { get; set; }
        public string printData { get; set; }
        public string trackingNumber { get; set; }
    }
}
