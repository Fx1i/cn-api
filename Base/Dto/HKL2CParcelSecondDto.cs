
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{



    #region  L2N 乐链请求菜鸟DTO



    /// <summary>
    /// 乐链二次扫描获取包裹审核结果信息
    /// </summary>
    public class L2CRequestParcelSecond
    {
        [Required]
        public DateTime opTime { get; set; }
        [StringLength(64)]
        public string trackingDescription { get; set; }

        [Required]
        [StringLength(64)]
        public string logisticsOrderCode { get; set; }

        public int timeZone { get; set; } = 8;

        public string opCode { get; set; } = "0";
        [Required]
        public string trackingNumber { get; set; }
        public string opRemark { get; set; }
        [Required]
        public string @operator { get; set; }
    }

    public class L2CResponseParcelSecond : CNAPIBaseResponseDto
    {

        public string batchNO { get; set; }
        public string returnImportCustoms { get; set; }
        public string returnCustomsCP { get; set; }
        public string returnCustomsCPName { get; set; }
        public string logisticsOrderCode { get; set; }
        /// <summary>
        /// 经过 2022-01-25 确认 状态码只包含2个一个手机AUDIT_Finish,STORAGE
        /// </summary>
        public string auditResult { get; set; }

        public string stagingReason { get; set; }
        
    }

    #endregion




}
