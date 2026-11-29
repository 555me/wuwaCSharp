using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Launcher;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PlatformSdkBase
{
	private enum ESdkLogLevel
	{
		Debug,
		Info,
		Warn,
		Error
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetExternalCollectionId_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetExternalCollectionId_003Ed__145>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = "";
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetOnlyRegionInfo_003Ed__142 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetOnlyRegionInfo_003Ed__142>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = "";
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetSdkBlockingUser_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<string, bool>> _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<string, bool> result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSdkBlockingUser_003Ed__122>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = new Dictionary<string, bool>();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSaveSingleServerRegion_003Ed__141 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSaveSingleServerRegion_003Ed__141>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = false;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private const int TIMEGAP = 1000;

	private const int WEBVIEWCD = 5000;

	private const int ONEYEARTIME = 31536000;

	private const string CUSTOMINFOKEY = "custom_info";

	private const string CUSTOMINFOROUTE = "customer_info/";

	private TimerHandle? CheckPostWebViewInitTimer;

	private TimerHandle? CheckIfHasInitTimer;

	protected double LastOpenTime;

	protected double LastOpenPostViewTime;

	protected readonly string FeedBackSt = "{0}?token={1}&svr_id={2}&uid={3}&user_name={4}&role_name={5}&role_id={6}&lang={7}";

	protected string CurrentDid = "";

	protected List<Action<SharePlatformSt[]>> GetSharePlatformCallBackList = new List<Action<SharePlatformSt[]>>();

	private bool GetSharePlatformState;

	private bool CurrentProtocolState;

	protected bool CurrentCustomerShowState;

	protected bool ExternalLoginState;

	protected Dictionary<string, SdkAchievementContentData> AchievementMap = new Dictionary<string, SdkAchievementContentData>();

	private bool PlayOnlyState;

	public virtual void Init()
	{
		KuroOnLogBindFunction();
		BindProtocolListener();
		BindShareResultListener();
		KuroSdkExitBindFunction();
		KuroSdkBindRedPointFunction(RedPointCallBack);
		KuroSdkQueryProductBindFunction();
		KuroDeepLinkBindFunction();
		KuroGameWinStateBindFunction();
		BindSpecialEvent();
		BindExternalEvent();
		if (KuroSdkController.Instance.CanUseSdk())
		{
			StartInitProgress();
		}
		SetGamePadMode(Info.Instance.IsInGamepad());
		CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
	}

	private void StartInitProgress()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		if (!UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			((FMulticastScriptDelegate)UKuroSDKManager.Get().LogoutDelegate).Clear();
			if ((UnrealScriptStructProxy)(object)LauncherSdk.Get().CacheLoginData == (UnrealScriptStructProxy)null && !LoginModel.Instance.HasBackToGameData())
			{
				SdkLogout();
			}
			EventSystem.Instance.Emit(EEventName.SdkInitDone);
		}
		else
		{
			UKuroSDKManager.SetIfGlobalSdk(KuroSdkController.Instance.GetIfGlobalSdk());
			SetFont();
			CheckIfHasInitTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				CheckIfInitSuccess();
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	public virtual void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated)
	{
	}

	private void CheckIfInitSuccess()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		if (!UKuroSDKManager.GetSdkInitState())
		{
			return;
		}
		UKuroSDKManager.SetWindowsMode(false);
		SdkSplashScreenEndSuccess();
		KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroNotiLanguage);
		KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROINITIALIZEPOSTWEBVIEW);
		if (Platform.Instance.IsWindowsOnlyPlatform() && KuroSdkController.Instance.GetIfGlobalSdk())
		{
			CheckPostWebViewInitTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				CheckIfInitPostWebView();
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
		if (CheckIfHasInitTimer != null)
		{
			TimerSystem.Instance.Remove(CheckIfHasInitTimer);
			CheckIfHasInitTimer = null;
		}
		EventSystem.Instance.Emit(EEventName.SdkInitDone);
	}

	protected virtual void OnInit()
	{
	}

	public virtual void ShowExternalLogin()
	{
		if (KuroSdkController.Instance.CanUseSdk() && Platform.Instance.IsIOSPlatform())
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "ShowExternalLoginUI", default(ReadOnlySpan<(string, object)>));
			UKuroSDKManager.ShowExternalLogin();
		}
	}

	private void SdkSplashScreenEndSuccess()
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			UKuroSDKManager.PostSplashScreenEndSuccess();
		}
	}

	protected void SdkDoInit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroSDKEventType val = (UKuroSDKEventType)17;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
	}

	private void CheckIfInitPostWebView()
	{
		if (UKuroSDKManager.GetPostWebViewInitState())
		{
			if (CheckPostWebViewInitTimer != null)
			{
				TimerSystem.Instance.Remove(CheckPostWebViewInitTimer);
				CheckPostWebViewInitTimer = null;
			}
		}
		else
		{
			KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROINITIALIZEPOSTWEBVIEW);
		}
	}

	public virtual void SdkLogout()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "游戏注销", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			UKuroSDKEventType val = (UKuroSDKEventType)6;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
		}
	}

	private void RedPointCallBack(int result)
	{
		bool postWebViewRedPointState = result == 1;
		KuroSdkController.Instance.SetPostWebViewRedPointState(postWebViewRedPointState);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	}

	public virtual void SdkLogin()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!GetProtocolState() || !UKuroSDKManager.GetSdkInitState())
		{
			return;
		}
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "开始进行Sdk登录!!!", default(ReadOnlySpan<(string, object)>));
		if (!KuroSdkController.Instance.CanUseSdk())
		{
			return;
		}
		HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)1, (string)null);
		if (Platform.Instance.IsWindowsOnlyPlatform())
		{
			if (UKuroLauncherLibrary.IsFirstIntoLauncher())
			{
				UKuroSDKEventType val = (UKuroSDKEventType)0;
				UKuroSDKManager.KuroSDKEvent(ref val, "");
			}
			else
			{
				UKuroSDKEventType val = (UKuroSDKEventType)7;
				UKuroSDKManager.KuroSDKEvent(ref val, "");
			}
		}
		else
		{
			UKuroSDKEventType val = (UKuroSDKEventType)0;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
		}
	}

	public virtual void SdkKick()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "响应Sdk踢人完成!!!，返回sdk", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			UKuroSDKEventType val = (UKuroSDKEventType)1;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
			KuroSdkController.Instance.IsKick = true;
			EventSystem.Instance.Emit(EEventName.SdkKick);
		}
	}

	public virtual void SdkSelectRole()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报选择角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = KuroSdkControllerTool.GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)2;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	public virtual void SdkCreateRole()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报创建新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string createRoleInfo = KuroSdkControllerTool.GetCreateRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)3;
			UKuroSDKManager.KuroSDKEvent(ref val, createRoleInfo);
		}
	}

	public virtual void SdkLevelUpRole()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报角色升级", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = KuroSdkControllerTool.GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)4;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	public virtual void SdkExit()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "游戏退出", default(ReadOnlySpan<(string, object)>));
		if (GlobalData.IsPlayInEditor)
		{
			UKismetSystemLibrary.QuitGame((UObject)(object)GlobalData.World, (APlayerController)null, (EQuitPreference)0, false);
			return;
		}
		if (!KuroSdkController.Instance.CanUseSdk())
		{
			KuroApplication.ExitWithReason(false, "SDK");
			return;
		}
		EventSystem.Instance.Emit(EEventName.ExitGamePush);
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			KuroApplication.ExitWithReason(false, "SDK");
		}
		else if ((int)Info.Instance.PlatformType == 1 || ((int)Info.Instance.PlatformType == 2 && KuroSdkController.Instance.GetIfGlobalSdk()))
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "直接退出", default(ReadOnlySpan<(string, object)>));
			KuroApplication.ExitWithReason(false, "SDK");
		}
		else
		{
			UKuroSDKEventType val = (UKuroSDKEventType)5;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
		}
	}

	public virtual void SdkOpenLoginWnd()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!GetProtocolState())
		{
			return;
		}
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "主动打开sdk登录界面", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)1, (string)null);
			if ((int)Info.Instance.PlatformType == 1 && KuroSdkController.Instance.GetIfGlobalSdk())
			{
				UKuroSDKEventType val = (UKuroSDKEventType)0;
				UKuroSDKManager.KuroSDKEvent(ref val, "");
			}
			else
			{
				UKuroSDKEventType val = (UKuroSDKEventType)7;
				UKuroSDKManager.KuroSDKEvent(ref val, "");
			}
		}
	}

	public virtual SdkAgreementLinkData[] GetAgreement()
	{
		List<SdkAgreementLinkData> list = new List<SdkAgreementLinkData>();
		string agreementUrl = UKuroSDKManager.GetAgreementUrl();
		if (!KuroSdkController.Instance.GetIfGlobalSdk())
		{
			if (Platform.Instance.IsAndroidPlatform())
			{
				AndroidSdkAgreementData androidSdkAgreementData = Json.Decode<AndroidSdkAgreementData>(agreementUrl, (JsonSerializerOptions)null);
				if (androidSdkAgreementData?.gameInit != null)
				{
					SdkAgreementLinkData[] gameInit = androidSdkAgreementData.gameInit;
					foreach (SdkAgreementLinkData item in gameInit)
					{
						list.Add(item);
					}
				}
			}
			else if (Platform.Instance.IsWindowsOnlyPlatform())
			{
				SdkAgreementLinkData[] array = Json.Decode<SdkAgreementLinkData[]>(agreementUrl, (JsonSerializerOptions)null);
				if (array != null)
				{
					list.AddRange(array);
				}
			}
			else if (Platform.Instance.IsIOSPlatform() || Platform.Instance.IsMacPlatform())
			{
				string[] array2 = agreementUrl.Split(',');
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Replace("{", "").Replace("}", "").Split(';');
					if (array3.Length >= 2)
					{
						string[] array4 = array3[0].Split('=');
						SdkAgreementLinkData sdkAgreementLinkData = new SdkAgreementLinkData();
						sdkAgreementLinkData.link = array4[1];
						sdkAgreementLinkData.link = sdkAgreementLinkData.link.Trim();
						sdkAgreementLinkData.link = sdkAgreementLinkData.link.Replace("\"", "");
						string[] array5 = array3[1].Split('=');
						sdkAgreementLinkData.title = array5[1];
						sdkAgreementLinkData.title = sdkAgreementLinkData.title.Trim();
						sdkAgreementLinkData.title = sdkAgreementLinkData.title.Replace("\"", "");
						sdkAgreementLinkData.title = sdkAgreementLinkData.title.ToLower();
						sdkAgreementLinkData.title = Uri.UnescapeDataString(sdkAgreementLinkData.title);
						list.Add(sdkAgreementLinkData);
					}
				}
			}
		}
		return list.ToArray();
	}

	public virtual void QueryProduct(string[] productList, string channelId)
	{
		KuroSdkModel.Instance.QueryPromise?.SetResult(true);
	}

	public virtual void ShareByteData(ShareData shareData, TArray<byte> data)
	{
		string text = JsonSerializer.Serialize(shareData);
		UKuroSDKManager.Share(ref data, text);
	}

	public virtual void Share(ShareData shareData, string imagePath)
	{
	}

	public virtual void ShareTexture(ShareData shareData, string texturePath)
	{
	}

	public virtual void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CanUseSdk())
		{
			ISDKPayRole sdkPayRoleInfo = KuroSdkControllerTool.GetSdkPayRoleInfo();
			string paymentInfo2 = KuroSdkControllerTool.GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
			UKuroSDKEventType val = (UKuroSDKEventType)8;
			UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
		}
	}

	public virtual string GetCurrentSelectServerId()
	{
		if (LoginServerModel.Instance.GetLoginServersByClientRegion() == null)
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "没有登录服务器信息", default(ReadOnlySpan<(string, object)>));
			return "0";
		}
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		if (currentLoginServerId == "0")
		{
			Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "海外选服没有服务器", default(ReadOnlySpan<(string, object)>));
		}
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "当前服务器Id", new ReadOnlySpan<(string, object)>(("serverId", (object)currentLoginServerId)));
		return currentLoginServerId;
	}

	public virtual void InitializePostWebView()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		string currentSelectServerId = GetCurrentSelectServerId();
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "serverId", default(ReadOnlySpan<(string, object)>));
		InitializePostWebViewParam initializePostWebViewParam = new InitializePostWebViewParam();
		initializePostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		initializePostWebViewParam.serverId = currentSelectServerId;
		if (Platform.Instance.IsWindowsOnlyPlatform() || Platform.Instance.IsAndroidPlatform())
		{
			initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() };
		}
		else
		{
			initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() + "/" };
		}
		string text = JsonSerializer.Serialize(initializePostWebViewParam);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "初始化公告", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		UKuroSDKEventType val = (UKuroSDKEventType)10;
		UKuroSDKManager.KuroSDKEvent(ref val, text);
	}

	public virtual string? GetSdkOpenUrlWndInfo(string title, string url)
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
		instance.Info((ELogModule)116, (ELogAuthor)28, "SdkJson", new ReadOnlySpan<(string, object)>(in reference));
		return text;
	}

	public virtual void OpenUserCenter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroSDKEventType val = (UKuroSDKEventType)13;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
	}

	public virtual void ShowAgreement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroSDKEventType val = (UKuroSDKEventType)15;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
		KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportOpenPrivacy(null));
	}

	public virtual void KuroOpenPrivacyClauseWnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroSDKEventType val = (UKuroSDKEventType)12;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
		KuroSdkReport.Instance.Report((SdkReportData)(object)new SdkReportOpenPrivacy(null));
	}

	public virtual void ReadProductInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroSDKEventType val = (UKuroSDKEventType)14;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
	}

	public virtual void NotifyLanguage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		UKuroSDKEventType val = (UKuroSDKEventType)16;
		UKuroSDKManager.KuroSDKEvent(ref val, packageLanguage);
		SetFont();
	}

	public virtual void OpenPostWebView()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (LastOpenPostViewTime != 0.0 && Time.Instance.Now - LastOpenPostViewTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenPostViewTime = Time.Instance.Now;
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "打开公告", default(ReadOnlySpan<(string, object)>));
		FunctionModel instance = FunctionModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		string type = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		OpenPostWebViewParam openPostWebViewParam = new OpenPostWebViewParam
		{
			playerId = ((!instance2.GetId().HasValue) ? "0" : instance2.GetId().ToString())
		};
		int? playerLevel = instance.GetPlayerLevel();
		openPostWebViewParam.playerLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		openPostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		openPostWebViewParam.extend = "extend";
		openPostWebViewParam.gameOrientation = "2";
		openPostWebViewParam.type = type;
		string text = JsonSerializer.Serialize(openPostWebViewParam);
		UKuroSDKEventType val = (UKuroSDKEventType)11;
		UKuroSDKManager.KuroSDKEvent(ref val, text);
	}

	public virtual string GetChannelId()
	{
		return "";
	}

	public virtual string GetGameId()
	{
		return "";
	}

	public virtual string GetChannelName()
	{
		return "";
	}

	public virtual string GetAppChannelId()
	{
		return "";
	}

	public virtual string GetDid()
	{
		return "";
	}

	public virtual string GetOaid()
	{
		return "";
	}

	public virtual string GetJyDid()
	{
		return "";
	}

	public virtual string GetAccessToken()
	{
		return "";
	}

	public virtual string GetPackageId()
	{
		return UKuroSDKManager.GetPackageId();
	}

	public virtual bool GetIsQRCodeLogin()
	{
		return UKuroSDKManager.GetSdkIsQRScan();
	}

	public virtual void QRCodeLogin()
	{
		UKuroSDKManager.OpenSdkQRScan();
	}

	public virtual bool GetIsUserCenterEnable()
	{
		return true;
	}

	public virtual void SetFont()
	{
	}

	public virtual bool IsCustomerServiceEnable()
	{
		return true;
	}

	public virtual void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
	}

	public virtual void OpenFeedback()
	{
		IFeedBackData feedBackUrl = BaseConfigController.Instance.GetFeedBackUrl();
		if (feedBackUrl != null)
		{
			string feedBackOpenUrl = GetFeedBackOpenUrl();
			if (!KuroSdkController.Instance.CanUseSdk())
			{
				UKismetSystemLibrary.LaunchURL(feedBackOpenUrl);
			}
			else
			{
				KuroSdkController.Instance.SdkOpenUrlWnd(feedBackUrl.title, feedBackOpenUrl);
			}
		}
	}

	protected virtual string GetFeedBackOpenUrl()
	{
		string url = BaseConfigController.Instance.GetFeedBackUrl().url;
		LoginModel instance = LoginModel.Instance;
		FunctionModel instance2 = FunctionModel.Instance;
		string text = ((!KuroSdkController.Instance.CanUseSdk()) ? "0" : (instance.GetSdkLoginConfig()?.Token ?? "0"));
		string text2 = ((!KuroSdkController.Instance.CanUseSdk()) ? "0" : (instance.GetSdkLoginConfig()?.Uid ?? "0"));
		string text3 = ((instance.GetSdkLoginConfig()?.UserName == null) ? "" : (instance.GetSdkLoginConfig()?.UserName ?? ""));
		return StringUtils.Format(FeedBackSt, new string[8]
		{
			url,
			text,
			instance.GetServerId()?.ToString() ?? "",
			text2,
			text3,
			instance2.GetPlayerName()?.ToString() ?? "",
			FunctionModel.Instance.PlayerId.ToString(),
			LanguageSystem.Instance.PackageAudio
		});
	}

	public virtual void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CanUseSdk())
		{
			if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
			{
				GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
				return;
			}
			LastOpenTime = Time.Instance.Now;
			string sdkOpenUrlWndInfo = GetSdkOpenUrlWndInfo(title, url);
			UKuroSDKEventType val = (UKuroSDKEventType)9;
			UKuroSDKManager.KuroSDKEvent(ref val, sdkOpenUrlWndInfo ?? "");
		}
	}

	public virtual void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier)
	{
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, identifier, "");
	}

	public void KuroSdkLoginBindFunction(Action<FLoginStruct> loginFunction)
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "绑定登录回调", default(ReadOnlySpan<(string, object)>));
		((FMulticastScriptDelegate)UKuroSDKManager.Get().LoginDelegate).Clear();
		UKuroSDKManager.Get().LoginDelegate.Add((Action<FLoginStruct>)((FLoginStruct loginInfo) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "登录成功", default(ReadOnlySpan<(string, object)>));
			if ((UnrealScriptStructProxy)(object)loginInfo != (UnrealScriptStructProxy)null)
			{
				if (loginInfo.LoginCode >= 1)
				{
					HotPatchLogReport.Instance.StartupUserId = loginInfo.Uid;
					HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)2, (string)null);
				}
				loginFunction(loginInfo);
			}
		}));
	}

	public void KuroSdkLoginBindFunction(Action<ILoginInfo> loginFunction)
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "绑定登录回调", default(ReadOnlySpan<(string, object)>));
		UKuroSDKManager val = UKuroSDKManager.Get();
		if (val != null)
		{
			((FMulticastScriptDelegate)val.LoginDelegate).Clear();
		}
		UKuroSDKManager val2 = UKuroSDKManager.Get();
		if (val2 == null)
		{
			return;
		}
		val2.LoginDelegate.Add((Action<FLoginStruct>)((FLoginStruct loginInfo) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "登录成功", default(ReadOnlySpan<(string, object)>));
			if (loginInfo.LoginCode >= 1)
			{
				HotPatchLogReport.Instance.StartupUserId = loginInfo.Uid;
				HotPatchLogReport.Instance.ReportStartupTiming((EStartupTimingStep)2, (string)null);
			}
			loginFunction(new LoginInfo
			{
				LoginCode = loginInfo.LoginCode,
				Uid = loginInfo.Uid,
				UserName = loginInfo.UserName,
				Token = loginInfo.Token
			});
		}));
	}

	public virtual void KuroSdkKickBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().KickDelegate).Clear();
		UKuroSDKManager.Get().KickDelegate.Add((Action)(() =>
		{
			SdkLogout();
			LauncherSdk.Get().ClearCacheLoginData();
		}));
	}

	public virtual void KuroSdkLogoutBindFunction(Action callback)
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().LogoutDelegate).Clear();
		UKuroSDKManager.Get().LogoutDelegate.Add((Action)(() =>
		{
			callback();
			LauncherSdk.Get().ClearCacheLoginData();
		}));
	}

	protected virtual void BindSpecialEvent()
	{
	}

	protected virtual void BindExternalEvent()
	{
	}

	protected void KuroBindExternalAchievementQueryResult()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExternalQueryAchievementsDelegate).Clear();
		UKuroSDKManager.Get().ExternalQueryAchievementsDelegate.Add((Action<bool, TArray<FAchievementStruct>>)((bool success, TArray<FAchievementStruct> achievementList) =>
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "CacheExternalAchievement", new ReadOnlySpan<(string, object)>(("result", (object)success)));
			AchievementMap.Clear();
			if (success && achievementList != null)
			{
				Enumerator<FAchievementStruct> enumerator = achievementList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						FAchievementStruct current = enumerator.Current;
						SdkAchievementContentData sdkAchievementContentData = new SdkAchievementContentData
						{
							AchievementId = current.AchievementId,
							Progress = (int)current.Progress
						};
						if (!string.IsNullOrEmpty(sdkAchievementContentData.AchievementId))
						{
							AchievementMap[sdkAchievementContentData.AchievementId] = sdkAchievementContentData;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}));
	}

	public void KuroBindExternalAchievementWriteResult()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExternalWriteAchievementsDelegate).Clear();
		UKuroSDKManager.Get().ExternalWriteAchievementsDelegate.Add((Action<bool, TArray<string>>)((bool success, TArray<string> resultList) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (resultList == null)
			{
				return;
			}
			Enumerator<string> enumerator = resultList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					_ = enumerator.Current;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}));
	}

	public void QueryExternalAchievement()
	{
		UKuroSDKManager.QueryExternalAchievements();
	}

	public virtual void UnlockSdkTrophy(string id)
	{
	}

	public virtual void RecordEvents(List<SdkEventData> events)
	{
	}

	public virtual void KuroDeepLinkBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().DeepLinkDelegate).Clear();
		UKuroSDKManager.Get().DeepLinkDelegate.Add((Action<string>)((string result) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, " KuroSDKManager.Get()!.DeepLinkDelegate", new ReadOnlySpan<(string, object)>(("deepLink", (object)result)));
		}));
	}

	public virtual void KuroGameWinStateBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().GameStateChangeCallBack).Clear();
		UKuroSDKManager.Get().GameStateChangeCallBack.Add((Action<string>)((string result) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, " KuroGameWinStateBindFunction", new ReadOnlySpan<(string, object)>(("data", (object)result)));
			string? text = ParseGameWindowStateStatus(result);
			bool sdkGetFocusState = false;
			if (text == "0")
			{
				sdkGetFocusState = true;
			}
			KuroSdkModel.Instance.OnSdkFocusChange(sdkGetFocusState);
		}));
	}

	private string? ParseGameWindowStateStatus(string result)
	{
		if (string.IsNullOrWhiteSpace(result))
		{
			return null;
		}
		result = result.Trim();
		if (result.StartsWith('{') || result.StartsWith('['))
		{
			try
			{
				return ParseGameWindowStateStatusJson(result);
			}
			catch (JsonException)
			{
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "GameWindowState JSON解析失败", new ReadOnlySpan<(string, object)>(("result", (object)result)));
				return null;
			}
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

	protected virtual string? ParseGameWindowStateStatusJson(string result)
	{
		return JsonSerializer.Deserialize<GameWindowStateData>(result, new JsonSerializerOptions
		{
			IncludeFields = true
		})?.status;
	}

	private void KuroOnLogBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().LogDelegate).Clear();
		UKuroSDKManager.Get().LogDelegate.Add((Action<string>)((string logResult) =>
		{
			string[] array = logResult.Split(',');
			int num = array.Length;
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					string[] array2 = array[i].Split('=');
					if (array2.Length == 2 && array2[0] == "level")
					{
						switch (int.Parse(array2[1]))
						{
						case 1:
							Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "sdklog", new ReadOnlySpan<(string, object)>(("Info", (object)logResult)));
							break;
						case 2:
							Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "sdklog", new ReadOnlySpan<(string, object)>(("Warn", (object)logResult)));
							break;
						default:
							Log.Instance.Error((ELogModule)116, (ELogAuthor)28, "sdklog", new ReadOnlySpan<(string, object)>(("Error", (object)logResult)));
							break;
						case 0:
							break;
						}
					}
				}
			}
		}));
	}

	public virtual void KuroSdkExitBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExitDelegate).Clear();
		UKuroSDKManager.Get().ExitDelegate.Add((Action)(() =>
		{
			if (GlobalData.World != null)
			{
				KuroApplication.ExitWithReason(false, "KuroSdkExitBindFunction");
			}
		}));
	}

	public virtual void BindProtocolListener()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ProtocolCallBack).Clear();
		UKuroSDKManager.Get().ProtocolCallBack.Add((Action<bool>)((bool _) =>
		{
			CurrentProtocolState = true;
		}));
	}

	public virtual void BindShareResultListener()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ShareResultDelegate).Clear();
		UKuroSDKManager.Get().ShareResultDelegate.Add((Action<int, string, string>)((int code, string platform, string msg) =>
		{
			OnShareResult(code, platform, msg);
		}));
	}

	protected virtual void OnShareResult(int code, string platform, string msg)
	{
	}

	public virtual void KuroSdkQueryProductBindFunction()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().PostProductDelegate).Clear();
		UKuroSDKManager.Get().PostProductDelegate.Add((Action<string>)((string result) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "sdk:查询商品 queryProduct", new ReadOnlySpan<(string, object)>(("result", (object)result)));
			QueryProductSt[] data = OnQueryProduct(result);
			KuroSdkModel.Instance.OnQueryProductInfo(data);
		}));
	}

	protected virtual QueryProductSt[]? OnQueryProduct(string str)
	{
		return null;
	}

	public virtual void GetSharePlatform(Action<SharePlatformSt[]> callback)
	{
		GetSharePlatformCallBackList.Add(callback);
		if (!GetSharePlatformState)
		{
			GetSharePlatformState = true;
			UKuroSDKManager.GetSharePlatform();
		}
	}

	protected virtual void OnGetSharePlatform(string str)
	{
		GetSharePlatformState = false;
	}

	public virtual void KuroSdkPaymentBindFunction(Action<bool, string> paymentFunction)
	{
		if (!KuroSdkController.Instance.CanUseSdk())
		{
			return;
		}
		((FMulticastScriptDelegate)UKuroSDKManager.Get().PaymentDelegate).Clear();
		UKuroSDKManager.Get().PaymentDelegate.Add((Action<FPaymentStruct, string>)((FPaymentStruct payment, string str) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and I4
			OnPaymentCallBack(payment, str, paymentFunction);
			if ((int)payment.PaymentType == 1)
			{
				SuccessSdkPayEvent logData = new SuccessSdkPayEvent
				{
					s_sdk_pay_order = KuroSdkModel.Instance.CurrentPayingOrderId
				};
				LogReportController.Instance.LogReport(logData);
			}
			else
			{
				FailSdkPayEvent logData2 = new FailSdkPayEvent
				{
					s_sdk_pay_order = KuroSdkModel.Instance.CurrentPayingOrderId,
					s_reason = (((int)payment.PaymentType == 3) ? "cancel" : "fail")
				};
				LogReportController.Instance.LogReport(logData2);
			}
			KuroSdkReport.Instance.OnSdkPay();
		}));
	}

	protected virtual void OnPaymentCallBack(FPaymentStruct payment, string strResult, Action<bool, string> paymentFunction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		paymentFunction((int)payment.PaymentType == 1, strResult);
	}

	public virtual void KuroSdkBindRedPointFunction(Action<int> callBack)
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			((FMulticastScriptDelegate)UKuroSDKManager.Get().PostRedPointDelegate).Clear();
			UKuroSDKManager.Get().PostRedPointDelegate.Add((Action<byte>)((byte result) =>
			{
				callBack(result);
			}));
		}
	}

	public virtual string GetDeviceDid()
	{
		return CurrentDid;
	}

	public virtual void ResetCustomServerRedDot()
	{
		CurrentCustomerShowState = false;
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public virtual bool GetProtocolState()
	{
		if (CurrentProtocolState)
		{
			return true;
		}
		if (UKuroSDKManager.GetIsAgreeProtocol())
		{
			return true;
		}
		return false;
	}

	public virtual void SetCustomerServiceShowState(bool state)
	{
		CurrentCustomerShowState = state;
	}

	public virtual bool GetCustomerServiceShowState()
	{
		return CurrentCustomerShowState;
	}

	public virtual bool CheckPhotoPermission()
	{
		return UKuroSDKManager.CheckPhotoPermission();
	}

	public virtual void RequestPhotoPermission(Action<bool> callBack)
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().RequestPhotoPermissionDelegate).Clear();
		UKuroSDKManager.Get().RequestPhotoPermissionDelegate.Add(callBack);
		UKuroSDKManager.RequestPhotoPermission();
	}

	public virtual void OpenReview(int reviewId)
	{
		bool flag = CheckIfCanReview();
		if (flag)
		{
			UKuroSDKManager.RequestReviewApp("");
			ReportReview(reviewId);
			SaveCurrentReviewTime();
			return;
		}
		double[] item = LocalStorage.GetGlobal<double[]>(ELocalStorageGlobalKey.OpenReviewTimeList) ?? Array.Empty<double>();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("state", flag);
		buffer[1] = ("reviewTimeList", item);
		instance.Info((ELogModule)116, (ELogAuthor)28, "OpenReview Fail", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected virtual void ReportReview(int id)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (Info.Instance.IsMobilePlatform() && ((int)Info.Instance.PlatformType != 2 || KuroSdkController.Instance.GetIfGlobalSdk()) && (int)Info.Instance.PlatformType != 10)
		{
			SdkStartReview sdkStartReview = new SdkStartReview();
			sdkStartReview.s_channel = (((int)Info.Instance.PlatformType == 1) ? "iOS" : "GP");
			sdkStartReview.i_id = id;
			LogReportController.Instance.LogReport(sdkStartReview);
		}
	}

	protected virtual int CurrentPlatformYearReviewTime()
	{
		return 0;
	}

	protected virtual void SaveCurrentReviewTime()
	{
		double[]? collection = LocalStorage.GetGlobal<double[]>(ELocalStorageGlobalKey.OpenReviewTimeList) ?? Array.Empty<double>();
		double serverTime = TimeUtil.Instance.GetServerTime();
		int num = CurrentPlatformYearReviewTime();
		List<double> list = new List<double>(collection);
		if (list.Count < num)
		{
			list.Add(serverTime);
		}
		else
		{
			list.RemoveAt(0);
			list.Add(serverTime);
		}
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.OpenReviewTimeList, list.ToArray());
	}

	protected virtual bool CheckIfCanReview()
	{
		double[] array = LocalStorage.GetGlobal<double[]>(ELocalStorageGlobalKey.OpenReviewTimeList) ?? Array.Empty<double>();
		double serverTime = TimeUtil.Instance.GetServerTime();
		int num = CurrentPlatformYearReviewTime();
		bool result = false;
		if (array.Length < num)
		{
			result = true;
		}
		else
		{
			double num2 = array[0];
			if (serverTime - num2 >= 31536000.0)
			{
				result = true;
			}
		}
		return result;
	}

	public virtual void SetCursor(string path)
	{
		UKuroSDKManager.SetCursor(path);
	}

	public virtual void SetGamePadMode(bool ifGamePad)
	{
		UKuroSDKManager.SetGamePadMode(ifGamePad);
	}

	public virtual void BindWebViewCloseDelegate(Action callBack)
	{
		UKuroSDKManager val = UKuroSDKManager.Get();
		if (val != null)
		{
			((FMulticastScriptDelegate)val.WebViewCloseDelegate).Clear();
		}
		UKuroSDKManager val2 = UKuroSDKManager.Get();
		if (val2 != null)
		{
			val2.WebViewCloseDelegate.Add(callBack);
		}
	}

	protected virtual string GetRoleId()
	{
		if (PlayerInfoModel.Instance.GetId().HasValue && PlayerInfoModel.Instance.GetId() != 0)
		{
			return PlayerInfoModel.Instance.GetId().ToString();
		}
		if (LoginModel.Instance.GetCreatePlayerId() != 0)
		{
			return LoginModel.Instance.GetCreatePlayerId().ToString();
		}
		return "";
	}

	protected virtual string GetCustomServerRoleId()
	{
		return StringUtils.Format("{0}", new string[1] { GetRoleId() });
	}

	protected virtual string GetCustomServerExtendsInfo()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		OpenCustomerServiceExtendsInfo openCustomerServiceExtendsInfo = new OpenCustomerServiceExtendsInfo();
		OpenCustomerServiceExtendsInfoData openCustomerServiceExtendsInfoData = new OpenCustomerServiceExtendsInfoData();
		openCustomerServiceExtendsInfoData.key = "version";
		openCustomerServiceExtendsInfoData.label = "version";
		openCustomerServiceExtendsInfoData.value = BaseConfigController.Instance.GetPatchVersion() + "_" + BaseConfigController.Instance.GetP4Version();
		string text = LauncherDeviceTierLib.TierToLabel(LauncherDeviceTierLib.GetActiveTier());
		if (!string.IsNullOrEmpty(text))
		{
			openCustomerServiceExtendsInfoData.value = openCustomerServiceExtendsInfoData.value + "_" + text;
		}
		OpenCustomerServiceExtendsInfoData openCustomerServiceExtendsInfoData2 = new OpenCustomerServiceExtendsInfoData();
		openCustomerServiceExtendsInfoData2.key = "custom_info";
		openCustomerServiceExtendsInfoData2.label = "custom_info";
		openCustomerServiceExtendsInfoData2.value = GetCustomServerCustomInfo();
		openCustomerServiceExtendsInfo.data = new OpenCustomerServiceExtendsInfoData[3]
		{
			openCustomerServiceExtendsInfoData,
			openCustomerServiceExtendsInfoData2,
			GetCustomServerDeviceInfo()
		};
		return Json.Stringify((object)openCustomerServiceExtendsInfo, (JsonSerializerOptions)null) ?? "";
	}

	protected virtual OpenCustomerServiceExtendsInfoData GetCustomServerDeviceInfo()
	{
		Dictionary<string, string> customerServiceDeviceInfo = HotPatchLogReport.GetCustomerServiceDeviceInfo();
		return new OpenCustomerServiceExtendsInfoData
		{
			key = "deviceinfo",
			label = "deviceinfo",
			value = $"device_os: {customerServiceDeviceInfo["device_os"]}; device_info: {customerServiceDeviceInfo["device_info"]}; cpu_info: {customerServiceDeviceInfo["cpu_info"]}"
		};
	}

	protected virtual string GetCustomServerCustomInfo()
	{
		OpenCustomerServiceCustomInfo openCustomerServiceCustomInfo = new OpenCustomerServiceCustomInfo
		{
			custom_info = "customer_info/",
			login_info = UKuroStaticLibrary.Base64Encode(PublicUtil.Instance.GetPublicInfo())
		};
		string overridePackageId = PublicUtil.Instance.OverridePackageId;
		openCustomerServiceCustomInfo.packageId = ((!string.IsNullOrEmpty(overridePackageId)) ? overridePackageId : (KuroSdkController.Instance.GetPackageId() ?? ""));
		openCustomerServiceCustomInfo.channelId = KuroSdkController.Instance.GetChannelId();
		openCustomerServiceCustomInfo.platform = KuroSdkModel.Instance.GetPlatformStr();
		openCustomerServiceCustomInfo.lang = LanguageSystem.Instance.PackageLanguage;
		openCustomerServiceCustomInfo.entryType = "game";
		openCustomerServiceCustomInfo.svr_area = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		openCustomerServiceCustomInfo.version = BaseConfigController.Instance.GetP4Version();
		return Json.Stringify((object)openCustomerServiceCustomInfo, (JsonSerializerOptions)null) ?? "";
	}

	public virtual void OpenExternalUrl(string url)
	{
		UKismetSystemLibrary.LaunchURL(url);
	}

	public virtual void CloseWebView(string identifier)
	{
		UKuroSDKManager.CloseWebView(identifier);
	}

	public virtual string GetThirdUserId()
	{
		return "";
	}

	public virtual string GetOnlineId()
	{
		return "";
	}

	public virtual void OpenProfileCard(string uid)
	{
	}

	[AsyncStateMachine(typeof(_003CGetSdkBlockingUser_003Ed__122))]
	public virtual UniTask<Dictionary<string, bool>> GetSdkBlockingUser()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSdkBlockingUser_003Ed__122 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<string, bool>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSdkBlockingUser_003Ed__122>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void SetPlayOnly(bool state)
	{
		PlayOnlyState = state;
	}

	public virtual bool NeedCheckPlayOnly()
	{
		return false;
	}

	public virtual bool PlayOnly()
	{
		if (NeedCheckPlayOnly())
		{
			return PlayOnlyState;
		}
		return false;
	}

	public virtual bool GetSdkFriendOnlyState()
	{
		return false;
	}

	public virtual void SaveSdkFriendOnlyState(bool state)
	{
	}

	public virtual bool SupportSwitchFriendShowType()
	{
		return false;
	}

	public virtual bool NeedShowThirdPartyId()
	{
		return false;
	}

	public virtual string CreatePlayerSession(string id)
	{
		return "-1";
	}

	public virtual void SetMultiPlayerActivity(int currentPlayerCount, int maxPlayerCount, string playerSession, EXboxMultiplayerActivityJoinRestriction restriction)
	{
	}

	public virtual bool CheckPrivilege(ESdkPrivilege privilege)
	{
		return true;
	}

	public virtual bool ResolvePrivilege(ESdkPrivilege privilege)
	{
		return true;
	}

	public virtual string GetSessionId(string playerSession)
	{
		return "-1";
	}

	public virtual bool SupportSwitchFriendSearchByThirdPartyId()
	{
		return false;
	}

	public virtual void LeaveMultiPlayerActivity()
	{
	}

	public virtual void JoinSessionBindFunction(Action<string, string> callback)
	{
	}

	public virtual void UpdateRecentPlayer(string[] ids)
	{
	}

	public virtual bool CheckIfSingleServerAfterSelect()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CSaveSingleServerRegion_003Ed__141))]
	public virtual UniTask<bool> SaveSingleServerRegion(int loginType, string region, string userId, string userName, string token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveSingleServerRegion_003Ed__141 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveSingleServerRegion_003Ed__141>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetOnlyRegionInfo_003Ed__142))]
	public virtual UniTask<string> GetOnlyRegionInfo(ILoginInfo result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOnlyRegionInfo_003Ed__142 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOnlyRegionInfo_003Ed__142>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void CheckPermission(string id, ESdkPermission permission, Action<bool> callback)
	{
		callback(obj: true);
	}

	public virtual string GetExternalToken()
	{
		return "";
	}

	[AsyncStateMachine(typeof(_003CGetExternalCollectionId_003Ed__145))]
	public virtual UniTask<string> GetExternalCollectionId()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetExternalCollectionId_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetExternalCollectionId_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void OnClear()
	{
	}

	public virtual void RecoverSdkData()
	{
	}
}
