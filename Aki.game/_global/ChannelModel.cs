using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

[Model(0)]
public class ChannelModel : ModelBase
{
	private List<EChannelShare>? OpenShareChannel;

	private List<EChannelKuroStreet>? OpenKuroStreetId;

	private List<EChannelAccountSetting>? OpenAccountSetting;

	private List<int>? SharedActionTypeMap;

	private bool IsCustomerServiceOpen;

	public EShareActionId SharingActionId = EShareActionId.Photo;

	public int SharingConfigId;

	public EShareReportExtraType ShareReportExtraType;

	public string GameIntroductionUrl = "";

	private static ChannelModel? _Instance;

	public static ChannelModel Instance => _Instance;

	protected override bool OnInit()
	{
		OpenShareChannel = new List<EChannelShare>();
		OpenKuroStreetId = new List<EChannelKuroStreet>();
		OpenAccountSetting = new List<EChannelAccountSetting>();
		SharedActionTypeMap = new List<int>();
		EventSystem.Instance.Add(EEventName.SdkInitDone, (Action)ResetOpenFunc);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.SdkInitDone, (Action)ResetOpenFunc);
		return true;
	}

	private void ResetOpenFunc()
	{
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		OpenShareChannel = new List<EChannelShare>();
		OpenKuroStreetId = new List<EChannelKuroStreet>();
		OpenAccountSetting = new List<EChannelAccountSetting>();
		IsCustomerServiceOpen = false;
		if (!LoginController.Instance.IsSdkLoginMode())
		{
			Log.Instance.Info((ELogModule)113, (ELogAuthor)54, "不可使用SDK", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool ifGlobalSdk = KuroSdkController.Instance.GetIfGlobalSdk();
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		int num = int.Parse(KuroSdkController.Instance.GetChannelId());
		string sdkPackageId = KuroSdkModel.Instance.GetSdkPackageId();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("是否海外", ifGlobalSdk);
		buffer[1] = ("当前语言码", packageLanguage);
		buffer[2] = ("当前渠道", num);
		instance.Info((ELogModule)113, (ELogAuthor)54, "当前包体信息", (ReadOnlySpan<(string, object)>)buffer);
		FeatureRestrictionTemplate templateForPioneerClient = FeatureRestrictionTemplate.TemplateForPioneerClient;
		if (Info.Instance.IsMobilePlatform())
		{
			IReadOnlyList<SharePlatform> configList = ConfigSharePlatformAll.GetConfigList((!ifGlobalSdk) ? 1 : 0, true);
			if (configList != null)
			{
				foreach (SharePlatform item in configList)
				{
					SharePlatform current = item;
					if (CheckLanguage(packageLanguage, current.ToLanguageEnumerable()) && CheckChannel(num, current.ToChannelEnumerable()) && CheckPackageId(sdkPackageId, current.ToPackageIdEnumerable()) && !templateForPioneerClient.Check())
					{
						OpenShareChannel.Add((EChannelShare)current.Id);
					}
				}
			}
		}
		OpenShareChannel.Sort((EChannelShare a, EChannelShare b) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigSharePlatformById.GetConfig((int)a, true);
			Nullable config2 = ConfigSharePlatformById.GetConfig((int)b, true);
			if (config.HasValue && config2.HasValue)
			{
				SharePlatform value = config.Value;
				int sort = value.Sort;
				value = config2.Value;
				if (sort != value.Sort)
				{
					value = config.Value;
					int sort2 = value.Sort;
					value = config2.Value;
					return sort2 - value.Sort;
				}
			}
			return a - b;
		});
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "开启分享渠道id ", new ReadOnlySpan<(string, object)>(("OpenShareChannel", (object)OpenShareChannel)));
		foreach (Community config3 in ConfigCommunityAll.GetConfigList((!ifGlobalSdk) ? 1 : 0, true))
		{
			Community current2 = config3;
			if (CheckLanguage(packageLanguage, current2.ToLanguageEnumerable()) && CheckChannel(num, current2.ToChannelEnumerable()) && CheckPackageId(sdkPackageId, current2.ToPackageIdEnumerable()) && !templateForPioneerClient.Check())
			{
				OpenKuroStreetId.Add((EChannelKuroStreet)current2.Id);
			}
		}
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "开启库街区id ", new ReadOnlySpan<(string, object)>(("OpenKuroStreetId", (object)OpenKuroStreetId)));
		foreach (SetAccount config4 in ConfigSetAccountAll.GetConfigList((!ifGlobalSdk) ? 1 : 0, true))
		{
			SetAccount current3 = config4;
			if (CheckLanguage(packageLanguage, current3.ToLanguageEnumerable()) && CheckChannel(num, current3.ToChannelEnumerable()) && CheckPackageId(sdkPackageId, current3.ToPackageIdEnumerable()) && (!templateForPioneerClient.Check() || (current3.Id != 1 && current3.Id != 9)))
			{
				OpenAccountSetting.Add((EChannelAccountSetting)current3.Id);
			}
		}
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "开启账号中心id ", new ReadOnlySpan<(string, object)>(("OpenAccountSetting", (object)OpenAccountSetting)));
		foreach (CustomerService config5 in ConfigCustomerServiceAll.GetConfigList((!ifGlobalSdk) ? 1 : 0, true))
		{
			if (CheckLanguage(packageLanguage, config5.ToLanguageEnumerable()) && CheckChannel(num, config5.ToChannelEnumerable()) && CheckPackageId(sdkPackageId, config5.ToPackageIdEnumerable()))
			{
				IsCustomerServiceOpen = true;
			}
		}
		Log.Instance.Info((ELogModule)113, (ELogAuthor)10, "客服开启", new ReadOnlySpan<(string, object)>(("state", (object)IsCustomerServiceOpen)));
		EventSystem.Instance.Emit(EEventName.ChannelReset);
	}

	private bool CheckLanguage(string checkLanguage, IEnumerable<string> checkIter)
	{
		foreach (string item in checkIter)
		{
			if (item == "all")
			{
				return true;
			}
			if (item == checkLanguage)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckChannel(int checkChannel, IEnumerable<int> checkIter)
	{
		foreach (int item in checkIter)
		{
			if (item == 0)
			{
				return true;
			}
			if (item == checkChannel)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckPackageId(string? checkPackageId, IEnumerable<string> packageIdIter)
	{
		if (checkPackageId == null)
		{
			return false;
		}
		foreach (string item in packageIdIter)
		{
			if (item == "all")
			{
				return true;
			}
			if (item == checkPackageId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckShareChannelOpen(EChannelShare type)
	{
		TryResetOpenMap();
		return OpenShareChannel.Contains(type);
	}

	public bool CheckKuroStreetOpen()
	{
		TryResetOpenMap();
		return OpenKuroStreetId.Count > 0;
	}

	public bool CheckAccountSettingOpen(EChannelAccountSetting type)
	{
		TryResetOpenMap();
		return OpenAccountSetting.Contains(type);
	}

	public bool CheckCustomerServiceOpen()
	{
		TryResetOpenMap();
		Log.Instance.Info((ELogModule)113, (ELogAuthor)10, "客服是否开启", new ReadOnlySpan<(string, object)>(("IsCustomerServiceOpen", (object)IsCustomerServiceOpen)));
		return IsCustomerServiceOpen;
	}

	public void OpenKuroStreet()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Info.Instance.PlatformType == 2)
		{
			UKuroStaticAndroidLibrary.OpenAppWithUrl("kjq://kuro/home?gameId=3", "https://www.kurobbs.com/download.html");
		}
		else if ((int)Info.Instance.PlatformType == 1)
		{
			UKuroStaticiOSLibrary.OpenAppWithUrl("kjq://kuro/home?gameId=3", "itms-apps://itunes.apple.com/app/id/1659339393");
		}
		else if (OpenKuroStreetId.Count > 0)
		{
			Nullable config = ConfigCommunityById.GetConfig((int)OpenKuroStreetId[0], true);
			object url;
			if (!config.HasValue)
			{
				url = null;
			}
			else
			{
				Community valueOrDefault = config.GetValueOrDefault();
				url = valueOrDefault.Adress;
			}
			OpenAddress((string?)url);
		}
	}

	private void TryResetOpenMap()
	{
		if (OpenAccountSetting.Count == 0)
		{
			ResetOpenFunc();
		}
	}

	public void ProcessAccountSetting(EChannelAccountSetting type)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		switch (type)
		{
		case EChannelAccountSetting.UserCenter:
		case EChannelAccountSetting.UserCenterGlobal:
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroOpenUserCenter);
			return;
		case EChannelAccountSetting.SDKPrivacy:
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroShowAgreement);
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroOpenPrivacyClauseWnd);
			return;
		}
		Nullable config = ConfigSetAccountById.GetConfig((int)type, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			SetAccount valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Adress;
		}
		string url = (string)obj;
		bool num = (int)Info.Instance.PlatformType == 7 || (int)Info.Instance.PlatformType == 8;
		if (type == EChannelAccountSetting.UserAgreement || type == EChannelAccountSetting.Privacy || type == EChannelAccountSetting.ChildPrivacy || type == EChannelAccountSetting.UserAgreementGlobal || type == EChannelAccountSetting.PrivacyGlobal)
		{
			KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportOpenPrivacy(null));
		}
		if (num)
		{
			switch (type)
			{
			case EChannelAccountSetting.Privacy:
			case EChannelAccountSetting.PrivacyGlobal:
				url = PlatformSdkConfig.Instance.GetPrivacyPolicy();
				break;
			case EChannelAccountSetting.UserAgreement:
			case EChannelAccountSetting.UserAgreementGlobal:
				url = PlatformSdkConfig.Instance.GetTermsOfService();
				break;
			case EChannelAccountSetting.ChildPrivacy:
				url = PlatformSdkConfig.Instance.GetChildPolicy();
				break;
			}
		}
		OpenAddress(url);
	}

	public List<EChannelShare> GetOpenedShareIds()
	{
		TryResetOpenMap();
		return OpenShareChannel;
	}

	public bool CouldGetShareReward(EShareActionId id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigShareRewardById.GetConfig((int)id, true);
		if (config.HasValue)
		{
			ShareReward val = config.Value;
			if (val.RewardLength != 0)
			{
				int? num;
				if (!config.HasValue)
				{
					num = null;
				}
				else
				{
					val = config.GetValueOrDefault();
					num = val.ShareType;
				}
				int? num2 = num;
				if (OpenShareChannel.Count > 0 && num2.HasValue)
				{
					return !SharedActionTypeMap.Contains(num2.Value);
				}
				return false;
			}
		}
		return false;
	}

	public void MarkActionShared(EShareActionId id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigShareRewardById.GetConfig((int)id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			ShareReward valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ShareType;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			SharedActionTypeMap.Add(num2.Value);
		}
	}

	private void OpenAddress(string? url)
	{
		if (url != null)
		{
			string url2 = url.Replace("{0}", LanguageSystem.Instance.PackageLanguage);
			KuroSdkController.Instance.OpenExternalUrl(url2);
		}
	}

	public void GmOpenShareId(EChannelShare id)
	{
		if (OpenAccountSetting.Count == 0)
		{
			OpenAccountSetting.Add(EChannelAccountSetting.ThirdParty);
		}
		OpenShareChannel?.Add(id);
	}

	public static ChannelModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ChannelModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChannelModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
