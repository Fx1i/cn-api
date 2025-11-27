
using System;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{
    public class L2CRequestParcelSigned : CNAPIBaseRequestReportDto
    {
        public string mailOrder;

        public string cpCode { get; set; }
        public string processType { get; set; } = "02";
        public DateTime? signedTime { get; set; }
    }

    public class L2CResponseParcelSigned : CNAPIBaseResponseDto
    {

    }
}
