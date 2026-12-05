using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CloudGameManager : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForUser_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CloudGameManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CloudGameManager cloudGameManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "WaitForUser", default(ReadOnlySpan<(string, object)>));
				if (!cloudGameManager.IsReboot)
				{
					if (cloudGameManager.WaitingForUserDb == null)
					{
						cloudGameManager.WaitingForUserDb = new CustomPromise();
						cloudGameManager.OnWaitingForUser();
					}
					Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "WaitForUser Waiting……", default(ReadOnlySpan<(string, object)>));
					UniTask promise = cloudGameManager.WaitingForUserDb.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForUser_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_00f1;
				}
				Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "WaitForUser skip cause reboot", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00f1:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	public UKuroCloudGameWrapper? KuroCloudGameWrapper;

	private readonly Dictionary<ECloudGameReceiveDataKey, TCloudGameOnReceiveDataFunction> FunctionLookup = new Dictionary<ECloudGameReceiveDataKey, TCloudGameOnReceiveDataFunction>();

	private ICloudGameUserInfo? UserInfo;

	private ICloudGamePadInfo? CloudGamePadInfoInternal;

	private string DeviceMargin;

	private int CloudGameDpiInternal;

	private bool IsReboot;

	private bool IsWeb;

	private CustomPromise? WaitingForUserDb;

	private bool IsRefreshLogin;

	private readonly string WaitingForDbFlagFilePath;

	private readonly string WaitingForDbSavePath;

	private int DeviceScreenWidthInternal;

	private int DeviceScreenHeightInternal;

	private int ScreenWidthInternal;

	private int ScreenHeightInternal;

	private TimerHandle? TimeoutTimer;

	private readonly Action<int, int> OnResolutionChange = (int width, int height) =>
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("width", width);
		buffer[1] = ("height", height);
		instance.Info((ELogModule)225, (ELogAuthor)16, "OnResolutionChange:", (ReadOnlySpan<(string, object)>)buffer);
		FIntPoint screenResolution = new FIntPoint(width, height);
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetScreenResolution(screenResolution);
		gameUserSettings.ApplySettings(true);
	};

	private static CloudGameManager? _instance;

	public bool IsCloudGame => Platform.Instance.IsCloudGame();

	public bool IsWebPlatform => IsWeb;

	public string CloudGameTraceId => UserInfo?.TraceId ?? "";

	public ICloudGameUserInfo CloudUserInfo
	{
		get
		{
			return UserInfo;
		}
		set
		{
			UserInfo = value;
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "设置云游戏userInfo", new ReadOnlySpan<(string, object)>(("userInfo", (object)value)));
		}
	}

	public ICloudGamePadInfo? CloudGamePadInfo => CloudGamePadInfoInternal;

	public int CloudGameDpi => CloudGameDpiInternal;

	public int DeviceScreenWidth => DeviceScreenWidthInternal;

	public int DeviceScreenHeight => DeviceScreenHeightInternal;

	public int ScreenWidth => ScreenWidthInternal;

	public int ScreenHeight => ScreenHeightInternal;

	public static CloudGameManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CloudGameManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public CloudGameManager()
	{
		DeviceMargin = "";
		CloudGameDpiInternal = 180;
		DeviceScreenWidthInternal = 1920;
		DeviceScreenHeightInternal = 1080;
		ScreenWidthInternal = 1920;
		ScreenHeightInternal = 1080;
		WaitingForDbFlagFilePath = UKismetSystemLibrary.ConvertToAbsolutePath(UKuroLauncherLibrary.GameSavedDir() + "waiting_for_db.txt");
		WaitingForDbSavePath = UKismetSystemLibrary.ConvertToAbsolutePath(UKuroLauncherLibrary.GameSavedDir() + "SaveDownloadDone.json");
	}

	public ILoginInfo GetCloudGameLoginInfo()
	{
		return UserInfo.LoginInfo;
	}

	public void Init()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		string commandLine = UKismetSystemLibrary.GetCommandLine();
		IsReboot = commandLine.Contains("-Reboot");
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "云游戏初始化", new ReadOnlySpan<(string, object)>(("IsReboot", (object)IsReboot)));
		if (IsCloudGame)
		{
			UPerfSightHelper.PostEvent(601, "1");
			UKuroCloudGameWrapper val = (KuroCloudGameWrapper = new UKuroCloudGameWrapper());
			val.CloudGameOnReceiveDataDelegate.Bind((Action<string>)OnReceiveData);
			val.CloudGameOnReceiveDataWithKeyDelegate.Bind((Action<string, string>)OnReceiveDataWithKey);
			val.CloudGameOnChangeResolutionDelegate.Bind(OnResolutionChange);
			BindFunction(ECloudGameReceiveDataKey.OnGamePadDeviceChange, OnGamePadDeviceChange);
			BindFunction(ECloudGameReceiveDataKey.OnGameWindowStatusChanged, OnGameWindowStatusChanged);
			BindFunction(ECloudGameReceiveDataKey.OnPostRedDotRefresh, OnPostRedDotRefresh);
			BindFunction(ECloudGameReceiveDataKey.OnCustomerRedDotRefresh, OnCustomerRedDotRefresh);
			if (CloudGameManagerLauncher.Instance.IsPreLaunch)
			{
				BindFunction(ECloudGameReceiveDataKey.OnCloudGameLoginPreLaunch, OnUserLoginPreLaunch);
				BindFunction(ECloudGameReceiveDataKey.SetIsWebPlatform, OnSetWebPlatform);
			}
			else
			{
				ParseCommandLine();
				BindFunction(ECloudGameReceiveDataKey.OnCloudGameLogin, OnUserLogin);
			}
			InitSettings();
		}
	}

	private void OnGameWindowStatusChanged(string resultJson)
	{
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "Cloud KuroGameWinStateBindFunction", new ReadOnlySpan<(string, object)>(("data", (object)resultJson)));
		string text = ParseGameWindowStateStatus(resultJson);
		if (text != null)
		{
			KuroSdkModel.Instance.OnSdkFocusChange(text == "0");
		}
	}

	private void OnPostRedDotRefresh(string dataJson)
	{
		if (KuroSdkController.Instance == null)
		{
			Log.Instance.Warn((ELogModule)225, (ELogAuthor)16, "OnPostRedDotRefresh: KuroSdkController未就绪，丢弃推送", new ReadOnlySpan<(string, object)>(("data", (object)dataJson)));
			return;
		}
		bool postWebViewRedPointState = !string.IsNullOrEmpty(dataJson) && dataJson.Contains("showRed") && (dataJson.Contains("1") || dataJson.Contains("YES"));
		KuroSdkController.Instance.SetPostWebViewRedPointState(postWebViewRedPointState);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	}

	private void OnCustomerRedDotRefresh(string dataJson)
	{
		if (KuroSdkController.Instance == null)
		{
			Log.Instance.Warn((ELogModule)225, (ELogAuthor)16, "OnCustomerRedDotRefresh: KuroSdkController未就绪，丢弃推送", new ReadOnlySpan<(string, object)>(("data", (object)dataJson)));
			return;
		}
		Match match = (string.IsNullOrEmpty(dataJson) ? Match.Empty : Regex.Match(dataJson, "\"isredot\"\\s*:\\s*(-?\\d+)"));
		if (!match.Success)
		{
			Log.Instance.Warn((ELogModule)225, (ELogAuthor)16, "OnCustomerRedDotRefresh: 未找到isredot字段，丢弃推送", new ReadOnlySpan<(string, object)>(("data", (object)dataJson)));
			return;
		}
		bool customerServiceRedPointState = int.Parse(match.Groups[1].Value) > 0;
		KuroSdkController.Instance.SetCustomerServiceRedPointState(customerServiceRedPointState);
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	private string? ParseGameWindowStateStatus(string result)
	{
		if (string.IsNullOrEmpty(result))
		{
			return null;
		}
		if (result.StartsWith('{') || result.StartsWith('['))
		{
			return Json.Parse<GameWindowStateData>(result, (JsonSerializerOptions)null)?.status;
		}
		string[] array = result.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2 && array2[0] == "status")
			{
				return array2[1];
			}
		}
		return null;
	}

	private void InitCloudGamePlatform(string platform)
	{
		Platform.Instance.CloudGamePlatform = platform;
		switch (platform)
		{
		case "Android":
		case "IOS":
			Info.Instance.SwitchInputControllerType((EInputControllerType)5, "InitCloudGame Mobile");
			break;
		case "Mac":
		case "Windows":
			Info.Instance.SwitchInputControllerType((EInputControllerType)1, "InitCloudGame Desktop");
			break;
		}
		TryRequestGamePadDevice();
	}

	private void InitSettings()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideMultipleRuntimeGridNames Grid_Near&Grid_Middle&Grid_Middle_Far&Grid_Far&Grid_SuperFar&Grid_SSuperFar&Grid_HLOD_Small&Grid_HLOD_Middle&Grid_HLOD&Grid_HLOD_Volume_Small&Grid_HLOD_Volume_Middle&Grid_HLOD_Volume&GridRuntime_Landscape&GridRuntime_LandscapeHLOD&Grid_Water&Grid_Impostor&Grid_ExtremeFarFoliage&Grid_Foliage_Normal&Grid_ISM_Near&Grid_ISM_Middle&Grid_ISM_Far&Grid_ISM_SuperFar&Grid_Foliage_Near&Grid_Foliage_Grass&Grid_Foliage_Middle&Grid_Foliage_Far&Grid_Foliage_SuperFar&Grid_ReverseMiddle&Grid_ReverseFar&Grid_ReverseSuperFar&Grid_SSuperFarReverse&Grid_EnclosedSpaceNear&Grid_EnclosedSpaceMiddle&Grid_EnclosedSpaceFar&Grid_EnclosedSpaceSuperFar&Grid_EnclosedSpaceSSuperFar&Grid_AudioNear&Grid_AudioMiddle&Grid_AudioFar&Grid_AudioSuperFar&Grid_PcgWater&Grid_Light_Middle&Grid_Light_Far&Grid_HighResLandscape&Grid_MSuperFar&HLOD0_200m_300m&HLOD0_300m_500m&HLOD1_400m_800m&HLOD0_500m_1000m&HLOD0_500m_1500m&HLOD1_600m_1200m&HLOD1_800m_2500m&HLOD1_800m_4000m", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.OverrideMultipleRuntimeGridLoadingRangeValues 60&85&200&180&650&2600&100&140&170&100&190&250&440&3500&610&450&1300&274&60&83&100&150&40&80&100&100&196&260&430&860&2600&50&80&130&650&860&40&80&252&86&440&120&156&300&1300&260&430&690&860&1300&1040&2160&3460", (APlayerController)null);
	}

	private void OnReceiveData(string dataJson)
	{
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnReceiveData:", new ReadOnlySpan<(string, object)>(("key", (object)dataJson)));
		if (!Enum.TryParse<ECloudGameReceiveDataKey>(dataJson, out var result) || !FunctionLookup.ContainsKey(result))
		{
			Log.Instance.Error((ELogModule)225, (ELogAuthor)16, "OnReceiveData: 函数未绑定", new ReadOnlySpan<(string, object)>(("key", (object)dataJson)));
		}
		else
		{
			FunctionLookup[result](dataJson);
		}
	}

	private void OnReceiveDataWithKey(string key, string data)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("key", key);
		buffer[1] = ("data", data);
		instance.Info((ELogModule)225, (ELogAuthor)16, "OnReceiveDataWithKey:", (ReadOnlySpan<(string, object)>)buffer);
		if (!Enum.TryParse<ECloudGameReceiveDataKey>(key, out var result) || !FunctionLookup.ContainsKey(result))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("key", key);
			buffer2[1] = ("data", data);
			instance2.Error((ELogModule)225, (ELogAuthor)16, "OnReceiveDataWithKey: 函数未绑定", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			FunctionLookup[result](data);
		}
	}

	public void BindFunction(ECloudGameReceiveDataKey key, TCloudGameOnReceiveDataFunction func)
	{
		FunctionLookup[key] = func;
	}

	public void UnBindFunction(ECloudGameReceiveDataKey key)
	{
		FunctionLookup.Remove(key);
	}

	public void SendData(ECloudGameSendData data)
	{
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "SendData", new ReadOnlySpan<(string, object)>(("data", (object)data)));
		UKuroCloudGameWrapper.SendDataToPipeBinary(data.ToString());
	}

	public void SendDataByKey(ECloudGameSendData key, string data)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("key", key);
		buffer[1] = ("data", data);
		instance.Info((ELogModule)225, (ELogAuthor)16, "SendDataByKey", (ReadOnlySpan<(string, object)>)buffer);
		UKuroCloudGameWrapper.SendDataToPipeBinaryWithKey(key.ToString(), data);
	}

	public void TryRequestGamePadDevice()
	{
		if (IsCloudGame)
		{
			SendData(ECloudGameSendData.RequestGamePadDevice);
		}
	}

	public void OnGamePadDeviceChange(string gamePadJson)
	{
		CloudGamePadInfo cloudGamePadInfo = Json.Decode<CloudGamePadInfo>(gamePadJson, (JsonSerializerOptions)null);
		if (cloudGamePadInfo == null)
		{
			Log.Instance.Error((ELogModule)225, (ELogAuthor)16, "OnGamePadDeviceChange error, gamePadInfo parse fail", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool flag = cloudGamePadInfo.IsConnectPad == 1;
		if (flag)
		{
			CloudGamePadInfoInternal = cloudGamePadInfo;
		}
		else
		{
			CloudGamePadInfoInternal = null;
		}
		EventSystem.Instance.Emit(EEventName.ControllerConnectChange, flag, cloudGamePadInfo.ProductId, cloudGamePadInfo.VendorId);
	}

	public void ExitGame(string str)
	{
		string data = Json.Encode((object)new ExitGameInfo
		{
			Content = str
		}, (JsonSerializerOptions)null);
		SendDataByKey(ECloudGameSendData.ExitGame, data);
	}

	public void ParseCommandLine()
	{
		string commandLine = UKismetSystemLibrary.GetCommandLine();
		Match match = CloudGameDefine.CloudGameDeviceRegex.Match(commandLine);
		if (match.Success)
		{
			DeviceMargin = match.Groups[1].Value;
		}
		Match match2 = CloudGameDefine.CloudGameDpiRegex.Match(commandLine);
		if (match2.Success)
		{
			if (float.TryParse(match2.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				CloudGameDpiInternal = (int)MathF.Round(result);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("value", match2.Groups[1].Value);
				buffer[1] = ("defaultDpi", CloudGameDpiInternal);
				instance.Warn((ELogModule)225, (ELogAuthor)16, "Dpi解析失败，使用默认值", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		Match match3 = CloudGameDefine.CloudGameDeviceScreenResolution.Match(commandLine);
		if (match3.Success)
		{
			DeviceScreenWidthInternal = int.Parse(match3.Groups[1].Value);
			DeviceScreenHeightInternal = int.Parse(match3.Groups[2].Value);
		}
		Match match4 = CloudGameDefine.CloudGameScreenResolution.Match(commandLine);
		if (match4.Success)
		{
			ScreenWidthInternal = int.Parse(match4.Groups[1].Value);
			ScreenHeightInternal = int.Parse(match4.Groups[2].Value);
		}
		Match match5 = CloudGameDefine.CloudGameIsWeb.Match(commandLine);
		if (match5.Success)
		{
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "isWebMatch", new ReadOnlySpan<(string, object)>(("value", (object)match5.Groups[1].Value)));
			if (match5.Groups[1].Value != "%d")
			{
				IsWeb = match5.Groups[1].Value == "1";
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("-CloudGame", IsCloudGame);
		buffer2[1] = ("-Device", DeviceMargin);
		buffer2[2] = ("-Dpi", CloudGameDpiInternal);
		buffer2[3] = ("-DeviceScreenWidth", DeviceScreenWidthInternal);
		buffer2[4] = ("-DeviceScreenHeight", DeviceScreenHeightInternal);
		buffer2[5] = ("-IsWeb", IsWeb);
		instance2.Info((ELogModule)225, (ELogAuthor)16, "初始化云游戏平台类型", (ReadOnlySpan<(string, object)>)buffer2);
	}

	public void OnUserLogin(string loginInfoJson)
	{
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLogin", new ReadOnlySpan<(string, object)>(("loginInfoJson", (object)loginInfoJson)));
		CloudGameUserInfoLegacy cloudGameUserInfoLegacy = Json.Decode<CloudGameUserInfoLegacy>(loginInfoJson, (JsonSerializerOptions)null);
		if (cloudGameUserInfoLegacy == null)
		{
			Log.Instance.Error((ELogModule)225, (ELogAuthor)16, "OnUserLogin error, userInfo parse fail", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LoginInfo loginInfo = new LoginInfo
		{
			LoginCode = cloudGameUserInfoLegacy.LoginCode,
			Uid = cloudGameUserInfoLegacy.Uid,
			UserName = cloudGameUserInfoLegacy.UserName,
			Token = cloudGameUserInfoLegacy.Token
		};
		CloudGameUserInfo item = (CloudGameUserInfo)(CloudUserInfo = new CloudGameUserInfo
		{
			LoginInfo = loginInfo,
			TraceId = "",
			Platform = Platform.Instance.CloudGamePlatform,
			Fps = 0f,
			Dpi = 0f,
			DeviceResolution = new ResolutionInfo
			{
				Width = 0,
				Height = 0
			},
			ScreenResolution = new ResolutionInfo
			{
				Width = 0,
				Height = 0
			},
			ServerTag = "",
			Device = ""
		});
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLogin", new ReadOnlySpan<(string, object)>(("CloudUserInfo", (object)item)));
		InitCloudGamePlatform(Platform.Instance.CloudGamePlatform);
		LoginController.Instance.OnSdkLogin(GetCloudGameLoginInfo());
	}

	public void OnSetWebPlatform(string isWeb)
	{
		IsWeb = isWeb == "1";
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnSetWebPlatform", new ReadOnlySpan<(string, object)>(("IsWeb", (object)isWeb)));
	}

	public void OnUserLoginPreLaunch(string loginInfoJson)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch 1", new ReadOnlySpan<(string, object)>(("loginInfoJson", (object)loginInfoJson)));
		if (WaitingForUserDb == null)
		{
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch error, not waiting", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CloudGameUserInfo cloudGameUserInfo = Json.Decode<CloudGameUserInfo>(loginInfoJson, (JsonSerializerOptions)null);
		if (cloudGameUserInfo == null)
		{
			Log.Instance.Error((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch error, userInfo parse fail", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CloudUserInfo = cloudGameUserInfo;
		InitCloudGamePlatform(cloudGameUserInfo.Platform);
		DeviceMargin = cloudGameUserInfo.Device;
		CloudGameDpiInternal = (int)MathF.Round(cloudGameUserInfo.Dpi);
		DeviceScreenWidthInternal = cloudGameUserInfo.DeviceResolution.Width;
		DeviceScreenHeightInternal = cloudGameUserInfo.DeviceResolution.Height;
		ScreenWidthInternal = cloudGameUserInfo.ScreenResolution.Width;
		ScreenHeightInternal = cloudGameUserInfo.ScreenResolution.Height;
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetScreenResolution(new FIntPoint(ScreenWidth, ScreenHeight));
		gameUserSettings.ApplySettings(true);
		if (IsRefreshLogin)
		{
			IsRefreshLogin = false;
			CustomPromise? waitingForUserDb = WaitingForUserDb;
			if (waitingForUserDb != null)
			{
				waitingForUserDb.SetResult();
			}
			WaitingForUserDb = null;
			Log.Instance.Info((ELogModule)225, (ELogAuthor)82, "OnUserLoginPreLaunch RefreshLogin Done", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (UBlueprintPathsLibrary.FileExists(WaitingForDbFlagFilePath))
		{
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch delete file", new ReadOnlySpan<(string, object)>(("WaitingForDbFlagFilePath", (object)WaitingForDbFlagFilePath)));
			UKuroLauncherLibrary.DeleteFile(WaitingForDbFlagFilePath);
		}
		ResetTimeController.GetOrCreateInstance().ResetTime();
		LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)4);
		int tryTimes = 0;
		TimeoutTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			tryTimes++;
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch Wait DB replaced", new ReadOnlySpan<(string, object)>(("tryTimes", (object)tryTimes)));
			bool flag = UBlueprintPathsLibrary.FileExists(WaitingForDbSavePath);
			if (flag || tryTimes >= 10)
			{
				if (TimeoutTimer != null)
				{
					TimerSystem.Instance.Remove(TimeoutTimer);
					TimeoutTimer = null;
				}
				CustomPromise? waitingForUserDb2 = WaitingForUserDb;
				if (waitingForUserDb2 != null)
				{
					waitingForUserDb2.SetResult();
				}
				WaitingForUserDb = null;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("replaced", flag);
				buffer[1] = ("tryTimes", tryTimes);
				instance.Info((ELogModule)225, (ELogAuthor)16, "OnUserLoginPreLaunch Done", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	private void OnWaitingForUser()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (WaitingForUserDb == null)
		{
			WaitingForUserDb = new CustomPromise();
		}
		UKuroStaticLibrary.SaveStringToFile("OnWaitingForUser", WaitingForDbFlagFilePath, false);
		LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)4);
		SendData(ECloudGameSendData.RequestLoginPreLaunch);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "OnWaitingForUser save file", new ReadOnlySpan<(string, object)>(("WaitingForDbFlagFilePath", (object)WaitingForDbFlagFilePath)));
	}

	[AsyncStateMachine(typeof(_003CWaitForUser_003Ed__62))]
	public UniTask WaitForUser()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForUser_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForUser_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestRefreshLogin()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)225, (ELogAuthor)82, "RequestRefreshLogin", default(ReadOnlySpan<(string, object)>));
		IsRefreshLogin = true;
		if (WaitingForUserDb == null)
		{
			WaitingForUserDb = new CustomPromise();
		}
		SendData(ECloudGameSendData.RequestLoginPreLaunch);
	}

	public IReadOnlyList<float> GetCloudGameSafeZone()
	{
		if (!IsCloudGame)
		{
			return CloudGameDefine.DefaultDeviceMargin;
		}
		IReadOnlyList<float> readOnlyList = CloudGameDefine.DefaultDeviceMargin;
		if (CloudGameDefine.DeviceMarginMap.ContainsKey(DeviceMargin))
		{
			readOnlyList = CloudGameDefine.DeviceMarginMap[DeviceMargin];
		}
		if (readOnlyList == null || readOnlyList.Count < 4)
		{
			return CloudGameDefine.DefaultDeviceMargin;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("left", readOnlyList[0]);
		buffer[1] = ("top", readOnlyList[2]);
		buffer[2] = ("right", readOnlyList[1]);
		buffer[3] = ("bottom", readOnlyList[3]);
		instance.Info((ELogModule)225, (ELogAuthor)16, "设置UiSafeZone", (ReadOnlySpan<(string, object)>)buffer);
		return readOnlyList;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CloudGameManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CloudGameManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
