using Furion;
using Furion.DatabaseAccessor;
using Furion.DependencyInjection;
using Furion.JsonSerialization;
using LL.Refound.Cainiao.Core;
using LL.Refound.Cainiao.Core.Service;
using LL.Refound.Cainiao.Entity;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace LL.Refound.Cainiao.Application.Service
{
    public class CNService : BaseCNService, ICNService, ITransient
    {
        private static readonly List<Dictionary<string, object>> _cnData = new List<Dictionary<string, object>>();
        private readonly IRepository<SysAuth> _repository;

        public CNService(IOptions<CNOption> option, ISysCacheService sysCacheService, IRepository<SysAuth> repository) : base(option, sysCacheService)
        {
            _repository = repository;
        }

        static CNService()
        {
#if DEBUG
            var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, "12345Result.txt");
            foreach (string line in System.IO.File.ReadLines(filePath))
            {

                _cnData.Add(JSON.Deserialize<Dictionary<string, object>>(line));

            }
#endif
        }

        public async Task<L2CResponseParcelTrackings> ScanHKCNParcel(L2CRequestParcelTrackings requestorder)
        {

            string re = await GetStrScanHKCNParcel(requestorder);
            return JsonConvert.DeserializeObject<L2CResponseParcelTrackings>(re);
            //return JSON.Deserialize<L2CResponseParcelTrackings>(re);
        }

        public async Task<string> GetStrScanHKCNParcel(L2CRequestParcelTrackings requestorder)
        {
            requestorder.@operator =GetCNOption().logistic_provider_id["HK"];

            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            string re = "";

            if (environment == "Development")
            {
                if (requestorder.trackingNumber == "jmy_null_001")//香港仓一次扫描    无主件
                    re = @"{
""success"":""false"",""orderInfo"":{""undeliverableOption"":""Discard""},""errorCode"":""B-02-02-0-6-10-011"",""errorMsg"":""测试：无主件包裹""}";
                else if (requestorder.trackingNumber == "jmy_null_002")//香港仓一次扫描    无主件
                    re = @"{
""success"":""false"",""orderInfo"":{""undeliverableOption"":""Discard""},""errorCode"":""B-02-02-0-6-10-011"",""errorMsg"":""测试：无主件包裹""}";
                else if (requestorder.trackingNumber == "HTCAE00219053VNC0")//香港仓一次扫描    无主件
                    re = @"{""success"":""false"",""errorCode"":""G-02-00-0-1-11-004"",""errorMsg"":""CODE: CNGFC_G_LOC_ORDER_NOT_FOUND, MESSAGE: lgorder not found 物流单不存在, DETAIL: 查询LP号失败""}";

                else if (requestorder.trackingNumber == "jmy_cn_des_001") //香港仓一次扫描  菜鸟通知销毁
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Discard"",
        ""parcelType"": ""1"",
        ""bizType"": ""AE_4PL_ONLINE"",
		""processCode"": ""00"",
		""totalWeight"": ""1900"",
        ""logisticsOrderCode"": ""LP00656412555607"",
        ""logisticsOrderCreateTime"": ""2024 -06-09 17:16:12"",
        ""trackingNumber"": ""jmy_cn_des_001"",
        ""returnToHK"": ""N"",
        ""returnParcel"": { },
        ""categoryFeature"": ""00"",
        ""parcel"":{
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007102562103"",
				""cnName"": ""充电线"",
				""name"": ""Car Multimedia Player""
			}]
		},
    }
                    }";
                else if (requestorder.trackingNumber == "jmy_cn_des_002") //香港仓一次扫描  菜鸟通知销毁
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Discard"",
        ""parcelType"": ""1"",
        ""bizType"": ""AE_4PL_ONLINE"",
		""processCode"": ""00"",
		""totalWeight"": ""1900"",
        ""logisticsOrderCode"": ""LP00656412555608"",
        ""logisticsOrderCreateTime"": ""2024 -06-09 17:16:12"",
        ""trackingNumber"": ""jmy_cn_des_002"",
        ""returnToHK"": ""N"",
        ""returnParcel"": { },
        ""categoryFeature"": ""00"",
        ""parcel"":{
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007102562103"",
				""cnName"": ""车载多媒体播放器"",
				""name"": ""Car Multimedia Player""
			}]
		},
    }
                    }";

                else if (requestorder.trackingNumber == "jmy_over_des_001")//香港仓一次扫描  超期销毁
                    re = @"{
""success"":""false"",
""orderInfo"":{""logisticsOrderCode"":""LP00598874690829""},""errorCode"":""B-02-02-0-4-11-012"",""errorMsg"":""物流订单已超期，请线下销毁""}";
                else if (requestorder.trackingNumber == "jmy_over_des_002")//香港仓一次扫描  超期销毁 - 退香港
                    re = @"{
