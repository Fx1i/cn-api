
using LL.Refound.Cainiao.Entity;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace LL.Refound.Cainiao.Application.Service
{


    public class CNAPIBaseRequestDto
    {
        public string msg_type { get; set; }

        public string msg_id { get; set; }

        public string logistics_interface { get; set; }




        /// <summary>
        /// 调用方编码
        /// </summary>
        public string from_code { get; set; }
        /// <summary>
        /// 合作伙伴编码
        /// </summary>
        public string partner_code { get; set; }

        public string data_digest { get; set; }


        public bool IsValid(string key, Encoding encoding)
        {
            var mden = MD5.Create();
            string sign = Convert.ToBase64String(mden.ComputeHash(encoding.GetBytes(logistics_interface + key)));

            //菜鸟测试用例
            //key = "key123";
            //string content = "hello1234";
            //string sign1 = Convert.ToBase64String(mden.ComputeHash(Encoding.UTF8.GetBytes(content + key)));

            return sign == data_digest;
        }
    }

    public class CNAPIBaseResponseDto
    {
        public bool success { get; set; }
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }

    public abstract class CNAPIBaseRequestReportDto
    {
        [Required]
        public string logisticsOrderCode { get; set; }
        [Required]
        public string trackingNumber { get; set; }
        [Required]
        public string @operator { get; set; }
        [Required]
        public string opCode { get; set; } = "0";//成功 0 / 失败 1
        public DateTime opTime { get; set; }
        public int timeZone { get; set; } = 8;//默认中国时间

        public void SetBaseInfo(CnOrderInfo cnOrderInfo, CNOption option, string Warehouse, DateTime? optime = null, int timeZone = 8)
        {
            logisticsOrderCode = cnOrderInfo.logisticsOrderCode;
            trackingNumber = cnOrderInfo.trackingNumber;
            @operator = option.logistic_provider_id[Warehouse];
            opTime = optime ?? DateTime.Now;
            this.timeZone = timeZone;
        }

      

    }
}
