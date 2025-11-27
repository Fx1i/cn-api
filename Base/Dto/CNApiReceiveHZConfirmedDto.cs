
using LL.Refound.Cainiao.Entity;
using Newtonsoft.Json.Converters;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace LL.Refound.Cainiao.Application.Service
{

    /// <summary>
    /// 收到菜鸟的审核信息
    /// </summary>
    public class ReceiveHZConfirmedInput
    {
        public string logisticsOrderCode { get; set; }
        public string trackingNumber { get; set; }
        //public string auditResult { get; set; }
        //public string returnImportCustoms { get; set; }
        //public string returnCustomsCP { get; set; }
    }


}
