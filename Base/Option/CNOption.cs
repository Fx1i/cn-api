using Furion.ConfigurableOptions;
using System;
using System.Collections.Generic;

namespace LL.Refound.Cainiao.Application.Service
{
    public class CNOption : IConfigurableOptions
    {
        /// <summary>
        /// 基础地址
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// 来源CP编号(即控制台上APPKEY绑定的资源编码)
        /// </summary>
        public Dictionary<string, string> logistic_provider_id { get; set; }
        /// <summary>
        /// 签名SecretKey 菜鸟为CP签发
        /// </summary>
        public string keys { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string @operator { get; set; }
    }

}
