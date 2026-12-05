using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkConfig : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestBaseData_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PlatformSdkConfig _003C_003E4__this;

		public HotFixManager view;

		private Awaiter<IResponse?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlatformSdkConfig platformSdkConfig = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<IResponse> val;
				if (num != 0)
				{
					string applicationReleaseType = platformSdkConfig.GetApplicationReleaseType();
					LauncherLog.Instance.Debug("当前版本", ("edition", (object)applicationReleaseType));
					IPlatformReleaseData platformReleaseData = platformSdkConfig.GetPlatformReleaseData();
					List<string> list = new List<string>();
					if (platformReleaseData.CdnUrlPrefix != null)
					{
						for (int i = 0; i < platformReleaseData.CdnUrlPrefix.Count; i++)
						{
							list.Add(platformReleaseData.CdnUrlPrefix[i]);
						}
					}
					platformSdkConfig.ShuffleList(list);
					val = BaseConfigController.Instance.DoRequest(list, platformSdkConfig._003CRequestBaseData_003Eg__GetHttpFunction_007C36_0, view).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestBaseData_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IResponse result = val.GetResult();
				if (result == null)
				{
					LauncherLog.Instance.Error("获取CDN数据失败，异常流程", default(ReadOnlySpan<(string, object)>));
					result2 = false;
				}
				else
				{
					SdkPlatformConfig sdkPlatformConfig = (platformSdkConfig.SdkServerConfig = LauncherJson.Parse<SdkPlatformConfig>(result.Result));
					LauncherLog.Instance.Info("获取CDN数据成功", ("serverConfig", (object)sdkPlatformConfig));
					Dictionary<string, CsLinkEntry> dictionary = sdkPlatformConfig?.cs_links;
					platformSdkConfig.CsDataMap.Clear();
					if (dictionary != null)
					{
						Dictionary<string, CsLinkEntry>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, CsLinkEntry> current = enumerator.Current;
								platformSdkConfig.CsDataMap[current.Key] = current.Value;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					result2 = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<string, CsLinkEntry> CsDataMap = new Dictionary<string, CsLinkEntry>();

	private IConfigJson? Json;

	private SdkPlatformConfig? SdkServerConfig;

	public bool IsGlobal;

	private string? ConfigPath;

	private bool Initialized;

	private readonly Random _shuffleRandom = new Random();

	private static PlatformSdkConfig? _instance;

	public static PlatformSdkConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PlatformSdkConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		string configPath = GetConfigPath();
		string text = null;
		if (!UKuroStaticLibrary.LoadFileToString(ref text, configPath))
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]PlatformSdkConfig.Initialize failed", ("path", (object)configPath));
			return;
		}
		IsGlobal = BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
		Json = LauncherJson.Parse<IConfigJson>(text);
		LauncherLog.Instance.Info("[PlatformSdkNew]PlatformSdkConfig.Initialized", ("Json", (object)Json));
		Initialized = true;
	}

	private string GetApplicationReleaseType()
	{
		Dictionary<string, string> sdkEnvironment = BaseConfigController.Instance.GetSdkEnvironment();
		if (sdkEnvironment != null)
		{
			string key = KuroApplication.IniPlatformName();
			LauncherLog.Instance.Debug("GetApplicationReleaseType", ("platformName", (object)sdkEnvironment.GetValueOrDefault(key)));
			if (sdkEnvironment.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
			return "Product";
		}
		return "Product";
	}

	private IPlatformReleaseData GetPlatformReleaseData()
	{
		IPlatformData platformData = GetPlatformData();
		return GetApplicationReleaseType() switch
		{
			"Development" => platformData.Development ?? new IPlatformReleaseData(), 
			"Product" => platformData.Release ?? new IPlatformReleaseData(), 
			"Prerelease" => platformData.PreRelease ?? new IPlatformReleaseData(), 
			_ => platformData.Development ?? new IPlatformReleaseData(), 
		};
	}

	private IPlatformData GetPlatformData()
	{
		if (!Initialized)
		{
			Initialize();
		}
		if (Platform.Instance.Type == EPlatformType.PS5 && Json != null && Json.PS5 != null)
		{
			return Json.PS5;
		}
		return new IPlatformData();
	}

	private string GetConfigPath()
	{
		if (ConfigPath == null)
		{
			ConfigPath = UBlueprintPathsLibrary.ProjectConfigDir() + "Kuro/KuroPlatformSdkConfig.json";
		}
		return ConfigPath;
	}

	public string GetProjectId()
	{
		return GetPlatformData().projectId ?? "";
	}

	public string GetProductId()
	{
		return GetPlatformReleaseData().productId ?? "";
	}

	public string GetChannelId()
	{
		return GetPlatformData().channelId ?? "";
	}

	public string GetPlatform()
	{
		return GetPlatformData().platform ?? "";
	}

	public string GetVersion()
	{
		return GetPlatformData().version ?? "";
	}

	public string GetSdkVersion()
	{
		return GetPlatformData().sdkVersion ?? "";
	}

	public string GetSdkServerVersion()
	{
		return GetPlatformData().sdkServerVersion ?? "";
	}

	private string ReplaceLanguageString(string inString)
	{
		string text = LauncherLanguageLib.Instance.PackageLanguage ?? "";
		return inString.Replace("language_{0}", "language_" + text);
	}

	public string GetPrivacyPolicy()
	{
		if (SdkServerConfig != null)
		{
			string privacyPolicy = SdkServerConfig.PrivacyPolicy;
			if (IsGlobal && !string.IsNullOrEmpty(SdkServerConfig.PrivacyPolicy))
			{
				return ReplaceLanguageString(privacyPolicy ?? "");
			}
			return privacyPolicy ?? "";
		}
		return "";
	}

	public string GetTermsOfService()
	{
		if (SdkServerConfig != null)
		{
			string termsOfService = SdkServerConfig.TermsOfService;
			if (IsGlobal && !string.IsNullOrEmpty(SdkServerConfig.TermsOfService))
			{
				return ReplaceLanguageString(termsOfService ?? "");
			}
			return termsOfService ?? "";
		}
		return "";
	}

	public string GetChildPolicy()
	{
		if (SdkServerConfig != null)
		{
			string childProtocol = SdkServerConfig.ChildProtocol;
			if (IsGlobal && !string.IsNullOrEmpty(SdkServerConfig.ChildProtocol))
			{
				return ReplaceLanguageString(childProtocol ?? "");
			}
			return childProtocol ?? "";
		}
		return "";
	}

	public string GetServerUrl(bool spare = false)
	{
		int num = (spare ? 1 : 0);
		if (SdkServerConfig != null && SdkServerConfig.ServerUrl != null)
		{
			if (SdkServerConfig.ServerUrl.Count > num)
			{
				return SdkServerConfig.ServerUrl[num];
			}
			if (SdkServerConfig.ServerUrl.Count > 0)
			{
				return SdkServerConfig.ServerUrl[0];
			}
		}
		LauncherLog.Instance.Error("获取服务器地址失败", default(ReadOnlySpan<(string, object)>));
		return "";
	}

	public string GetPayUrl(bool spare = false)
	{
		int num = (spare ? 1 : 0);
		if (SdkServerConfig != null && SdkServerConfig.PayUrl != null)
		{
			if (SdkServerConfig.PayUrl.Count > num)
			{
				return SdkServerConfig.PayUrl[num];
			}
			if (SdkServerConfig.PayUrl.Count > 0)
			{
				return SdkServerConfig.PayUrl[0];
			}
		}
		LauncherLog.Instance.Error("获取支付地址失败", default(ReadOnlySpan<(string, object)>));
		return "";
	}

	public string GetClientId()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.client_id ?? "";
		}
		return "";
	}

	public string GetClientSecret()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.client_secret ?? "";
		}
		return "";
	}

	public string GetPlatformPkg()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.platform_pkg ?? "";
		}
		return "";
	}

	public string GetPlatformClientId()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.platform_client_id ?? "";
		}
		return "";
	}

	public string GetPlatformClientSecret()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.platform_client_secret ?? "";
		}
		return "";
	}

	public string GetUserCenterUrl()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.UserCenterUrl ?? "";
		}
		return "";
	}

	public string GetDataReportUrl()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.DataReportUrl ?? "";
		}
		return "";
	}

	public string GetKuroDataReportUrl()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.kuro_DataReportUrl ?? "";
		}
		return "";
	}

	public string GetDataReportId()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.DataReportId ?? "";
		}
		return "";
	}

	public string GetCustomServiceUrl()
	{
		if (SdkServerConfig != null)
		{
			return SdkServerConfig.CustomServiceUrl ?? "";
		}
		return "";
	}

	public string GetCustomerServiceUrl(string language)
	{
		CsDataMap.TryGetValue(language, out CsLinkEntry value);
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("data", CsDataMap);
		buffer[1] = ("language", language);
		instance.Debug("获取客服链接", buffer);
		if (value == null)
		{
			CsDataMap.TryGetValue("en", out value);
		}
		LauncherLog instance2 = LauncherLog.Instance;
		(string, object) reference = ("jsonLinkData.link", value?.link);
		instance2.Debug("获取客服链接", new ReadOnlySpan<(string, object)>(in reference));
		return value?.link ?? "";
	}

	private string BuildHttp(string httpPre)
	{
		string applicationReleaseType = GetApplicationReleaseType();
		string projectId = GetProjectId();
		string channelId = GetChannelId();
		string productId = GetProductId();
		return $"{httpPre}/{applicationReleaseType}/{projectId}/{channelId}/{productId}/config.json";
	}

	[AsyncStateMachine(typeof(_003CRequestBaseData_003Ed__36))]
	public UniTask<bool> RequestBaseData(HotFixManager? view = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBaseData_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBaseData_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<string> ShuffleList(List<string> list)
	{
		for (int num = list.Count - 1; num > 0; num--)
		{
			int index = _shuffleRandom.Next(num + 1);
			string value = list[num];
			list[num] = list[index];
			list[index] = value;
		}
		return list;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PlatformSdkConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PlatformSdkConfig()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
