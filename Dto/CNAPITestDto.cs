
using System;

namespace LL.Refound.Cainiao.Application.Service
{





    public class CNAPITestDto
    {
        public string TrackingNo { get; set; }

        /// <summary>
        /// 0表示获取一扫数据，1表示获取2扫数据
        /// </summary>
        public string MethodType { get; set; }
    }


    /// <summary>
    /// 微信mark模式
    /// </summary>
    public class CustomerWXAIInput
    {
        public string msgtype { get; set; } = "markdown";
        public Markdown markdown { get; set; }
    }

    public class Markdown
    {
        public string content { get; set; }
    }

}
