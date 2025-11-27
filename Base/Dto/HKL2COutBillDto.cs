
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{
    public class L2CRequestOutBill : CNAPIBaseRequestReportDto
    {
        /// <summary>
        /// 主运单号
        /// </summary>
        public string masterWayBill { get; set; }
        /// <summary>
        /// packageNo
        /// </summary>
        public string bigBagNo { get; set; }

        /// <summary>
        /// 运输方式 海陆空
        /// </summary>
        public string transportType { get; set; }
        /// <summary>
        /// 运输方式编码（陆运->车牌号，空运->航班号，海运->船次号）
        /// </summary>
        public string transportNo { get; set; }

        /// <summary>
        /// 运输工具名称（针对海运用，给船名）
        /// </summary>
        public string transportToolName { get; set; }
        /// <summary>
        /// 主单下的包裹总数
        /// </summary>
        public int? parcelCount { get; set; }

        /// <summary>
        /// 港车车牌
        /// </summary>
        public string carLicenseNumber { get; set; }
    }

    public class L2CResponseOutBill : CNAPIBaseResponseDto
    {

    }
}
