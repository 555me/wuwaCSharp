using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Parkour;
using CSharpScript.Core.Common;
using CSharpScript.Game.Define;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

public class PublicUtil : Singleton
{
	public enum EExternalUrlReason
	{
		Mail,
		InviteNewbie,
		GameIntroduction,
		CommonH5,
		MailH5
	}

	private bool? IsUseTemp;

	private bool? IsAutoStartDebugServer;

	private int? EditorDebugPort;

	private int? GameDebugport;

	private readonly MultiTextCsvModule MultiTextCsvModule = new MultiTextCsvModule();

	private const string PACKAGENAME = "com.kurogame.aki.internal";

	private const string LOGIN_NOTICE = "LoginNotice.json";

	private const string SCROLLTEXT_NOTICE = "ScrollTextNotice.json";

	private bool IsSilentLogin;

	public string OverridePackageId;

	public const bool UseDbConfig = true;

	private static PublicUtil? _instance;

	public static PublicUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PublicUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public string GetConfigPath(string file)
	{
		return UKismetSystemLibrary.GetProjectDirectory() + file;
	}

	public bool IsInIpWhiteList(IReadOnlyList<string>? whiteList)
	{
		if (whiteList == null)
		{
			return true;
		}
		if (whiteList.Count == 0)
		{
			return false;
		}
		TArray<string> val = new TArray<string>();
		UKuroStaticLibrary.GetLocalHostAddresses(ref val, false);
		string[] array = TArrayExtensions.ToArray<string>(val);
		foreach (string white in whiteList)
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] == white)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetIfGlobalSdk()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	public string GetGameId()
	{
		if (GetIfGlobalSdk())
		{
			return "G153";
		}
		return "G152";
	}

	public string? GetLoginNoticeUrl2(string gameId, string language, string serverId)
	{
		string noticeBaseUrl = GetNoticeBaseUrl();
		if (string.IsNullOrEmpty(noticeBaseUrl))
		{
			return null;
		}
		return $"{noticeBaseUrl}/gm/loginNotice/{gameId}/{serverId}/{language}.json";
	}

	public string? GetMarqueeUrl2(string gameId, string serverId)
	{
		string noticeBaseUrl = GetNoticeBaseUrl();
		if (string.IsNullOrEmpty(noticeBaseUrl))
		{
			return null;
		}
		return $"{noticeBaseUrl}/gm/scrollTextNotice/{gameId}/{serverId}/notice.json";
	}

	public string? GetLoginNoticeUrl()
	{
		string noticeBaseUrl = GetNoticeBaseUrl();
		if (string.IsNullOrEmpty(noticeBaseUrl))
		{
			return null;
		}
		return $"{noticeBaseUrl}/{"com.kurogame.aki.internal"}/{UKuroLauncherLibrary.GetAppVersion()}/{"LoginNotice.json"}";
	}

	public string? GetMarqueeUrl()
	{
		string noticeBaseUrl = GetNoticeBaseUrl();
		if (string.IsNullOrEmpty(noticeBaseUrl))
		{
			return null;
		}
		return $"{noticeBaseUrl}/{"com.kurogame.aki.internal"}/{UKuroLauncherLibrary.GetAppVersion()}/{"ScrollTextNotice.json"}";
	}

	public string? GetNoticeBaseUrl()
	{
		string noticeUrl = BaseConfigController.Instance.GetNoticeUrl();
		if (string.IsNullOrEmpty(noticeUrl))
		{
			if (!GlobalData.IsPlayInEditor)
			{
				string appReleaseType = KuroApplication.GetAppReleaseType();
				Log.Instance.Error((ELogModule)144, (ELogAuthor)8, "找不到cdn", new ReadOnlySpan<(string, object)>(("Apptype", (object)appReleaseType)));
			}
			return null;
		}
		return CdnServerDebugConfig.Instance.TryGetNoticeServerPrefixAddress(noticeUrl);
	}

	public string? GetGARUrl(int loginType, string userId, string userName, string token, string area)
	{
		string gARUrl = BaseConfigController.Instance.GetGARUrl();
		if (string.IsNullOrEmpty(gARUrl))
		{
			return null;
		}
		return $"{gARUrl}/UserRegion/GetUserInfo?loginType={loginType}&userId={userId}&token={token}&area={area}&userName={userName}";
	}

	public string? GetXboxRegionUrl()
	{
		string gARUrl = BaseConfigController.Instance.GetGARUrl();
		if (string.IsNullOrEmpty(gARUrl))
		{
			return null;
		}
		return gARUrl + "/UserRegion/GetXboxRegion";
	}

	public string? SetXboxRegionUrl()
	{
		string gARUrl = BaseConfigController.Instance.GetGARUrl();
		if (string.IsNullOrEmpty(gARUrl))
		{
			return null;
		}
		return gARUrl + "/UserRegion/SetXboxRegion";
	}

	public string GetPublicInfo()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("mail_question_key");
		int? id = PlayerInfoModel.Instance.GetId();
		string value = Uri.EscapeDataString(FunctionModel.Instance.GetPlayerName() ?? "");
		string serverId = LoginModel.Instance.GetServerId();
		SdkLoginConfig? sdkLoginConfig = LoginModel.Instance.GetSdkLoginConfig();
		string text = sdkLoginConfig?.Token ?? "";
		string value2 = sdkLoginConfig?.Uid ?? "";
		double serverTime = TimeUtil.Instance.GetServerTime();
		text = UKuroStaticLibrary.Base64Encode(text);
		string text2 = $"{id};{serverId};{text};{serverTime};{stringConfig}";
		text2 = UKuroStaticLibrary.HashStringWithSHA1(text2);
		string value3 = ((!string.IsNullOrEmpty(OverridePackageId)) ? OverridePackageId : KuroSdkController.Instance.GetPackageId());
		string channelId = KuroSdkController.Instance.GetChannelId();
		return $"playerId={id}&playerName={value}&serverId={serverId}&token={text}&timestamp={serverTime}&sign={text2}&playerUid={value2}&pkgId={value3}&channelId={channelId}";
	}

	public string? GetExternalUrl(string rootUrl, EExternalUrlReason reason)
	{
		Log.Instance.Info((ELogModule)144, (ELogAuthor)8, "GetExternalUrl", new ReadOnlySpan<(string, object)>(("rootUrl", (object)rootUrl)));
		if (!string.IsNullOrEmpty(rootUrl) && !string.IsNullOrWhiteSpace(rootUrl))
		{
			string publicInfo = GetPublicInfo();
			switch (reason)
			{
			case EExternalUrlReason.Mail:
			{
				string channelId = KuroSdkController.Instance.GetChannelId();
				return $"{rootUrl}?{publicInfo}&channelId={channelId}";
			}
			case EExternalUrlReason.InviteNewbie:
				return AppendPublicInfo(rootUrl, reason);
			case EExternalUrlReason.CommonH5:
				return AppendPublicInfo(rootUrl, reason);
			case EExternalUrlReason.MailH5:
				return AppendPublicInfo(rootUrl, reason);
			case EExternalUrlReason.GameIntroduction:
			{
				string value = ((!string.IsNullOrEmpty(OverridePackageId)) ? OverridePackageId : KuroSdkController.Instance.GetPackageId());
				string channelId = KuroSdkController.Instance.GetChannelId();
				string value2 = UKuroStaticLibrary.Base64Encode(publicInfo);
				string value3 = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
				string value4 = "game";
				string packageLanguage = LanguageSystem.Instance.PackageLanguage;
				string platformStr = KuroSdkModel.Instance.GetPlatformStr();
				return $"{rootUrl}/{packageLanguage}/?login_info={value2}&packageId={value}&channelId={channelId}&svr_area={value3}&entryType={value4}&platform={platformStr}";
			}
			default:
				return null;
			}
		}
		return null;
	}

	private string AppendPublicInfo(string rootUrl, EExternalUrlReason reason)
	{
		string publicInfo = GetPublicInfo();
		string value = ((!string.IsNullOrEmpty(OverridePackageId)) ? OverridePackageId : KuroSdkController.Instance.GetPackageId());
		string channelId = KuroSdkController.Instance.GetChannelId();
		string platformStr = KuroSdkModel.Instance.GetPlatformStr();
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		string value2 = UKuroStaticLibrary.Base64Encode(publicInfo);
		string value3 = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		string value4 = "game";
		if (reason == EExternalUrlReason.MailH5)
		{
			value4 = "mail";
		}
		string value5 = (rootUrl.Contains("?") ? (rootUrl + "&") : (rootUrl + "?"));
		return $"{value5}login_info={value2}&packageId={value}&channelId={channelId}&platform={platformStr}&lang={packageLanguage}&entryType={value4}&svr_area={value3}";
	}

	public string GetExtendExternalUrl(string originUrl, bool isInternal = true)
	{
		if (string.IsNullOrWhiteSpace(originUrl))
		{
			return "";
		}
		return $"{originUrl}&isInternalBrowser={(isInternal ? 1 : 0)}";
	}

	public string GetLocalHost()
	{
		TArray<string> val = new TArray<string>();
		UKuroStaticLibrary.GetLocalHostAddresses(ref val, false);
		string result = "127.0.0.1";
		if (val.Num() > 0)
		{
			result = val.Get(0);
		}
		for (int i = 0; i < val.Num(); i++)
		{
			string text = val.Get(i);
			if (text.StartsWith("10.0."))
			{
				result = text;
			}
		}
		return result;
	}

	public string GetConfigTextByKey(string key)
	{
		return ConfigMultiTextLang.GetLocalTextNew(key, (string)null) ?? key;
	}

	public string? GetConfigTextByTable(ETableText type, int? id)
	{
		string configIdByTable = GetConfigIdByTable(type, id);
		return ConfigMultiTextLang.GetLocalTextNew(configIdByTable, (string)null);
	}

	public string? GetConfigTextByTable(ETableText type, string? id)
	{
		string configIdByTable = GetConfigIdByTable(type, id);
		return ConfigMultiTextLang.GetLocalTextNew(configIdByTable, (string)null);
	}

	public string GetConfigIdByTable(ETableText type, int? id)
	{
		if (!MultiTextDefine.tableTextMap.TryGetValue(type, out (string, string) value))
		{
			return "";
		}
		return $"{value.Item1}{id}{value.Item2}";
	}

	public string GetConfigIdByTable(ETableText type, string? id)
	{
		if (!MultiTextDefine.tableTextMap.TryGetValue(type, out (string, string) value))
		{
			return "";
		}
		return value.Item1 + id + value.Item2;
	}

	public string? GetFlowConfigLocalText(string key)
	{
		return ConfigMultiTextLang.GetLocalTextNew(key, (string)null);
	}

	public string ReplaceFixedText(string? text, bool useFixedText)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text ?? string.Empty;
		}
		return Regex.Replace(text, "\\{Cus:Fix,(?<params>[^}\\r\\n]+)\\}", (Match match) => RichTextUtils.FixFunc(match.Groups["params"].Value, useFixedText));
	}

	public void RegisterEditorLocalConfig(bool isReload = false)
	{
	}

	public void RegisterFlowTextLocalConfig(string configName)
	{
	}

	public IFlowListInfo? GetFlowListInfo(string flowListName)
	{
		return null;
	}

	public SParkourConfig? GetParkourConfig(string inConfigId)
	{
		return DataTableUtil.GetDataTableRowFromName<SParkourConfig>(EDataTable.Parkour, inConfigId);
	}

	public bool IsUseTempData()
	{
		if (!GlobalData.IsPlayInEditor && !GlobalData.IsRunWithEditorStartConfig())
		{
			return false;
		}
		if (!IsUseTemp.HasValue)
		{
			GenerateEditorDebugServerConfig();
		}
		return IsUseTemp == true;
	}

	public bool? IsStartEditorDebugServer()
	{
		if (!GlobalData.IsPlayInEditor && !GlobalData.IsRunWithEditorStartConfig())
		{
			return false;
		}
		if (!IsAutoStartDebugServer.HasValue)
		{
			GenerateEditorDebugServerConfig();
		}
		return IsAutoStartDebugServer;
	}

	public int? GetGameDebugPort()
	{
		if (!GlobalData.IsPlayInEditor && !GlobalData.IsRunWithEditorStartConfig())
		{
			return null;
		}
		if (!GameDebugport.HasValue)
		{
			GenerateEditorDebugServerConfig();
		}
		return GameDebugport;
	}

	public int? GetEditorDebugPort()
	{
		if (!GlobalData.IsPlayInEditor && !GlobalData.IsRunWithEditorStartConfig())
		{
			return null;
		}
		if (!EditorDebugPort.HasValue)
		{
			GenerateEditorDebugServerConfig();
		}
		return EditorDebugPort;
	}

	private void GenerateEditorDebugServerConfig()
	{
		string text = UBlueprintPathsLibrary.ProjectDir() + "../Config/Raw/Tables/k.可视化编辑/__Temp__/EditorStartConfig.json";
		if (!UBlueprintPathsLibrary.FileExists(text))
		{
			IsUseTemp = false;
			return;
		}
		string text2 = "";
		if (!UKuroStaticLibrary.LoadFileToString(ref text2, text))
		{
			IsUseTemp = false;
			return;
		}
		AdaptEditorSaveConfig adaptEditorSaveConfig = Json.Decode<AdaptEditorSaveConfig>(text2, (JsonSerializerOptions)null);
		if (adaptEditorSaveConfig == null)
		{
			IsUseTemp = false;
			return;
		}
		IsUseTemp = adaptEditorSaveConfig.UseTemp;
		IsAutoStartDebugServer = adaptEditorSaveConfig.IsOpenDebugService;
		GameDebugport = adaptEditorSaveConfig.GameClientGmPort;
		EditorDebugPort = adaptEditorSaveConfig.EditorPort;
	}

	public AdaptEditorConfig? TestLoadEditorConfigData()
	{
		string text = UBlueprintPathsLibrary.ProjectConfigDir() + "../Saved/Editor/JsonConfig/EditorConfig.json";
		if (!UBlueprintPathsLibrary.FileExists(text))
		{
			return null;
		}
		string text2 = "";
		if (!UKuroStaticLibrary.LoadFileToString(ref text2, text))
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)43, "读取本地文件配置失败", new ReadOnlySpan<(string, object)>(("path", (object)text)));
			return null;
		}
		AdaptEditorConfig adaptEditorConfig = Json.Decode<AdaptEditorConfig>(text2, (JsonSerializerOptions)null);
		if (adaptEditorConfig == null)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)43, "读取本地文件配置失败, 反序列化失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return adaptEditorConfig;
	}

	public AdaptEditorConfig? TestSaveEditorConfigData(AdaptEditorConfig? data = null)
	{
		AdaptEditorConfig adaptEditorConfig = null;
		if (data == null)
		{
			return null;
		}
		adaptEditorConfig = data;
		string text = Json.Stringify((object)adaptEditorConfig, (JsonSerializerOptions)null);
		if (text == null)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)43, "IEditorConfig反序列化失败", default(ReadOnlySpan<(string, object)>));
			return adaptEditorConfig;
		}
		string text2 = UBlueprintPathsLibrary.ProjectConfigDir() + "../Saved/Editor/JsonConfig/EditorConfig.json";
		UKuroStaticLibrary.SaveStringToFile(text, text2, false);
		return adaptEditorConfig;
	}

	public void SetIsSilentLogin(bool value)
	{
		IsSilentLogin = value;
	}

	public bool GetIsSilentLogin()
	{
		return IsSilentLogin;
	}

	public Transform CreateTransformFromConfig(IVector? inPos = null, IVector? inRot = null, IVector? inScale = null)
	{
		Transform val = Transform.Create();
		Vector location = Vector.Create((inPos != null) ? ((IVector2D)inPos).X : 0.0, (inPos != null) ? ((IVector2D)inPos).Y : 0.0, (inPos != null) ? inPos.Z : 0.0);
		Rotator val2 = Rotator.Create((float)((inRot != null) ? ((IVector2D)inRot).Y : 0.0), (float)((inRot != null) ? inRot.Z : 0.0), (float)((inRot != null) ? ((IVector2D)inRot).X : 0.0));
		Vector scale3D = Vector.Create((inScale != null) ? ((IVector2D)inScale).X : 0.0, (inScale != null) ? ((IVector2D)inScale).Y : 0.0, (inScale != null) ? inScale.Z : 0.0);
		val.SetLocation((IVector)(object)location);
		val.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
		val.SetScale3D((IVector)(object)scale3D);
		return val;
	}

	public List<string> GetFiles(string folderPath, string? containerStr)
	{
		TArray<string> filesRecursive = UKuroStaticLibrary.GetFilesRecursive(folderPath, "*.*", true, false);
		int num = filesRecursive.Num();
		List<string> list = new List<string>();
		for (int i = 0; i < num; i++)
		{
			string text = filesRecursive.Get(i);
			string fileNameWithoutExtension = GetFileNameWithoutExtension(text);
			if (string.IsNullOrEmpty(containerStr) || fileNameWithoutExtension.StartsWith(containerStr))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public string GetFileNameWithExtension(string file)
	{
		return UBlueprintPathsLibrary.GetCleanFilename(file);
	}

	public string GetFileNameWithoutExtension(string file)
	{
		return UBlueprintPathsLibrary.GetBaseFilename(file, true);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PublicUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PublicUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
