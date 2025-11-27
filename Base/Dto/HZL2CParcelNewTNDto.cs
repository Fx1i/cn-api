
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{
    /// <summary>
    /// 请求换单数据
    /// </summary>
    public class L2CRequestNewTN : CNAPIBaseRequestReportDto
    {

        public string bigBagDimensionUnit { get; set; }
        public string bigBagWidth { get; set; }
        public string bigBagWeightUnit { get; set; }
        public string trackingDescription { get; set; }
        public string nodeCode { get; set; }
        public string bigBagLength { get; set; }

        public string bigBagWeight { get; set; }
        public string opRemark { get; set; }
        public string imgUrl { get; set; }

        [Required]
        public string carrier { get; set; }
        [Required]
        public string carrierWaybillNo { get; set; }

        public string bigBagID { get; set; }
        public string bizKey { get; set; } = "overseasRtProcess";

        /// <summary>
        /// 处理方式：销毁 00 / 自送 01 / 寄送 02 /菜鸟快递 03 /商家自提 06
        /// </summary>
        public string processType { get; set; } = "03";//这里跟菜鸟确认过了是必填项，目前是必须选择的 03

        public string bigBagHeight { get; set; }
    }

    /// <summary>
    /// 反馈换单数据
    /// </summary>
    public class L2CResponseNewTN : CNAPIBaseResponseDto
    {
        public string printUrl { get; set; }
        public string printData { get; set; }
        public string trackingNumber { get; set; }

    }
}
