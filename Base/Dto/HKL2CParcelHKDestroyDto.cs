
using System;

namespace LL.Refound.Cainiao.Application.Service
{
    
   /// <summary>
   /// 作废沿用通用销毁方法
   /// 
   /// </summary>

    public class L2CRequestParcelHKDestroy: CNAPIBaseRequestReportDto
    {
        public string imgUrl { get; set; }      
        public string opRemark { get; set; }
        public string trackingDescription { get; set; }        
    }


    public class L2CResponseParcelHKDestroy : CNAPIBaseResponseDto
    {

    }
}