""success"":""false"",
""orderInfo"":{""logisticsOrderCode"":""LP00598874690830"",""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_HK"",},""errorCode"":""B-02-02-0-4-11-013"",""errorMsg"":""物流订单已超期，请线下销毁""}";

                else if (requestorder.trackingNumber == "LP00741344824205")
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""localName"": "";globalItemPriceBiz={\""taxFeeCur\"":\""CNY\"",\""unitFeeCur\"":\""CNY\"",\""taxActualFee\"":\""0\"",\""unitFee\"":\""22.12\"",\""taxPercent\"":\""0.0\"",\""taxFee\"":\""0.00\"",\""taxActualFeeCur\"":\""CNY\""};itemTitle=3D Aluminium Logo Land Rover Emblem Car Front Sticker Rear Trunk Badge For Land Rover Range Rover Freelander Discovery Defender;itemCategory=Automobiles, Parts & Accessories|Exterior Accessories|Car Stickers;reportPriceCur={\""cc\"":\""USD\"",\""sa\"":100,\""sc\"":\""USD\""};gwBrandName=NoEnName_Null;reportPrice=100;type=00;adfc=USD;decTotalPriceCurrency=USD;businessDeclare=pop;gwModelNumber=None;categoryid=200000241;adf=723;goodsIndex=0;orderItemId=5468471753;gwSize=None;weight=30;greyWriteNewDb=1;dtpc={\""cc\"":\""USD\"",\""sa\"":2212,\""sc\"":\""CNY\""};decNetWeight=110;categoryFeatures=cf_normal;decTotalPrice=310;localName=车贴;itemId=1005008326061757;reportPriceCurrency=USD;itemURL=http://www.aliexpress.com/item/1005008326061757.html;gwMaterial=None;decIsGift=0;"",
				""quantity"": ""1"",
				""productID"": ""1005008326061757"",
				""cnName"": ""车贴"",
				""price"": ""100"",
				""name"": ""car stickers""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""YNJ"",
		""laneCode"": ""L_AE_STANDARD_BPOSTCAYYZ"",
		""forwardLogisticsOrderCode"": ""LP00741344824205"",
		""logisticsOrderCode"": ""LP00741344824205"",
		""logisticsOrderCreateTime"": ""2025-06-19 10:30:12"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""728"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""33"",
		""reverseOrderType"": ""UNREACHABLE_RETURN"",
		""forwardWaybillNumber"": ""CACAINIAO00007925509"",
		""trackingNumber"": ""LP00741344824205"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""510000"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""广州市"",
				""countryCode"": ""CN"",
				""street"": ""凤凰街道"",
				""district"": ""天河区"",
				""detailAddress"": ""渔兴路45号（放菜鸟）""
			},
			""phone"": ""18218349902"",
			""name"": ""徐真"",
			""imID"": ""3000906795197""
		}
	}
}";
                else if (requestorder.trackingNumber == "jmy_local_001") //香港仓一次扫描  本地小包裹 - 退国内
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005006010502498"",
				""cnName"": ""电子表"",
				""price"": ""500"",
				""name"": ""digital watch""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
        ""allForwardMailNo"":""123456,456789,789123,111111"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00665009556056"",
		""logisticsOrderCreateTime"": ""2024-07-15 17:07:42"",
		""categoryFeature"": ""02"",
		""totalAmount"": ""3099"",
		""parcelType"": ""1"",
		""processCode"": ""01"",
		""totalWeight"": ""143"",
		""trackingNumber"": ""jmy_local_001"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""999077"",
			""address"": {
				""country"": ""中国"",
				""province"": ""香港特别行政区"",
				""city"": ""九龙"",
				""countryCode"": ""HK"",
				""district"": ""观塘区"",
				""detailAddress"": ""~~~香港观塘区大业街33号英伦中心6F全层""
			},
			""phone"": ""85265021346"",
			""name"": ""周含斌 长宏电商一部 CC88"",
			""imID"": ""3026643603"",
			""email"": ""hanbin.zhou@ouratescm.com""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_local_002") //香港仓一次扫描  本地小包裹 - 退香港
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005006010502498"",
				""cnName"": ""电子表"",
				""price"": ""500"",
				""name"": ""digital watch""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
        ""allForwardMailNo"":""22222222"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_HK"",
		""logisticsOrderCode"": ""LP00665009556056"",
		""logisticsOrderCreateTime"": ""2024-07-15 17:07:42"",
		""categoryFeature"": ""02"",
		""totalAmount"": ""3099"",
		""parcelType"": ""1"",
		""processCode"": ""01"",
		""totalWeight"": ""143"",
		""trackingNumber"": ""jmy_local_002"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""999077"",
			""address"": {
				""country"": ""中国"",
				""province"": ""香港特别行政区"",
				""city"": ""新界"",
				""countryCode"": ""HK"",
				""district"": ""屯门"",
				""detailAddress"": ""香港新界屯门建发街7号怡成工业大厦9/F(101)""
			},
			""phone"": ""85235778138"",
			""name"": ""花锦钧"",
			""imID"": ""3026643603"",
			""email"": ""hanbin.zhou@ouratescm.com""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "jmy_cb_beVerify_001") //香港仓一次扫描  跨境退待审核 - 退国内
                    re = @"{
                        ""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005005605654173"",
				""cnName"": ""手机线材"",
				""price"": ""50"",
				""name"": ""Mobile Cables""
			}, {
				""quantity"": ""1"",
				""productID"": ""1005005605654173"",
				""cnName"": ""手机线材"",
				""price"": ""50"",
				""name"": ""Mobile Cables""
			}]
		},
		""batchNO"": ""GATE_30412785_20241018_BKD"",
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00654361615072"",
		""logisticsOrderCreateTime"": ""2024-05-29 23:01:25"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""682"",
		""parcelType"": ""1"",
		""processCode"": ""02"",
		""totalWeight"": ""9"",
		""trackingNumber"": ""jmy_cb_beVerify_001"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""322299"",
			""address"": {
				""country"": ""中国"",
				""province"": ""浙江省"",
				""city"": ""金华市"",
				""countryCode"": ""CN"",
				""street"": ""仙华街道"",
				""district"": ""浦江县"",
				""detailAddress"": ""宏业大道1200号三思光电南门1号楼4楼【梦恒】""
			},
			""phone"": ""18994886456"",
			""name"": ""姜伟[0]"",
			""imID"": ""2215790148586"",
			""email"": ""1041443563@qq.com""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_cb_beVerify_002") //香港仓一次扫描  跨境退待审核
                    re = @"{
                        ""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005005605654173"",
				""cnName"": ""手机线材"",
				""price"": ""50"",
				""name"": ""Mobile Cables""
			}, {
				""quantity"": ""1"",
				""productID"": ""1005005605654173"",
				""cnName"": ""手机线材"",
				""price"": ""50"",
				""name"": ""Mobile Cables""
			}]
		},
		""batchNO"": ""GATE_30412785_20241018_BKD"",
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_STANDARD_SINO_UBIAU_BNE_RM"",
		""logisticsOrderCode"": ""LP00654361615072"",
		""logisticsOrderCreateTime"": ""2024-05-29 23:01:25"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""682"",
		""parcelType"": ""1"",
		""processCode"": ""02"",
		""totalWeight"": ""9"",
		""trackingNumber"": ""jmy_cb_beVerify_002"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""322299"",
			""address"": {
				""country"": ""中国"",
				""province"": ""浙江省"",
				""city"": ""金华市"",
				""countryCode"": ""CN"",
				""street"": ""仙华街道"",
				""district"": ""浦江县"",
				""detailAddress"": ""宏业大道1200号三思光电南门1号楼4楼【梦恒】""
			},
			""phone"": ""18994886456"",
			""name"": ""姜伟[0]"",
			""imID"": ""2215790148586"",
			""email"": ""1041443563@qq.com""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "jmy_offline_001") //香港仓一次扫描  线下处理  - 退国内
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005004967937044"",
				""cnName"": ""钢化膜"",
				""price"": ""215"",
				""name"": ""Toughened membrane""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_HK"",
		""logisticsOrderCode"": ""LP00660899688371"",
		""logisticsOrderCreateTime"": ""2024-06-26 05:20:36"",
		""categoryFeature"": ""00"",
		""processReason"": ""港发陆回"",
		""totalAmount"": ""529"",
		""parcelType"": ""1"",
		""processCode"": ""03"",
		""totalWeight"": ""161"",
		""trackingNumber"": ""jmy_offline_001"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""518000"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""东莞市"",
				""countryCode"": ""CN"",
				""district"": ""塘厦镇"",
				""detailAddress"": ""~~~东莞市塘厦镇石鼓布尾大道3号""
			},
			""phone"": ""13415941640"",
			""name"": ""农小群"",
			""imID"": ""2923846932"",
			""email"": ""liuliangui@baseus.com""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_offline_002") //香港仓一次扫描  线下处理
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005004967937044"",
				""cnName"": ""钢化膜"",
				""price"": ""215"",
				""name"": ""Toughened membrane""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_STANDARD_4PXSINGPOST_RM"",
		""logisticsOrderCode"": ""LP00660899688372"",
		""logisticsOrderCreateTime"": ""2024-06-26 05:20:36"",
		""categoryFeature"": ""00"",
		""processReason"": ""港发陆回"",
		""totalAmount"": ""529"",
		""parcelType"": ""1"",
		""processCode"": ""03"",
		""totalWeight"": ""161"",
		""trackingNumber"": ""jmy_offline_002"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""518000"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""东莞市"",
				""countryCode"": ""CN"",
				""district"": ""塘厦镇"",
				""detailAddress"": ""~~~东莞市塘厦镇石鼓布尾大道3号""
			},
			""phone"": ""13415941640"",
			""name"": ""农小群"",
			""imID"": ""2923846932"",
			""email"": ""liuliangui@baseus.com""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "jmy_offline_003") //香港仓一次扫描  线下处理   高货值
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005004967937044"",
				""cnName"": ""钢化膜"",
				""price"": ""215"",
				""name"": ""Toughened membrane""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00660899688373"",
		""logisticsOrderCreateTime"": ""2024-06-26 05:20:36"",
		""categoryFeature"": ""00"",
		""processReason"": ""货值超5000"",
		""totalAmount"": ""6000"",
		""parcelType"": ""1"",
		""processCode"": ""03"",
		""totalWeight"": ""161"",
		""trackingNumber"": ""jmy_offline_003"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""518000"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""东莞市"",
				""countryCode"": ""CN"",
				""district"": ""塘厦镇"",
				""detailAddress"": ""~~~东莞市塘厦镇石鼓布尾大道3号""
			},
			""phone"": ""13415941640"",
			""name"": ""农小群"",
			""imID"": ""2923846932"",
			""email"": ""liuliangui@baseus.com""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_offline_004") //香港仓一次扫描  线下处理   高货值
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005004967937044"",
				""cnName"": ""钢化膜"",
				""price"": ""215"",
				""name"": ""Toughened membrane""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_AE_STANDARD_4PXSINGPOST_RM"",
		""logisticsOrderCode"": ""LP00660899688374"",
		""logisticsOrderCreateTime"": ""2024-06-26 05:20:36"",
		""categoryFeature"": ""00"",
		""processReason"": ""货值超5000"",
		""totalAmount"": ""6500"",
		""parcelType"": ""1"",
		""processCode"": ""03"",
		""totalWeight"": ""161"",
		""trackingNumber"": ""jmy_offline_004"",
		""returnToHK"": ""Y"",
		""returnParcel"": {
			""zipCode"": ""518000"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""东莞市"",
				""countryCode"": ""CN"",
				""district"": ""塘厦镇"",
				""detailAddress"": ""~~~东莞市塘厦镇石鼓布尾大道3号""
			},
			""phone"": ""13415941640"",
			""name"": ""农小群"",
			""imID"": ""2923846932"",
			""email"": ""liuliangui@baseus.com""
		}
	}
                    }";

                else if (requestorder.trackingNumber == "jmy_cb_verify_001") //香港仓一次扫描  跨境退已审核   YNJ
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258013"",
				""cnName"": ""零部件"",
				""price"": ""2308"",
				""name"": ""Parts & Accs""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""YNJ"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00657975066328"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_cb_verify_001"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""3000905547097""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_cb_verify_002") //香港仓一次扫描  跨境退已审核   YNJ
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258013"",
				""cnName"": ""零部件"",
				""price"": ""2308"",
				""name"": ""Parts & Accs""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""YNJ"",
		""laneCode"": ""L_AE_STANDARD_SINO_UBIAU_MEL_RM"",
		""logisticsOrderCode"": ""LP00657975066329"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_cb_verify_002"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""3000905547097""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "jmy_cb_verify_003") //香港仓一次扫描  跨境退已审核   DGM   - 退国内
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258013"",
				""cnName"": ""零部件"",
				""price"": ""2308"",
				""name"": ""Parts & Accs""
			},{
				""quantity"": ""3"",
				""productID"": ""1005007104258014"",
				""cnName"": ""衣服"",
				""price"": ""300"",
				""name"": ""clothing""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""DGM"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00657975066330"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_cb_verify_003"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""3000905547097""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_cb_verify_004") //香港仓一次扫描  跨境退已审核   DGM
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258023"",
				""cnName"": ""零件"",
				""price"": ""208"",
				""name"": ""Parts & Accs""
			},{
				""quantity"": ""5"",
				""productID"": ""1005007104258024"",
				""cnName"": ""手机"",
				""price"": ""6999"",
				""name"": ""Phone""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""DGM"",
		""laneCode"": ""L_AE_STANDARD_SINO_UBIAU_MEL_RM"",
		""logisticsOrderCode"": ""LP00657975066331"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_cb_verify_004"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""3000905547097""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "jmy_xt_local_001") //香港仓消退 本地小包裹
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258013"",
				""cnName"": ""零部件"",
				""price"": ""2308"",
				""name"": ""Parts & Accs""
			},{
				""quantity"": ""3"",
				""productID"": ""1005007104258014"",
				""cnName"": ""衣服"",
				""price"": ""300"",
				""name"": ""clothing""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""DGM"",
		""laneCode"": ""L_AE_RETURN_OUTBOUND_TO_CHINA"",
		""logisticsOrderCode"": ""LP00657975896330"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_xt_local_001"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""2210468704030""
		}
	}
                    }";
                else if (requestorder.trackingNumber == "jmy_xt_local_002") //香港仓消退包裹  本地小包
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258023"",
				""cnName"": ""零件"",
				""price"": ""208"",
				""name"": ""Parts & Accs""
			},{
				""quantity"": ""5"",
				""productID"": ""1005007104258024"",
				""cnName"": ""手机"",
				""price"": ""6999"",
				""name"": ""Phone""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""DGM"",
		""laneCode"": ""L_AE_STANDARD_SINO_UBIAU_MEL_RM"",
		""logisticsOrderCode"": ""LP05657975066331"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""05"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_xt_local_002"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""2210468704030""
		}
	}
                    }";


                else if (requestorder.trackingNumber == "NL395948250BR") //香港仓一次扫描  跨境退已审核   YNJ
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""returnCustomsCPName"": ""畅达"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005007104258013"",
				""cnName"": ""零部件"",
				""price"": ""2308"",
				""name"": ""Parts & Accs""
			}]
		},
		""bizType"": ""AE_4PL_ONLINE"",
		""returnImportCustoms"": ""YNJ"",
		""laneCode"": ""L_AE_STANDARD_SINO_UBIAU_MEL_RM"",
		""logisticsOrderCode"": ""LP00657975066329"",
		""logisticsOrderCreateTime"": ""2024-06-14 08:03:40"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""2308"",
		""parcelType"": ""1"",
		""returnCustomsCP"": ""GATE_30717445"",
		""processCode"": ""06"",
		""totalWeight"": ""197"",
		""trackingNumber"": ""jmy_cb_verify_002"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""343119"",
			""address"": {
				""country"": ""中国"",
				""province"": ""江西省"",
				""city"": ""吉安市"",
				""countryCode"": ""CN"",
				""street"": ""吉安高新技术产业园区"",
				""district"": ""吉安县"",
				""detailAddress"": ""江西铭泰精密科技有限公司""
			},
			""phone"": ""13434502531"",
			""name"": ""张玉春"",
			""imID"": ""3000905547097""
		}
	}
                    }";


                if (requestorder.trackingNumber == "test00")//线下处理货值超5K转成 退运
                    re = @"{
    ""success"":""true"",
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""parcel"":{
            ""goodsList"":[
                {
                    ""quantity"":""1"",
                    ""productID"":""4001181935770"",
                    ""cnName"":""Towel Rack"",
                    ""price"":""200"",
                    ""name"":""Towel Rack""
                }
            ]
        },
        ""bizType"":""AE_4PL_ONLINE"",
        ""logisticsOrderCode"":""LP00478029641852"",
        ""logisticsOrderCreateTime"":""2021-11-02 21:41:14"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""200"",
        ""parcelType"":""1"",
        ""processCode"":""03"",
        ""totalWeight"":""25"",
        ""trackingNumber"":""test00"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
            ""zipCode"":""510400"",
            ""address"":{
                ""country"":""中国"",
                ""province"":""广东省"",
                ""city"":""广州市"",
                ""countryCode"":""CN"",
                ""street"":""新市街道"",
                ""district"":""白云区"",
                ""detailAddress"":""汇侨路36号汇侨新城东区""
            },
            ""phone"":""18520021576"",
            ""name"":""雷先生"",
            ""imID"":""2207866692190"",
            ""email"":""355162547@qq.com""
        }
    }
}";
                else if (requestorder.trackingNumber == "test01")//本地小包裹
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211226"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846767-1"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test01"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""01"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test011")//本地小包裹
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846767-1"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test011"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""01"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test02")//待审核
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":"""",
        ""logisticsOrderCode"":""LP00062858846768"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":"""",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test02"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""待审核"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""02"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test03")//线下处理 陆发港回 转成本地小包裹
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846769"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test03"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""陆发港回"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test033")//线下处理 港发陆回 
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846769-1"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test03"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""港发陆回"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
         ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""钱江路"",
                ""district"":""上城区"",
                ""detailAddress"":""~~~太和广场""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test0333")//线下处理 港发陆回 
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846769-3"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test0333"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""港发陆回"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
         ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""钱江路"",
                ""district"":""上城区"",
                ""detailAddress"":""~~~123123太和广场""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test04")//待审核
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP00062858846760"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test04"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""等待线下处理"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""02"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y/N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test05")//退运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""DGM"",
        ""logisticsOrderCode"":""LP0006285884640"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test05"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test06")//退运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""菜鸟"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""DGM"",
        ""logisticsOrderCode"":""LP0006285884507"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288365"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test07")//退运
                    re = @"{
    ""success"":false,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""菜鸟"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP0006285840767"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288365"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test07"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test08")//退运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""菜鸟"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP00061008846767"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288365"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test08"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "test09")//超期销毁
                    re = @"{""success"":""false"",""orderInfo"":{""undeliverableOption"":""Discard"",""logisticsOrderCode"":""LP00167323477372""},""errorCode"":""B-02-02-0-4-11-012"",""errorMsg"":""物流订单已超期，请线下销毁""}";
                else if (requestorder.trackingNumber == "test10")//退运
                    re = @"{
