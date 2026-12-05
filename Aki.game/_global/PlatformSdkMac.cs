using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkMac : PlatformSdkBase
{
	private class ISdkCustomerService
	{
		public string cuid = "";

		public int isredot;
	}

	private readonly Dictionary<string, string> SdkParamCacheMap;

	public PlatformSdkMac()
	{
		SdkParamCacheMap = new Dictionary<string, string>();
	}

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
		return GetSdkParamData("channelId");
	}

	public override void SetFont()
	{
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "Mac SetFont", new ReadOnlySpan<(string, object)>(("fontPath", (object)deviceFontAsset)));
		UKuroSDKManager.SetFont(deviceFontAsset);
	}

	private string GetSdkParamData(string needParam)
	{
		if (SdkParamCacheMap.Count == 0)
		{
			string[] array = UKuroSDKManager.GetSdkParams("").Split(',');
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length == 2)
				{
					SdkParamCacheMap[array2[0]] = array2[1];
				}
			}
		}
		if (SdkParamCacheMap.TryGetValue(needParam, out string value) && value != null && !StringUtils.IsEmpty(value))
		{
			return value;
		}
		return "";
	}

	public override void SdkExit()
	{
		UKuroSDKManager.ShowExitGameDialog();
	}
}
