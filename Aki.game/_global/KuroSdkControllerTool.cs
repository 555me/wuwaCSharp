using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;

public class KuroSdkControllerTool
{
	public static string GetCreateRoleInfo()
	{
		RoleInfoSdk createRoleInfoData = GetCreateRoleInfoData();
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(createRoleInfoData, options);
	}

	public static RoleInfoSdk GetCreateRoleInfoData()
	{
		LoginModel instance = LoginModel.Instance;
		return new RoleInfoSdk
		{
			RoleId = GetRoleId(),
			RoleName = (instance.GetPlayerName() ?? ""),
			ServerId = (instance.GetServerId() ?? ""),
			ServerName = (instance.GetServerName() ?? ""),
			RoleLevel = "1",
			VipLevel = "0",
			PartyName = " ",
			RoleCreateTime = ((instance.GetCreatePlayerTime() != 0.0) ? ((object)instance.GetCreatePlayerTime()) : ""),
			BalanceLevelOne = "0",
			BalanceLevelTwo = "0",
			SumPay = "0",
			gameName = "AKI",
			gameVersion = "0.0.0",
			RoleAvatar = "",
			ChannelUserId = ((instance.GetSdkLoginConfig()?.Uid != null) ? instance.GetSdkLoginConfig().Uid.ToString() : "0"),
			GameUserId = ((instance.GetSdkLoginConfig()?.UserName != null) ? instance.GetSdkLoginConfig().UserName.ToString() : "0")
		};
	}

	private static string GetRoleId()
	{
		if (PlayerInfoModel.Instance.GetId().HasValue && PlayerInfoModel.Instance.GetId() != 0)
		{
			return PlayerInfoModel.Instance.GetId().ToString();
		}
		LoginModel.Instance.GetCreatePlayerId();
		return LoginModel.Instance.GetCreatePlayerId().ToString();
	}

	public static RoleInfoSdk GetRoleInfoData()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		RoleInfoSdk roleInfoSdk = new RoleInfoSdk
		{
			RoleId = GetRoleId(),
			RoleName = (instance.GetPlayerName() ?? ""),
			ServerId = (instance2.GetServerId() ?? ""),
			ServerName = (instance2.GetServerName() ?? "")
		};
		int? playerLevel = instance.GetPlayerLevel();
		roleInfoSdk.RoleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		roleInfoSdk.VipLevel = "0";
		roleInfoSdk.PartyName = " ";
		roleInfoSdk.RoleCreateTime = "";
		roleInfoSdk.BalanceLevelOne = instance.GetPlayerCashCoin();
		roleInfoSdk.BalanceLevelTwo = "0";
		roleInfoSdk.SumPay = "0";
		roleInfoSdk.gameName = "AKI";
		roleInfoSdk.gameVersion = "0.0.0";
		roleInfoSdk.RoleAvatar = "";
		roleInfoSdk.ChannelUserId = ((instance2.GetSdkLoginConfig()?.Uid != null) ? instance2.GetSdkLoginConfig().Uid.ToString() : "0");
		roleInfoSdk.GameUserId = ((instance2.GetSdkLoginConfig()?.UserName != null) ? instance2.GetSdkLoginConfig().UserName.ToString() : "0");
		return roleInfoSdk;
	}

	public static string GetRoleInfo()
	{
		RoleInfoSdk roleInfoData = GetRoleInfoData();
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(roleInfoData, options);
	}

	public static string GetPaymentInfo(ISDKPayment payment, ISDKPayRole roleInfo)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 4 || (int)Info.Instance.PlatformType == 1 || CloudGameManager.Instance.IsCloudGame)
		{
			PayInfoMacIos payInfoMacIos = new PayInfoMacIos();
			payInfoMacIos.RoleId = roleInfo.roleId.ToString();
			payInfoMacIos.RoleName = roleInfo.roleName.ToString();
			payInfoMacIos.ServerId = roleInfo.serverId.ToString();
			payInfoMacIos.ServerName = roleInfo.serverName.ToString();
			payInfoMacIos.CpOrder = payment.cpOrderId.ToString();
			payInfoMacIos.CallbackUrl = payment.callbackUrl.ToString();
			payInfoMacIos.GamePropID = payment.product_id.ToString();
			payInfoMacIos.GoodsName = payment.goodsName.ToString();
			payInfoMacIos.GoodsDesc = payment.goodsDesc.ToString();
			payInfoMacIos.Price = payment.price.ToString();
			payInfoMacIos.GoodsCurrency = "";
			if (CloudGameManager.Instance.IsCloudGame)
			{
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					IncludeFields = true,
					Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
				};
				return JsonSerializer.Serialize(payInfoMacIos, options) ?? "";
			}
			return JsonSerializer.Serialize(payInfoMacIos, KuroSdkJsonOptions.Unescaped) ?? "";
		}
		string text = JsonSerializer.Serialize(new SdkPayObject
		{
			RoleInfo = roleInfo,
			OrderInfo = payment
		}, KuroSdkJsonOptions.Unescaped);
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "SdkJson", new ReadOnlySpan<(string, object)>(("sdkJson", (object)text)));
		return text ?? "";
	}

	public static ISDKPayment GetSdkPayProduct(int payId, string orderId, string name, string desc, string callBackUrl)
	{
		string extraParams = PlayerInfoModel.Instance.GetId()?.ToString();
		string payIdAmount = RechargeModel.Instance.GetPayIdAmount(payId);
		string payIdProductId = RechargeModel.Instance.GetPayIdProductId(payId);
		return new SDKPayment
		{
			product_id = payIdProductId,
			cpOrderId = orderId,
			price = payIdAmount,
			goodsName = name,
			goodsDesc = desc,
			extraParams = extraParams,
			callbackUrl = callBackUrl,
			currency = ""
		};
	}

	public static ISDKPayRole GetSdkPayRoleInfo()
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

	public static string? GetSdkOpenUrlWndInfo(string title, string url)
	{
		OpenSdkUrlWndParam value = new OpenSdkUrlWndParam
		{
			title = title,
			wndUrl = url
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		Log instance = Log.Instance;
		(string, object) reference = ("sdkJson", text ?? "");
		instance.Info((ELogModule)113, (ELogAuthor)28, "SdkJson", new ReadOnlySpan<(string, object)>(in reference));
		return text;
	}
}
