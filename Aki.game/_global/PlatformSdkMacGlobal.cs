using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkMacGlobal : PlatformSdkBase
{
	private interface IUserInfo
	{
		string token { get; set; }

		string userId { get; set; }

		string userName { get; set; }

		string extendParams { get; set; }

		string channelId { get; set; }
	}

	private class UserInfo : IUserInfo
	{
		public string token { get; set; } = "";

		public string userId { get; set; } = "";

		public string userName { get; set; } = "";

		public string extendParams { get; set; } = "";

		public string channelId { get; set; } = "";
	}

	private class IQueryProduct
	{
		public QueryProductContent[]? products;

		public int code;

		public string msg = "";
	}

	private interface IQueryProductContent
	{
		string goodsId { get; set; }

		string name { get; set; }

		string desc { get; set; }

		string currency { get; set; }

		float price { get; set; }
	}

	private class QueryProductContent : IQueryProductContent
	{
		public string goodsId { get; set; } = "";

		public string name { get; set; } = "";

		public string desc { get; set; } = "";

		public string currency { get; set; } = "";

		public float price { get; set; }
	}

	private class ISdkCustomerService
	{
		public string cuid = "";

		public int isredot;
	}

	private const int WEBVIEWCD = 5000;

	private IUserInfo? CacheUserInfo;

	protected override void OnInit()
	{
		CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
		if (KuroSdkController.Instance.CanUseSdk() && UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			UKuroSDKManager.PostSplashScreenEndSuccess();
		}
		FCrashSightProxy.SetCustomData("SdkDeviceId", CurrentDid);
		FCrashSightProxy.SetCustomData("SdkChannelId", GetChannelId());
	}

	protected override void BindSpecialEvent()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().CustomerServiceResultDelegate).Clear();
		UKuroSDKManager.Get().CustomerServiceResultDelegate.Add((Action<string>)CustomerServiceResultCallBack);
	}

	public void CustomerServiceResultCallBack(string result)
	{
		ISdkCustomerService sdkCustomerService = Json.Parse<ISdkCustomerService>(result, (JsonSerializerOptions)null);
		if (sdkCustomerService != null)
		{
			CurrentCustomerShowState = sdkCustomerService.isredot > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		OpenCustomerServiceParamMac openCustomerServiceParamMac = new OpenCustomerServiceParamMac
		{
			islogin = (instance.IsSdkLoggedIn() ? 1 : 0),
			from = fromType,
			RoleId = GetCustomServerRoleId(),
			RoleName = instance2.GetAccountName(),
			ServerId = (instance.GetServerId() ?? ""),
			ServerName = (instance.GetServerName() ?? "")
		};
		int? playerLevel = instance2.GetPlayerLevel();
		openCustomerServiceParamMac.RoleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "");
		openCustomerServiceParamMac.ExtendsInfo = GetCustomServerExtendsInfo();
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(openCustomerServiceParamMac, KuroSdkJsonOptions.Unescaped));
	}

	public override string GetChannelId()
	{
		IUserInfo cacheUserInfo = GetCacheUserInfo();
		if (cacheUserInfo != null && cacheUserInfo.channelId != null)
		{
			return cacheUserInfo.channelId;
		}
		return "";
	}

	private IUserInfo GetCacheUserInfo()
	{
		if (CacheUserInfo == null)
		{
			string sdkParams = UKuroSDKManager.GetSdkParams("");
			CacheUserInfo = Json.Parse<UserInfo>(sdkParams, (JsonSerializerOptions)null);
		}
		return CacheUserInfo;
	}

	public override void SetFont()
	{
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("fontPath", (object)deviceFontAsset)));
		UKuroSDKManager.SetFont(deviceFontAsset);
	}

	public override void QueryProduct(string[] productList, string channelId)
	{
		string text = "";
		int num = productList.Length;
		for (int i = 0; i < num; i++)
		{
			text += productList[i];
			if (i != num - 1)
			{
				text += ",";
			}
		}
		UKuroSDKManager.QueryProductInfo(text);
	}

	protected override QueryProductSt[]? OnQueryProduct(string str)
	{
		string[] array = str.Split('|');
		List<QueryProductSt> list = new List<QueryProductSt>();
		if (array != null && array.Length != 0)
		{
			IQueryProduct queryProduct = Json.Parse<IQueryProduct>(array[1], (JsonSerializerOptions)null);
			if (queryProduct?.products != null)
			{
				QueryProductContent[] products = queryProduct.products;
				foreach (QueryProductContent queryProductContent in products)
				{
					QueryProductSt queryProductSt = new QueryProductSt();
					queryProductSt.Currency = queryProductContent.currency;
					queryProductSt.GoodId = queryProductContent.goodsId;
					queryProductSt.Name = queryProductContent.name;
					queryProductSt.Desc = queryProductContent.desc;
					queryProductSt.Price = queryProductContent.price;
					list.Add(queryProductSt);
				}
			}
		}
		return list.ToArray();
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ISDKPayRole sdkPayRoleInfo = GetSdkPayRoleInfo();
		string paymentInfo2 = GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
		UKuroSDKEventType val = (UKuroSDKEventType)8;
		UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
	}

	private ISDKPayRole GetSdkPayRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		int? playerLevel = instance.GetPlayerLevel();
		return new SDKPayRole
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1"),
			serverId = (instance2.GetServerId() ?? ""),
			serverName = (instance2.GetServerName() ?? ""),
			vipLevel = "0",
			partyName = " ",
			setBalanceLevelOne = 0,
			setBalanceLevelTwo = 0
		};
	}

	private string GetPaymentInfo(ISDKPayment payment, ISDKPayRole roleInfo)
	{
		return JsonSerializer.Serialize(new PayInfoMacIosGlobal
		{
			RoleId = roleInfo.roleId.ToString(),
			RoleName = roleInfo.roleName.ToString(),
			ServerId = roleInfo.serverId.ToString(),
			ServerName = roleInfo.serverName.ToString(),
			CpOrder = payment.cpOrderId.ToString(),
			CallbackUrl = payment.callbackUrl.ToString(),
			GamePropID = payment.product_id.ToString(),
			GoodsName = payment.goodsName.ToString(),
			GoodsDesc = payment.goodsDesc.ToString(),
			Price = payment.price.ToString(),
			GoodsCurrency = "USD",
			ExtraParams = roleInfo.roleId.ToString()
		}, KuroSdkJsonOptions.Unescaped) ?? "";
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
			{
				GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
				return;
			}
			LastOpenTime = Time.Instance.Now;
			OpenWebView(title, url, isLandscape, transparent, webAccelerated, string.Empty);
		}
	}

	public override void SdkExit()
	{
		UKuroSDKManager.ShowExitGameDialog();
	}
}
