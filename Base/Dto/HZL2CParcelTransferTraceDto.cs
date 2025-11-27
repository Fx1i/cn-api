
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{




    public class L2CRequestParcelTransferTrace : CNAPIBaseRequestReportDto
    {
        //没写必填的，都是非必填


        /// <summary>
        /// 操作类型   必填
        /// 1-小包调拨出运
        /// 2-小包调拨抵达
        /// </summary>
        [Required]
        public string opType { get; set; } = "2";

        /// <summary>
        /// from口岸三字码
        /// </summary>
        public string fromPortCode { get; set; }

        /// <summary>
        /// to口岸三字码
        /// </summary>
        public string toPortCode { get; set; }

        /// <summary>
        /// 重量 必填
        /// </summary>
        [Required]
        public int weight { get; set; }

        /// <summary>
        /// 重量单位 必填
        /// </summary>
        public string weightUnit { get; set; } = "g";

        /// <summary>
        /// 承运商
        /// </summary>
        public string carrier { get; set; }
        /// <summary>
        /// 附加说明
        /// </summary>
        public string opRemark { get; set; }
        /// <summary>
        /// 物流详情展示
        /// </summary>
        public string trackingDescription { get; set; }
        /// <summary>
        /// 实操地点
        /// </summary>
        public string opLocation { get; set; }//发生地

        /// <summary>
        /// 提货单号
        /// </summary>
        public string pickupOrderNumber { get; set; }


        /// <summary>
        /// 正向物流单号号
        /// </summary>
        public string forwardLogisticsOrderCode { get; set; }

        /// <summary>
        /// 正向运单号
        /// </summary>
        public string forwardWaybillNumber { get; set; }

    }


    public class L2CResponseParcelTransferTrace : CNAPIBaseResponseDto
    {

    }
}