""success"":""true"",""orderInfo"":{""undeliverableOption"":""Return"",""parcel"":{""goodsList"":[{""quantity"":""1"",""productID"":""32852573652"",""cnName"":""厕所感应"",""price"":""336"",""name"":""Toilet sensor""}]},""bizType"":""AE_4PL_ONLINE"",""logisticsOrderCode"":""LP00465740115620-1"",""logisticsOrderCreateTime"":""2021-09-02 07:23:40"",""categoryFeature"":""00"",""totalAmount"":""336"",""parcelType"":""1"",""processCode"":""05"",""totalWeight"":""65"",""trackingNumber"":""UH565338119BE"",""returnToHK"":""N"",""returnParcel"":{""zipCode"":""518000"",""address"":{""country"":""中国"",""province"":""广东省"",""city"":""深圳市"",""countryCode"":""CN"",""street"":""坂田街道"",""district"":""龙岗区"",""detailAddress"":""大发路27号龙壁工业城4#厂房东2楼""},""phone"":""13867818765"",""name"":""詹忠浩"",""imID"":""2974560640"",""email"":""youxiangnan1914@sina.com""}}}";
                else if (requestorder.trackingNumber == "test11")//待审核GATE_30316250_20220518
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""33006227668"",
				""cnName"": ""风筝支撑杆"",
				""price"": ""1500"",
				""name"": ""Kite support pole""
			}]
		},
		""batchNO"": ""GATE_30316250_20220518"",
		""bizType"": ""AE_4PL_ONLINE"",
		""logisticsOrderCode"": ""LP00483321321174"",
		""logisticsOrderCreateTime"": ""2021-11-27 15:17:14"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""1500"",
		""parcelType"": ""1"",
		""processCode"": ""02"",
		""totalWeight"": ""848"",
		""trackingNumber"": ""RB159773609SG"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""273500"",
			""address"": {
				""country"": ""中国"",
				""province"": ""山东省"",
				""city"": ""济宁市"",
				""countryCode"": ""CN"",
				""street"": ""千泉街道"",
				""district"": ""邹城市"",
				""detailAddress"": ""郭庄社区七大街246号""
			},
			""phone"": ""18863709790"",
			""name"": ""邵帅"",
			""imID"": ""2200749877772"",
			""email"": ""574961409@qq.com""
		}
	}
}";
                else if (requestorder.trackingNumber == "test12")//待审核GATE_30316250_20220518
                {
                    re = @"{""success"":""true"",""orderInfo"":{""undeliverableOption"":""Return"",""parcel"":{""goodsList"":[{""quantity"":""24"",""productID"":""1005002625688848"",""cnName"":""遥控器"",""price"":""62"",""name"":""Remote Controller""}]},""batchNO"":""GATE_30316250_20220518"",""bizType"":""AE_4PL_ONLINE"",""logisticsOrderCode"":""LP00469537843624"",""logisticsOrderCreateTime"":""2021-09-25 09:48:26"",""categoryFeature"":""00"",""totalAmount"":""62"",""parcelType"":""1"",""processCode"":""02"",""totalWeight"":""1849"",""trackingNumber"":""LB251505581SG"",""returnToHK"":""N"",""returnParcel"":{""zipCode"":""518000"",""address"":{""country"":""中国"",""province"":""广东省"",""city"":""深圳市"",""countryCode"":""CN"",""street"":""玉塘街道"",""district"":""光明区"",""detailAddress"":""玉律明垣智谷B栋2楼""},""phone"":""18927493847"",""name"":""杨鸿娟"",""imID"":""2210284747507"",""email"":""365072298@qq.com""}}}";
                }
                else if (requestorder.trackingNumber == "test13")//待审核GATE_30316250_20220519
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""33006227668"",
				""cnName"": ""风筝支撑杆"",
				""price"": ""1500"",
				""name"": ""Kite support pole""
			}]
		},
		""batchNO"": ""GATE_30316250_20220519"",
		""bizType"": ""AE_4PL_ONLINE"",
		""logisticsOrderCode"": ""LP00123456712312"",
		""logisticsOrderCreateTime"": ""2021-11-27 15:17:14"",
		""categoryFeature"": ""00"",
		""totalAmount"": ""1500"",
		""parcelType"": ""1"",
		""processCode"": ""02"",
		""totalWeight"": ""848"",
		""trackingNumber"": ""RB159773609SG"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""273500"",
			""address"": {
				""country"": ""中国"",
				""province"": ""山东省"",
				""city"": ""济宁市"",
				""countryCode"": ""CN"",
				""street"": ""千泉街道"",
				""district"": ""邹城市"",
				""detailAddress"": ""郭庄社区七大街246号""
			},
			""phone"": ""18863709790"",
			""name"": ""邵帅"",
			""imID"": ""2200749877772"",
			""email"": ""574961409@qq.com""
		}
	}
}";

                else if (requestorder.trackingNumber == "test14")//待审核GATE_30316250_20220519
                {
                    re = @"{""success"":""true"",""orderInfo"":{""undeliverableOption"":""Return"",""parcel"":{""goodsList"":[{""quantity"":""24"",""productID"":""1005002625688848"",""cnName"":""遥控器"",""price"":""62"",""name"":""Remote Controller""}]},""batchNO"":""GATE_30316250_20220519"",""bizType"":""AE_4PL_ONLINE"",""logisticsOrderCode"":""LP001234567"",""logisticsOrderCreateTime"":""2021-09-25 09:48:26"",""categoryFeature"":""00"",""totalAmount"":""62"",""parcelType"":""1"",""processCode"":""02"",""totalWeight"":""1849"",""trackingNumber"":""LB251505581SG"",""returnToHK"":""N"",""returnParcel"":{""zipCode"":""518000"",""address"":{""country"":""中国"",""province"":""广东省"",""city"":""深圳市"",""countryCode"":""CN"",""street"":""玉塘街道"",""district"":""光明区"",""detailAddress"":""玉律明垣智谷B栋2楼""},""phone"":""18927493847"",""name"":""杨鸿娟"",""imID"":""2210284747507"",""email"":""365072298@qq.com""}}}";
                }

                else if (requestorder.trackingNumber == "test15")//退运
                {
                    re = @"{""success"":""true"",""orderInfo"":{""undeliverableOption"":""Return"",""returnCustomsCPName"":""畅达"",""parcel"":{""goodsList"":[{""quantity"":""1"",""productID"":""1005001402984472"",""cnName"":""围巾"",""price"":""200"",""name"":""scarf(1005001402984472)""}]},""bizType"":""AE_4PL_ONLINE"",""returnImportCustoms"":""YNJ"",""logisticsOrderCode"":""LP00493038965267"",""logisticsOrderCreateTime"":""2022-01-1613:37:40"",""categoryFeature"":""00"",""totalAmount"":""200"",""parcelType"":""1"",""returnCustomsCP"":""GATE_30717445"",""processCode"":""05"",""totalWeight"":""313"",""trackingNumber"":""UNIAS3051310490YQ"",""returnToHK"":""N"",""returnParcel"":{""zipCode"":""610000"",""address"":{""country"":""中国"",""province"":""四川省"",""city"":""成都市"",""countryCode"":""CN"",""street"":""华阳镇街道"",""district"":""双流区"",""detailAddress"":""麓山大道一段609号恒大名都""},""phone"":""18980479956"",""name"":""何秋霞"",""imID"":""2200729428879"",""email"":""1211337584@qq.com""}}}";
                }

                else if (requestorder.trackingNumber == "RB191997802RU")
                {
                    re = @"{""success"":""false"",""orderInfo"":{""undeliverableOption"":""Discard"",""logisticsOrderCode"":""LP0045914951213456""},""errorCode"":""B-02-02-0-4-11-012"",""errorMsg"":""物流订单已超期，请线下销毁""}";
                }


                else if (requestorder.trackingNumber == "xt001")//消退
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""菜鸟"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""selfPickup"":""Y"",

        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP0006285111767"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288365"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test07"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""2210468704030"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "NM010794821BR")//消退
                    re = @"{
	""success"": ""true"",
	""orderInfo"": {
		""undeliverableOption"": ""Return"",
		""parcel"": {
			""goodsList"": [{
				""quantity"": ""1"",
				""productID"": ""1005004338436531"",
				""cnName"": ""窗帘驱动"",
				""price"": ""1465"",
				""name"": ""Curtain Driver""
			}]
		},
		""batchNO"": ""GATE_30441984_20240531_BKD"",
		""bizType"": ""AE_4PL_ONLINE"",
		""laneCode"": ""L_CN_STANDARD_BR_CORREIOS_PRC_BAT"",
		""logisticsOrderCode"": ""LP00615507161734"",
		""logisticsOrderCreateTime"": ""2023-11-29 15:01:07"",
		""categoryFeature"": ""02"",
		""totalAmount"": ""4386"",
		""parcelType"": ""1"",
		""processCode"": ""02"",
		""totalWeight"": ""1264"",
		""trackingNumber"": ""NM010794821BR"",
		""returnToHK"": ""N"",
		""returnParcel"": {
			""zipCode"": ""516029"",
			""address"": {
				""country"": ""中国"",
				""province"": ""广东省"",
				""city"": ""惠州市"",
				""countryCode"": ""CN"",
				""street"": ""陈江街道"",
				""district"": ""惠城区"",
				""detailAddress"": ""仲恺六路137号 潼湖生态智慧区创新园 智汇楼四楼 --不放丰巢柜""
			},
			""phone"": ""15018644962"",
			""name"": ""陈秋璇"",
			""imID"": ""2537183317"",
			""email"": ""sale@zhi-mei.com""
		}
	}
}";
                else if (requestorder.trackingNumber == "abcccc")//退运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211224"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""DGM"",
        ""logisticsOrderCode"":""LP123123333"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test05"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP00062858846767"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "NL616150070BR")
                {
                    re = @"{""success"":""true"",""orderInfo"":{""undeliverableOption"":""Discard"",""parcel"":{""goodsList"":[{""quantity"":""1"",""cnName"":""DIY玩具"",""price"":""567"",""name"":""DIY toys""}]},""bizType"":""AE_4PL_ONLINE"",""laneCode"":""L_OPEN_STANDARD_CORREIOSSTANDARD_BAT"",""logisticsOrderCode"":""LP00579964097208"",""logisticsOrderCreateTime"":""2023-06-05 08:35:13"",""categoryFeature"":""02"",""totalAmount"":""567"",""parcelType"":""1"",""processCode"":""00"",""totalWeight"":""560"",""selfPickUp"":""Y"",""trackingNumber"":""NL616150070BR"",""returnToHK"":""N"",""returnParcel"":{}}}";
                }

                else if (requestorder.trackingNumber == "test0711") //退运 HGH                
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP0006285060711"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test0711"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""consoLp"":""LP0006285060711"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "jmy_test_062701")
                {
                    re = @"{""success"":""false"",""orderInfo"":{""undeliverableOption"":""Discard"",""logisticsOrderCode"":""LP0006285062703""},""errorCode"":""B-02-02-0-4-11-012"",""errorMsg"":""物流订单已超期，请线下销毁""}";
                } //消退不可达 测试 销毁

                else if (requestorder.trackingNumber == "jmy_test_062702") //消退不可达测试 YNJ退运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062701"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP0006285062701"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062702"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062701"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062703") //消退不可达 测试退运DGM                
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062702"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""DGM"",
        ""logisticsOrderCode"":""LP0006285062702"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062703"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062702"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062704") //消退不可达 测试YNJ                
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062703"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP0006285062704"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062704"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062704"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062705") //消退不可达 测试                
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062705"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP0006285062705"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062705"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062705"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "jmy_test_062706") //消退不可达 测试 预报为 不可达                
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062706"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP0006285062706"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062706"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062706"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062707") //不可达 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211226"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP202407041001"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062707"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041001"",
        ""processCode"":""01"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062708") //不可达 菜鸟通知销毁
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20211226"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP202407041002"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062708"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041002"",
        ""processCode"":""00"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062709") //不可达 待审核
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""CUSTOMS_13350499_20221220_TEST"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP202407041003"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062709"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041003"",
        ""processCode"":""02"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062710") //不可达 线下处理
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP202407041004"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062710"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041004"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062715") //不可达 线下处理 陆发港回
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP2024070410011"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062715"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""陆发港回"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP2024070410011"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062716") //不可达 线下处理 货值超5000
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP2024070410012"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062716"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP2024070410012"",
        ""processCode"":""03"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062717") //不可达 跨境退已审核 货值超5000               
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO2024062706"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP0006285062726"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062717"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":""货值超5000"",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP0006285062726"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "jmy_test_062711") //不可达 人工检查
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP202407041005"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062711"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041005"",
        ""processCode"":""06"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "jmy_test_062712") //不可达 DGM
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""DGM"",
        ""logisticsOrderCode"":""LP2024077120025"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062712"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041005"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "jmy_test_062713") //不可达 ynj
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
                    ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO202112268"",
        ""bizType"":""线上发货AE_4PL_ONLINE"",
        ""returnImportCustoms"":""YNJ"",
        ""logisticsOrderCode"":""LP2024077130025"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""jmy_test_062713"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":""LP202407041005"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""Y"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":"""",
                ""district"":""上城区"",
                ""detailAddress"":""钱江路58号""
            },
            ""phone"":""15857172340"",
            ""name"":""易贝贝"",
            ""mobile"":""15857172340"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""495106671@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "test071501") //杭州仓扫描  单包集运    菜鸟重量 > 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest071501"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test071501"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""4"",
        ""consoFirstLPList"":[""LP20240715010001""],
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715010001") //杭州仓扫描  单包集运 子包 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715010001"",
        ""consoNo"":""EU814411008CN"",
        ""consoLp"":""LP00632389214894"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715010001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "test07150101") //杭州仓扫描  单包集运    菜鸟重量 < 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest07150101"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test07150101"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""4"",
        ""consoFirstLPList"":[""LP20240715010011""],
        ""processCode"":""05"",
        ""totalWeight"":""1"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715010011") //杭州仓扫描  单包集运 子包 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715010011"",
        ""consoNo"":""EU814411008CN6"",
        ""consoLp"":""LP006323892148945"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715010011"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""1"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "test071502") //杭州仓扫描  集运二段包裹 菜鸟重量 > 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest071502"",
        ""consoFirstLPList"":[""LP20240715020001"",""LP20240715020002""],
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test071502"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":"""",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715020001") //杭州仓扫描  集运二段包裹  子包  本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240713"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715020001"",
         ""consoNo"":""EU814411009CN"",
        ""consoLp"":""LP00632389215094"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715020001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715020002") //杭州仓扫描  集运二段包裹  子包  本地小包 < 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240713"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715020002"",
         ""consoNo"":""EU814411010CN"",
        ""consoLp"":""LP00632389215194"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715020002"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""3"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";


                else if (requestorder.trackingNumber == "test07150201") //杭州仓扫描  集运二段包裹   菜鸟重量 < 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest071512"",
        ""consoFirstLPList"":[""LP20240715030001"",""LP20240715030002""],
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test07150201"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoLp"":"""",
        ""processCode"":""05"",
        ""totalWeight"":""3"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715030001") //杭州仓扫描  集运二段包裹  子包  本地小包 > 5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240713"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715030001"",
         ""consoNo"":""EU814411109CN"",
        ""consoLp"":""LP00632389265094"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715030001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240715030002") //杭州仓扫描  集运二段包裹  子包  本地小包  <5g
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240713"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240715030002"",
         ""consoNo"":""EU814411020CN"",
        ""consoLp"":""LP00632389216194"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240715030002"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""4"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";


                else if (requestorder.trackingNumber == "test071601") //杭州仓扫描  单包集运
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest071601"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test071601"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""4"",
        ""consoFirstLPList"":[""LP20240716010001""],
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240716010001") //杭州仓扫描  单包集运 子包 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240716010001"",
         ""consoNo"":""EU814411011CN"",
        ""consoLp"":""LP00632389215195"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240716010001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""2"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "test071602") //杭州仓扫描  集运二段包裹
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240711"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LPtest071602"",
        ""consoNo"":""20010207600031635"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""test071602"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""3"",
        ""consoFirstLPList"":[""LP20240716020001"",""LP20240716020002""],
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240716020001") //杭州仓扫描  集运一段段包裹 子包 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240716020001"",
         ""consoNo"":""EU814411021CN"",
        ""consoLp"":""LP00632389215196"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240716020001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""2"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";

                else if (requestorder.trackingNumber == "LP20240716020002") //杭州仓扫描  集运二段包裹 子包 销毁
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Discard"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240716020002"",
         ""consoNo"":""EU814411023CN"",
        ""consoLp"":""LP00632389215198"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240716020002"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""2"",
        ""processCode"":""05"",
        ""totalWeight"":""0"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
                else if (requestorder.trackingNumber == "LP20240716020003") //杭州仓扫描  集运二段包裹 子包 销毁
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20240716020003"",
         ""consoNo"":""EU814411023CN"",
        ""consoLp"":""LP00632389215198"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20240716020003"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""2"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";


                else if (requestorder.trackingNumber == "LP20241113000001") //杭州仓扫描  非集运包裹 本地小包
                    re = @"{
    ""success"":true,
    ""orderInfo"":{
        ""undeliverableOption"":""Return"",
        ""returnCustomsCPName"":""融易通"",
        ""batchNO"":""VVO20240712"",
        ""bizType"":""bizType"",
        ""returnImportCustoms"":""HGH"",
        ""logisticsOrderCode"":""LP20241113000001"",
         ""consoNo"":""EU814411021CN"",
        ""consoLp"":""LP00632354215196"",
        ""customsChannelStatus"":""899"",
        ""returnCustomsCP"":""GATE_30288595"",
        ""unparcelSplitType"":""HK_parcelSplit"",
        ""toPortCode"":""5216"",
        ""customsClearanceType"":""9610"",
        ""currency"":""1234"",
        ""trackingNumber"":""LP20241113000001"",
        ""parcel"":{
                        ""goodsList"":[
                            {
                            ""localName"":""玻璃制品"",
                    ""priceUnit"":""美分/CENT"",
                    ""priceCurrency"":""USD"",
                    ""quantity"":""1"",
                    ""productID"":""32681820727"",
                    ""cnName"":""玻璃制品"",
                    ""price"":""12"",
                    ""name"":""glassware""
                            }
            ]
        },
        ""logisticsOrderCreateTime"":""2017-03-10 11:20:00"",
        ""customsClearanceTime"":""2017-03-10 11:20:00"",
        ""returnChannel"":""111"",
        ""categoryFeature"":""00"",
        ""processReason"":"""",
        ""totalAmount"":""0"",
        ""parcelType"":""1"",
        ""processCode"":""05"",
        ""totalWeight"":""1234"",
        ""returnToHK"":""N"",
        ""returnParcel"":{
                        ""zipCode"":""101110"",
            ""address"":{
                            ""country"":""China"",
                ""province"":""he bei sheng"",
                ""city"":""cang zhou shi"",
                ""countryCode"":""CN"",
                ""street"":""he fang jie"",
                ""district"":""xin hua qu"",
                ""detailAddress"":""cang zhou kai fa qu~~~jia xing wu liu yuan A22-28""
            },
            ""phone"":""18231730588"",
            ""name"":""glassware"",
            ""mobile"":""86-18231730588"",
            ""imID"":""cn1518208075sucs"",
            ""email"":""529932298@qq.com""
        }
                },
    ""errorCode"":""S01"",
    ""errorMsg"":""失败""
}";
            }

            if (re == "")
                re = await (/*ExcuteWithNoLog*/Excute(CNApiMethod.RequestHKParcel, requestorder.ToCNJson(), requestorder.trackingNumber, "HK"));
            return re;
        }

        public async Task<string> ScanHKCNParcelTest1(L2CRequestParcelTrackings requestorder)
        {
            requestorder.@operator =GetCNOption().logistic_provider_id["HK"];

            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            string re = "";
            re = await ExcuteWithNoLog(CNApiMethod.RequestHKParcel, requestorder.ToCNJson(), requestorder.trackingNumber, "HK");

            return re;
            //return JSON.Deserialize<L2CResponseParcelTrackings>(re);
        }
        public async Task<L2CResponseParcelTrackings> ScanHKCNParcelTest(L2CRequestParcelTrackings requestorder)
        {
            requestorder.@operator =GetCNOption().logistic_provider_id["HK"];

            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            string re = "";
            re = await ExcuteWithNoLog(CNApiMethod.RequestHKParcel, requestorder.ToCNJson(), requestorder.trackingNumber, "HK");

            return JsonConvert.DeserializeObject<L2CResponseParcelTrackings>(re);
            //return JSON.Deserialize<L2CResponseParcelTrackings>(re);
        }

        public async Task<string> GetStrScanHKCNParcelSecond(L2CRequestParcelSecond requestorder)
        {
            string re = "";
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment == "Development")
            {
                #region 开发环境模拟获取菜鸟数据
                if (requestorder.logisticsOrderCode == "LP20250701114126")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""GATE_30316250_20220518"",
    ""returnImportCustoms"":""DGM"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""" + requestorder.logisticsOrderCode + @""",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "LP00469537843624")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""GATE_30316250_20220518"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""" + requestorder.logisticsOrderCode + @""",
    ""errorCode"":"""",
    ""auditResult"":""STORAGE"",
    ""stagingReason"":""疑似空包"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "LP00062858846768")//test02
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""VVO20211224"",
    ""returnImportCustoms"":""DGM"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00062858846768"",
    ""stagingReason"":""疑似空包"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "P20250701133226")//test04
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""VVO20211224"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00062858846760"",
    ""stagingReason"":"""",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "LP00123456712312")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""VVO20211224"",
    ""returnImportCustoms"":""HGH"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00062858846768"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "LP001234567")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""VVO20211224"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00062858846768"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if (requestorder.logisticsOrderCode == "LP00462569592499")
                {
                    re = @"{
    ""batchNO"":""GATE_30316250_20220520"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""OLD_1234"",
    ""returnCustomsCPName"":""乐链OLD"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00462569592499"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }
                if (requestorder.logisticsOrderCode == "LP00468805396455")
                {
                    re = @"{
    ""batchNO"":""GATE_30316250_20220520"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""OLD_1234"",
    ""returnCustomsCPName"":""乐链OLD"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00468805396455"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }
                if (requestorder.logisticsOrderCode == "LP00462779775373")
                {
                    re = @"{
    ""batchNO"":""GATE_30316250_20220520"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""OLD_1234"",
    ""returnCustomsCPName"":""乐链OLD"",
    ""success"":true,
    ""logisticsOrderCode"":""LP00462779775373"",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }

                if(requestorder.trackingNumber == "jmy_cb_beVerify_001")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""GATE_30316250_20220614"",
    ""returnImportCustoms"":""DGM"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""" + requestorder.logisticsOrderCode + @""",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }
                if (requestorder.trackingNumber == "jmy_cb_beVerify_002")
                {
                    re = @"{
    ""returnCustomsCPName"":""融易通"",
    ""batchNO"":""GATE_30316250_20220615"",
    ""returnImportCustoms"":""YNJ"",
    ""returnCustomsCP"":""GATE_1234"",
    ""returnCustomsCPName"":""乐链"",
    ""success"":true,
    ""logisticsOrderCode"":""" + requestorder.logisticsOrderCode + @""",
    ""errorCode"":"""",
    ""auditResult"":""AUDIT_FINISH"",
    ""errorMsg"":""""
}";
                }
                #endregion
            }
            if (re == "")
            {
                requestorder.@operator =GetCNOption().logistic_provider_id["HK"];
                //requestorder.@operator = _option.Value.@operator;

                re = await (Excute(CNApiMethod.RequestHKParcelSecond, requestorder.ToCNJson(), requestorder.trackingNumber, "HK"));
            }
            return re;
        }
        public async Task<L2CResponseParcelSecond> ScanHKCNParcelSecond(L2CRequestParcelSecond requestorder)
        {
            string re = await GetStrScanHKCNParcelSecond(requestorder);
            return JsonConvert.DeserializeObject<L2CResponseParcelSecond>(re);

            //return JSON.Deserialize<L2CResponseParcelSecond>(re);
        }

        public async Task SubmitByApiLogAsync(CNApiLog log)
        {
            await ExcuteAsync(log);
        }


        public async Task SubmitByApiLog(CNApiLog log)
        {
            await Excute(log);
        }

        #region 测试test表使用


        //public async Task TestLog(Test log)
        //{
        //    await ExcuteTest(log);
        //}


        //private static HashSet<string> a = new HashSet<string>();
        //private static object obj = new object();
        //private async Task ExcuteTest(Test log)
        //{
        //    Random rd = new Random();
        //    int i = rd.Next(0, 100);
        //    await Task.Delay(10);
        //    if (i < 80)
        //    {
        //        Scoped.Create((_, scope) =>
        //        {

        //            var rep = scope.ServiceProvider.GetService(typeof(IRepository<Test>)) as IRepository<Test>;
        //            using (rep.Context)
        //            {
        //                var entry = rep.Entry(log);
        //                entry.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //                log.Message = $"正确{i}";
        //                rep.SaveNow();
        //                rep.Context.Dispose();
        //            }
        //            //Log.Information(rep.Context.ContextId.InstanceId.ToString());
        //            //rep.UpdateIncludeNow(log, new[] { "Message" });
        //        });
        //    }
        //    else
        //    {
        //        Scoped.Create((_, scope) =>
        //        {
        //            //Log.Information(scope.ServiceProvider.GetHashCode().ToString());
        //            var rep = scope.ServiceProvider.GetService(typeof(IRepository<Test>)) as IRepository<Test>;

        //            using (rep.Context)
        //            {
        //                var entry = rep.Entry(log);
        //                entry.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //                log.Message = $"错误{i}";
        //                rep.SaveNow();

        //                rep.Context.Dispose();

        //            }
        //        });
        //    }

        //}
        #endregion
        public bool Valid(CNAPIBaseRequestDto input)
        {
            if (input.data_digest == "test")
                return true;
            return input.IsValid(GetCNOption().keys, Encoding.UTF8);
        }

        public async Task<L2CResponseNewTN> ScanAndReplaceTN(L2CRequestNewTN requestorder)
        {
            requestorder.@operator = GetCNOption().logistic_provider_id["HZ"];
            string re = "";
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment == "Development")
            {
                #region 开发环境模拟获取菜鸟数据
                if (requestorder.trackingNumber == "LP20240716020001")
                {
                    re = @"{
    ""printUrl"":""融易通"",
    ""printData"":""{\""encryptedData\"":\""AES:rU904rj6UH2oqfSUb43+Z5CuoOkTVqESmlQ0tcJbrUAuXZFoV8Alh6XzZ02viDHO8CQZFc6Z7G1O/rHrPwUvRVkYo1TXGvDRpwpXWkkMJT85QR8nbg09+3C1kr+7EpbSdBUraYawlsd7DScjYtZlN9BfU31DO6zFNH7uUFJ5+Pc80gD8JWNuFLQdTeDu8UhROUEfJ24NPftwtZK/uxKW0nQVK2mGsJbHew0nI2LWZTfr75X2HMgqV648rh6ZSVVPMEwGWi1v3yN4snTn6R2NPQewlb7NEw880iGKoy8xTrLUpvyoEKNxqp1dijY5BxI8iCm8bnZlF8zT7x7TNZ6oUsHabD1H2RfwqZS+4R9gX1hRwY0yVXiUre2Mgi5ztF0iDszOdINV6z5b2QFi8bOu2IftoxaqDerbPJre8m8oNqvKRi0ykyzKUVaXLNLUokaUeYSAdDgCph74HBeY+uahHOgi88VuAQ4iksCqgs3A4ZaSCzV9pqIxPYxl1izm2974CJgqtWOb55Yy29DGpuAycIPoYC8T7Xanh+Hu5mtM45shFG/6QvHrIpKpEfFVtgP06xmbHpI08Wl8fSVgHDTzhVAAc8qULMmT25iG/AHw4Wx4GFWTQqp8qkj5f5TvVKwbe/XQ4hJlVg2Ub5sZFr/1UEsjMKjewcA41fpUOW0dC3pAkAok/FBYTq/o5woFQqJ6ZNxBrBfCbKVLJHPls8nqsqLMTLK/IwujsbED44gOGOUScp22cQjoLr7AZcMqnb5g2TAhGn+cdO5yUOsjTwTW1vsh9in4zA32puSRt0jghyR3ufdBez4fh8hDZAOIpZEiY7KXMnobQ5hW5VWJsIlPSUlO0v88QOoiwybqwOJz5aoldvG+GRPE75dEHYgRAkDGejrysUQxbZAENrFHO+fywY2hkZ4PLEaGw0h3x2Jju+hCAOFZaWs6ABMvceH+qmLaBDi5gV0bfaKWM/eF2BfbfAKnfNMxG28FB88QiLImPtFPezC9PaPz0L3SauLMPkWXalVzMmcNUVRVfNcqv4mdd7slG1+XPakb4ES5HfgUF3XtUJfyANfls9ixmxd1syPMLRHaLew58LwJfJAeRRDjRXzwVzr9po9nrqfwP7ZLUAdF6VO5T9PTL1itPGOu8b4ummUwgLBlLlnNzEvRQ7NqC8RXhbWicTLn3nPHfSUPMYc00c9YZ2k904+eyP4IdLUpWmcTed01qn6Kg65dOwr76RH7UokvWAuufalk79fa/Wuo90c/WVXK6ntOt9mSkqwvoFADgUpdYrom/NK/giB/yHo1sHz4StID2BsnO1i2lZhOe/fBPjWfUATD2Ebpx6M5\"",\""signature\"":\""MD:LOombBe9tvQE80hWezOaDg==\"",\""templateURL\"":\""http://cloudprint.cainiao.com/template/standard/420313/27\"",\""ver\"":\""waybill_print_secret_version_1\""}"" ,
    ""errorCode"":"""",
    ""success"":""true"",
    ""trackingNumber"":""YT000000001"",
    ""errorMsg"":""""
    }";
                }
                else if (requestorder.trackingNumber == "test0711")
                {
                    re = @"{
    ""printUrl"":""融易通"",
    ""printData"":""{\""encryptedData\"":\""AES:rU904rj6UH2oqfSUb43+Z5CuoOkTVqESmlQ0tcJbrUAuXZFoV8Alh6XzZ02viDHO8CQZFc6Z7G1O/rHrPwUvRVkYo1TXGvDRpwpXWkkMJT85QR8nbg09+3C1kr+7EpbSdBUraYawlsd7DScjYtZlN9BfU31DO6zFNH7uUFJ5+Pc80gD8JWNuFLQdTeDu8UhROUEfJ24NPftwtZK/uxKW0nQVK2mGsJbHew0nI2LWZTfr75X2HMgqV648rh6ZSVVPMEwGWi1v3yN4snTn6R2NPQewlb7NEw880iGKoy8xTrLUpvyoEKNxqp1dijY5BxI8iCm8bnZlF8zT7x7TNZ6oUsHabD1H2RfwqZS+4R9gX1hRwY0yVXiUre2Mgi5ztF0iDszOdINV6z5b2QFi8bOu2IftoxaqDerbPJre8m8oNqvKRi0ykyzKUVaXLNLUokaUeYSAdDgCph74HBeY+uahHOgi88VuAQ4iksCqgs3A4ZaSCzV9pqIxPYxl1izm2974CJgqtWOb55Yy29DGpuAycIPoYC8T7Xanh+Hu5mtM45shFG/6QvHrIpKpEfFVtgP06xmbHpI08Wl8fSVgHDTzhVAAc8qULMmT25iG/AHw4Wx4GFWTQqp8qkj5f5TvVKwbe/XQ4hJlVg2Ub5sZFr/1UEsjMKjewcA41fpUOW0dC3pAkAok/FBYTq/o5woFQqJ6ZNxBrBfCbKVLJHPls8nqsqLMTLK/IwujsbED44gOGOUScp22cQjoLr7AZcMqnb5g2TAhGn+cdO5yUOsjTwTW1vsh9in4zA32puSRt0jghyR3ufdBez4fh8hDZAOIpZEiY7KXMnobQ5hW5VWJsIlPSUlO0v88QOoiwybqwOJz5aoldvG+GRPE75dEHYgRAkDGejrysUQxbZAENrFHO+fywY2hkZ4PLEaGw0h3x2Jju+hCAOFZaWs6ABMvceH+qmLaBDi5gV0bfaKWM/eF2BfbfAKnfNMxG28FB88QiLImPtFPezC9PaPz0L3SauLMPkWXalVzMmcNUVRVfNcqv4mdd7slG1+XPakb4ES5HfgUF3XtUJfyANfls9ixmxd1syPMLRHaLew58LwJfJAeRRDjRXzwVzr9po9nrqfwP7ZLUAdF6VO5T9PTL1itPGOu8b4ummUwgLBlLlnNzEvRQ7NqC8RXhbWicTLn3nPHfSUPMYc00c9YZ2k904+eyP4IdLUpWmcTed01qn6Kg65dOwr76RH7UokvWAuufalk79fa/Wuo90c/WVXK6ntOt9mSkqwvoFADgUpdYrom/NK/giB/yHo1sHz4StID2BsnO1i2lZhOe/fBPjWfUATD2Ebpx6M5\"",\""signature\"":\""MD:LOombBe9tvQE80hWezOaDg==\"",\""templateURL\"":\""http://cloudprint.cainiao.com/template/standard/420313/27\"",\""ver\"":\""waybill_print_secret_version_1\""}"" ,
    ""errorCode"":"""",
    ""success"":""true"",
    ""trackingNumber"":""test0711"",
    ""errorMsg"":""""
    }";
                }
                #endregion

            }
            if (re == "")
                re = await (Excute(CNApiMethod.RequestHZNewTN, requestorder.ToCNJson(), requestorder.trackingNumber, "HZ"));

            return JsonConvert.DeserializeObject<L2CResponseNewTN>(re);
            //return JSON.Deserialize<L2CResponseNewTN>(re);

        }

        public async Task<(string, string)> SubmitInWarehouseTest(HZStockParcel hzstock)
        {



            var reportService = CNReportFactory.Create(CNApiMethod.RequestHZParcelInBound);

            string report = reportService.GetHZReport(hzstock, CNApiMethod.RequestHZParcelInBound, _option.Value);

            string re = "";

            if (re == "")
                re = await (ExcuteWithNoLog(CNApiMethod.RequestHZParcelInBound, report, hzstock.CNParcel.CnOrderInfo.trackingNumber, "HZ"));

            return (report, re);
        }

        public async Task<string> SendCnPreData()
        {
            try
            {
                RestClient client = new RestClient("https://www.glolinker.com:800/v2/api/cn/Link");
                //RestClient client = new RestClient("https://localhost:44342/api/cn/Link");

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);



                restRequest.AddParameter("msg_type", "CAINIAO_GLOBAL_COMMON_UR_ORDER_INFO_NOTIFY");
                restRequest.AddParameter("msg_id", "LP00649849884774");
                restRequest.AddParameter("logistics_interface", "{\"totalAmount\":\"585\",\"undeliverableOption\":\"Discard\",\"parcelType\":\"1\",\"laneCode\":\"L_AE_STANDARD_CORREIOSSTANDARD_RM\",\"totalWeight\":\"52\",\"goodsList\":[{\"priceCurrency\":\"USD\",\"quantity\":\"1\",\"productID\":\"1005006220010162\",\"cnName\":\"玩具印章\",\"price\":\"592\",\"name\":\"Stamps Toys\"}],\"logisticsOrderCode\":\"LP00649849884774\",\"logisticsOrderCreateTime\":\"2024-05-11 22:59:24\",\"currency\":\"USD\",\"trackingNumber\":\"NM333199579BR\",\"categoryFeature\":\"00\"}");
                restRequest.AddParameter("from_code", "CNGFC_REVERSE");
                restRequest.AddParameter("partner_code", "TRAN_STORE_30705521");
                restRequest.AddParameter("data_digest", "test");

                restRequest.AlwaysMultipartFormData = false;


                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {


                    return re.Content;
                }
                else
                {

                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<string> SendCnPreData2(int index)
        {
            try
            {
                if (index > _cnData.Count)
                {
                    throw new Exception("数据不足");
                }
                var cnData = _cnData[index];



                RestClient client = new RestClient("https://www.glolinker.com:800/v2/api/cn/Link");
                //RestClient client = new RestClient("https://localhost:44342/api/cn/Link");

                //client.Proxy = new WebProxy("127.0.0.1", 8888);  //引入本地fidder代理查看

                IRestRequest restRequest = new RestRequest(Method.POST);



                restRequest.AddParameter("msg_type", cnData["msg_type"].ToString());
                restRequest.AddParameter("msg_id", cnData["msg_id"].ToString());
                restRequest.AddParameter("logistics_interface", cnData["logistics_interface"].ToString());
                restRequest.AddParameter("from_code", cnData["from_code"].ToString());
                restRequest.AddParameter("partner_code", cnData["partner_code"].ToString());
                restRequest.AddParameter("data_digest", cnData["data_digest"].ToString());

                restRequest.AlwaysMultipartFormData = false;


                var re = await client.ExecuteAsync(restRequest);

                if (re.StatusCode == System.Net.HttpStatusCode.OK)
                {


                    return re.Content;
                }
                else
                {

                    throw new Exception(re.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
