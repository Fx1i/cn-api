
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{




    public class L2CRequestParcelInbound : CNAPIBaseRequestReportDto
    {

        public int weight { get; set; }
        public string weightUnit { get; set; }
        public string imgUrl { get; set; }
        public string emptyBag { get; set; }
        public string opRemark { get; set; }
        public string trackingDescription { get; set; }
        public string bizType { get; set; } = "overseasRtSino";//经过确认该值必填表"海外退件国内分拨中心入库"
        public string processType { get; set; }

        public string opLocation { get; set; }//发生地
    }


    public class L2CResponseParcelInbound : CNAPIBaseResponseDto
    {

    }
}
