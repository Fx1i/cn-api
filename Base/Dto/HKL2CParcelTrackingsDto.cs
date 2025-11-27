
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LL.Refound.Cainiao.Application.Service
{


    public class Rootobject
    {
        public string opTime { get; set; }
        public string trackingDescription { get; set; }
        public string logisticsOrderCode { get; set; }
        public string timeZone { get; set; }
        public string opCode { get; set; }
        public string trackingNumber { get; set; }
        public string opRemark { get; set; }
        public string _operator { get; set; }
    }




    #region  L2N 乐链请求菜鸟DTO



    /// <summary>
    /// 乐链扫描TrackingNo
    /// </summary>
    public class L2CRequestParcelTrackings
    {
        [Required]
        public DateTime opTime { get; set; }
        [StringLength(64)]
        public string trackingDescription { get; set; }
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

    public class L2CResponseParcelTrackings : CNAPIBaseResponseDto
    {
        public Orderinfo orderInfo { get; set; }

        public class Orderinfo
        {
            public string undeliverableOption { get; set; }
            public Parcel parcel { get; set; }
            public string bizType { get; set; }

            public string laneCode { get; set; }

            public string selfPickup { get; set; }
            public string logisticsOrderCode { get; set; }
            public string logisticsOrderCreateTime { get; set; }
            public string consoNo { get; set; }
            public string customsClearanceTime { get; set; }
            public string batchNo { get; set; }

            public string pending { get; set; }

            public string allForwardMailNo { get; set; }

            public string returnImportCustoms { get; set; }

            public string returnCustomsCP { get; set; }


            public string returnCustomsCPName { get; set; }

            public string processCode { get; set; }

            public string processReason { get; set; }

            public string returnChannel { get; set; }
            public string categoryFeature { get; set; }
            public string totalAmount { get; set; }
            public string parcelType { get; set; }
            public string customsChannelStatus { get; set; }
            public string consoLp { get; set; }
            public List<string> consoFirstLPList { get; set; }//二段场景下一段单号LIST
            public string unparcelSplitType { get; set; }
            public string totalWeight { get; set; }
            public string toPortCode { get; set; }
            public string customsClearanceType { get; set; }
            public string currency { get; set; }
            public string trackingNumber { get; set; }
            public string returnToHK { get; set; }
            public Returnparcel returnParcel { get; set; }


            /// <summary>
            /// 非必填
            /// </summary>
            public string forwardLogisticsOrderCode { get; set; }

            /// <summary>
            /// 非必填
            /// </summary>
            public string forwardWaybillNumber { get; set; }

            /// <summary>
            /// 逆向单据类型，UNREACHABLE-不可达 / BUYER_RETURN_HK-消退退香港 / BUYER_RETURN_CN -消退退国内
            /// </summary>
            public string reverseOrderType { get; set; }
        }

        public class Parcel
        {
            public Goodslist[] goodsList { get; set; }
        }

        public class Goodslist
        {
            public string localName { get; set; }
            public string priceUnit { get; set; }
            public string priceCurrency { get; set; }
            public string quantity { get; set; }
            public string productID { get; set; }
            public string cnName { get; set; }
            public string price { get; set; }
            public string name { get; set; }
        }

        public class Returnparcel
        {
            public string zipCode { get; set; }
            public Address address { get; set; }
            public string phone { get; set; }
            public string name { get; set; }
            public string mobile { get; set; }
            public string imID { get; set; }
            public string email { get; set; }
        }

        public class Address
        {
            public string country { get; set; }
            public string province { get; set; }
            public string city { get; set; }
            public string countryCode { get; set; }
            public string street { get; set; }
            public string district { get; set; }
            public string detailAddress { get; set; }
        }

    }

    #endregion



}
