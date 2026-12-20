using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PlatformXSXGlobal : PlatformSdkBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetExternalCollectionId_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter<string> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				}
				UniTaskCompletionSource<string> utcs = new UniTaskCompletionSource<string>();
				Action<string> callback = null;
				callback = (string Result) =>
				{
					DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
					XSXGetCollectionsIdSt xSXGetCollectionsIdSt = Json.Parse<XSXGetCollectionsIdSt>(Result, (JsonSerializerOptions)null);
					utcs.TrySetResult(xSXGetCollectionsIdSt?.result?.collectionsId ?? "");
				};
				FPluginCallback val2 = DelegateUtils.ToManualReleaseDelegate<FPluginCallback>((Delegate)callback);
				if (UKuroSDKManager.CallPluginAsync(Json.Stringify((object)new XSXGetCollectionsIdParamSt(), (JsonSerializerOptions)null) ?? "", ref val2))
				{
					val = utcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CGetExternalCollectionId_003Ed__79>(ref val, ref this);
						return;
					}
					goto IL_00f0;
				}
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "GetExternalCollectionId CallPluginAsync failed", default(ReadOnlySpan<(string, object)>));
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
				result = "";
				goto end_IL_0007;
				IL_00f0:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CGetOnlyRegionInfo_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public ILoginInfo result;

		private string _003Ccontent_003E5__2;

		private Dictionary<string, string> _003Cheaders_003E5__3;

		private int _003Cattempt_003E5__4;

		private long _003CgarUrlVersion_003E5__5;

		private string _003Curl_003E5__6;

		private Awaiter<HttpResponseData> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string text;
			try
			{
				if (num != 0)
				{
					_003Ccontent_003E5__2 = Json.Stringify((object)new XboxGetRegionData
					{
						LoginType = result.LoginCode,
						UserId = result.Uid,
						UserName = result.UserName,
						Token = result.Token
					}, (JsonSerializerOptions)null);
					_003Cheaders_003E5__3 = new Dictionary<string, string> { ["Content-Type"] = "application/json" };
					_003Cattempt_003E5__4 = 0;
					goto IL_02fb;
				}
				Awaiter<HttpResponseData> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0186;
				IL_0186:
				HttpResponseData val2 = val.GetResult();
				bool flag = val2.Success && val2.Code == 200;
				BaseConfigController.Instance.SetGARRequestResult(flag, _003CgarUrlVersion_003E5__5);
				Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetOnlyRegionInfo", new ReadOnlySpan<(string, object)>(("data", (object)val2.Data)));
				if (!flag)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("url", _003Curl_003E5__6);
					buffer[1] = ("code", val2.Code);
					buffer[2] = ("attempt", _003Cattempt_003E5__4 + 1);
					buffer[3] = ("willRetry", _003Cattempt_003E5__4 + 1 < 2);
					instance.Warn((ELogModule)116, (ELogAuthor)28, "GetOnlyRegionInfo请求失败", (ReadOnlySpan<(string, object)>)buffer);
					_003Cattempt_003E5__4++;
					goto IL_02fb;
				}
				XboxRegionInfo xboxRegionInfo = Json.Parse<XboxRegionInfo>(val2.Data, (JsonSerializerOptions)null);
				if (xboxRegionInfo == null || xboxRegionInfo.Code != 0 || xboxRegionInfo.SdkLoginCode != 0)
				{
					text = "-1";
				}
				else
				{
					LoginServerModel.Instance.SetOnlyRegion(xboxRegionInfo.Region);
					text = xboxRegionInfo.Region;
				}
				goto end_IL_0007;
				IL_02fb:
				if (_003Cattempt_003E5__4 < 2)
				{
					_003CgarUrlVersion_003E5__5 = BaseConfigController.Instance.GarUrlVersion;
					_003Curl_003E5__6 = PublicUtil.Instance.GetXboxRegionUrl();
					Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetOnlyRegionInfo", new ReadOnlySpan<(string, object)>(("url", (object)_003Curl_003E5__6)));
					if (!string.IsNullOrEmpty(_003Curl_003E5__6))
					{
						UniTaskCompletionSource<HttpResponseData> responsePromise = new UniTaskCompletionSource<HttpResponseData>();
						Http.Post(_003Curl_003E5__6, _003Ccontent_003E5__2, _003Cheaders_003E5__3, (Action<bool, int, string>)((bool success, int code, string data) =>
						{
							//IL_0009: Unknown result type (might be due to invalid IL or missing references)
							//IL_0013: Expected Obj, but got Unknown
							responsePromise.TrySetResult(new HttpResponseData(success, code, data));
						}));
						val = responsePromise.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HttpResponseData>, _003CGetOnlyRegionInfo_003Ed__70>(ref val, ref this);
							return;
						}
						goto IL_0186;
					}
					text = "-1";
				}
				else
				{
					text = "-1";
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontent_003E5__2 = null;
				_003Cheaders_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontent_003E5__2 = null;
			_003Cheaders_003E5__3 = null;
			_003C_003Et__builder.SetResult(text);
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
	private struct _003CSaveSingleServerRegion_003Ed__71 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string region;

		public int loginType;

		public string userId;

		public string userName;

		public string token;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				}
				if (num != 1)
				{
					string region = this.region;
					UniTaskCompletionSource<bool> resultPromise = new UniTaskCompletionSource<bool>();
					long garUrlVersion = BaseConfigController.Instance.GarUrlVersion;
					string text = PublicUtil.Instance.SetXboxRegionUrl();
					Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SaveSingleServerRegion", new ReadOnlySpan<(string, object)>(("url", (object)text)));
					if (string.IsNullOrEmpty(text))
					{
						resultPromise.TrySetResult(false);
						val = resultPromise.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSaveSingleServerRegion_003Ed__71>(ref val, ref this);
							return;
						}
						goto IL_00e8;
					}
					Http.Post(text, Json.Stringify((object)new XboxSetRegionData
					{
						LoginType = loginType,
						Region = region,
						UserId = userId,
						UserName = userName,
						Token = token
					}, (JsonSerializerOptions)null), new Dictionary<string, string> { ["Content-Type"] = "application/json" }, (Action<bool, int, string>)((bool success, int code, string data) =>
					{
						BaseConfigController.Instance.SetGARRequestResult(success && code == 200, garUrlVersion);
						Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SaveSingleServerRegion", new ReadOnlySpan<(string, object)>(("data", (object)data)));
						if (success && code == 200)
						{
							SetXboxRegionInfo setXboxRegionInfo = Json.Parse<SetXboxRegionInfo>(data, (JsonSerializerOptions)null);
							if (setXboxRegionInfo == null || setXboxRegionInfo.Code != 0 || setXboxRegionInfo.SdkLoginCode != 0)
							{
								resultPromise.TrySetResult(false);
							}
							else
							{
								LoginServerModel.Instance.SetOnlyRegion(region);
								resultPromise.TrySetResult(true);
							}
						}
						else
						{
							resultPromise.TrySetResult(false);
						}
					}));
					val = resultPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSaveSingleServerRegion_003Ed__71>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				goto end_IL_0007;
				IL_00e8:
				result = val.GetResult();
				end_IL_0007:;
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

	private const int WEBVIEWCD = 5000;

	private long CurrentUserHandle;

	private FOnXboxAchievementsReceived? QueryExternalAchievementDelegate;

	private FOnXboxInviteReceivedDynamic? XboxGameInviteDelegate;

	private FOnXboxPermissionCheckResult? CheckPermissionDelegate;

	private readonly Dictionary<int, bool> PrivilegeCacheMap = new Dictionary<int, bool>();

	private readonly Dictionary<string, bool> BlockMap = new Dictionary<string, bool>();

	private string XboxToken = "";

	private readonly Dictionary<string, List<XboxPermissionCheckResultSt>> UserPermissionMap = new Dictionary<string, List<XboxPermissionCheckResultSt>>();

	private readonly Dictionary<string, Action<bool>> PermissionCallBackMap = new Dictionary<string, Action<bool>>();

	public readonly Action<string> OnAnnounceInitCallBack = (string result) =>
	{
	};

	private Action<string, string>? JoinSessionCallback;

	private XboxPendingJoinSessionInfo? PendingJoinSessionInfo;

	protected override void OnInit()
	{
		CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
		FCrashSightProxy.SetCustomData("SdkDeviceId", CurrentDid);
		FCrashSightProxy.SetCustomData("SdkChannelId", GetChannelId());
	}

	protected override void BindSpecialEvent()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceInitDelegate).Clear();
		UKuroSDKManager.Get().AnnounceInitDelegate.Add(OnAnnounceInitCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceRedPointDelegate).Clear();
		UKuroSDKManager.Get().AnnounceRedPointDelegate.Add((Action<string>)AnnounceRedPointCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().CustomerServiceResultDelegate).Clear();
		UKuroSDKManager.Get().CustomerServiceResultDelegate.Add((Action<string>)CustomerServiceResultCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().OnLoginDelegate).Clear();
		UKuroSDKManager.Get().OnLoginDelegate.Add((Action<string>)OnLoginCallBack);
		XboxGameInviteDelegate = DelegateUtils.ToManualReleaseDelegate<FOnXboxInviteReceivedDynamic>((Delegate)new Action<FXboxInviteInfo>(OnXboxGameInvite));
		bool flag = UKuroStaticXSXLibrary.RegisterForXboxGameInviteEventWithCallback(XboxGameInviteDelegate);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "RegisterForXboxGameInviteEventWithCallback", new ReadOnlySpan<(string, object)>(("result", (object)flag)));
		QueryExternalAchievementDelegate = DelegateUtils.ToManualReleaseDelegate<FOnXboxAchievementsReceived>((Delegate)new _003C_003EA_007B00000018_007D<bool, TArray<FXboxAchievementInfo>>(OnQueryExternalAchievement));
		UKuroStaticXSXLibrary.RegisterXboxAchievementsCallback(QueryExternalAchievementDelegate);
		CheckPermissionDelegate = DelegateUtils.ToManualReleaseDelegate<FOnXboxPermissionCheckResult>((Delegate)new Action<FXboxPermissionCheckResult>(OnCheckPermission));
		InitXboxToken();
		QueryExternalAchievement();
		CacheBlockList();
	}

	public void AnnounceRedPointCallBack(string result)
	{
		XSXSdkRedPointContentSt xSXSdkRedPointContentSt = Json.Parse<XSXSdkRedPointContentSt>(Json.Parse<XSXSdkRedPointSt>(result, (JsonSerializerOptions)null).data, (JsonSerializerOptions)null);
		KuroSdkController.Instance.SetPostWebViewRedPointState(xSXSdkRedPointContentSt.showRed);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	}

	public void OnLoginCallBack(string result)
	{
		QueryExternalAchievement();
	}

	public void CustomerServiceResultCallBack(string result)
	{
		XSXSdkCustomerServiceSt xSXSdkCustomerServiceSt = Json.Parse<XSXSdkCustomerServiceSt>(result, (JsonSerializerOptions)null);
		XSXSdkCustomerServiceContentSt xSXSdkCustomerServiceContentSt = Json.Parse<XSXSdkCustomerServiceContentSt>(xSXSdkCustomerServiceSt.data, (JsonSerializerOptions)null);
		if (xSXSdkCustomerServiceSt != null)
		{
			CurrentCustomerShowState = xSXSdkCustomerServiceContentSt.isreddot > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier)
	{
		bool titlebar = false;
		if (transparent)
		{
			titlebar = true;
		}
		OpenWebViewParamWindows value = new OpenWebViewParamWindows
		{
			title = title,
			url = url,
			transparent = transparent,
			titlebar = titlebar,
			innerbrowser = true,
			webAccelerated = webAccelerated,
			identifier = identifier
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		Log instance = Log.Instance;
		(string, object) reference = ("sdkJson", text ?? "");
		instance.Info((ELogModule)116, (ELogAuthor)28, "OpenWebView", new ReadOnlySpan<(string, object)>(in reference));
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, identifier, text);
	}

	public override string? GetSdkOpenUrlWndInfo(string title, string url)
	{
		OpenSdkUrlWndParamWindows value = new OpenSdkUrlWndParamWindows
		{
			title = title,
			url = url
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

	public override void SdkExit()
	{
		KuroApplication.ExitWithReason(false, "SdkExit");
	}

	public override void InitializePostWebView()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		string currentSelectServerId = GetCurrentSelectServerId();
		InitializePostWebViewParam initializePostWebViewParam = new InitializePostWebViewParam();
		initializePostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() + "/" };
		initializePostWebViewParam.serverId = currentSelectServerId;
		string text = Json.Stringify((object)initializePostWebViewParam, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "初始化公告", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		UKuroSDKEventType val = (UKuroSDKEventType)10;
		UKuroSDKManager.KuroSDKEvent(ref val, text);
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CanUseSdk())
		{
			ISDKPayRole sdkPayRoleInfo = KuroSdkControllerTool.GetSdkPayRoleInfo();
			string paymentInfo2 = GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
			UKuroSDKEventType val = (UKuroSDKEventType)8;
			UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
		}
	}

	private string GetPaymentInfo(ISDKPayment payment, ISDKPayRole roleInfo)
	{
		return JsonSerializer.Serialize(new PayInfoXSXGlobal
		{
			goodsId = payment.product_id.ToString()
		}, KuroSdkJsonOptions.Unescaped);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(new OpenCustomerServiceParamWindows
		{
			islogin = instance.IsSdkLoggedIn(),
			from = fromType,
			roleId = GetCustomServerRoleId(),
			extendsInfo = GetCustomServerExtendsInfo()
		}, KuroSdkJsonOptions.Unescaped));
	}

	public override void SdkCreateRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报创建新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string createRoleInfo = GetCreateRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)3;
			UKuroSDKManager.KuroSDKEvent(ref val, createRoleInfo);
		}
	}

	public override void SdkSelectRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报选择角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)2;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	public override void SdkLevelUpRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报角色升级", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)4;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	private string GetCreateRoleInfo()
	{
		LoginModel instance = LoginModel.Instance;
		RoleInfoWindows value = new RoleInfoWindows
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			serverId = (instance.GetServerId() ?? ""),
			serverName = (instance.GetServerName() ?? ""),
			roleLevel = "1",
			vipLevel = "0",
			partyName = " ",
			roleCreateTime = ((instance.GetCreatePlayerTime() != 0.0) ? instance.GetCreatePlayerTime().ToString() : ""),
			setBalanceLevelOne = "0",
			setBalanceLevelTwo = "0",
			setSumPay = "0"
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(value, options);
	}

	private string GetRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		RoleInfoWindows roleInfoWindows = new RoleInfoWindows
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			serverId = (instance2.GetServerId() ?? ""),
			serverName = (instance2.GetServerName() ?? "")
		};
		int? playerLevel = instance.GetPlayerLevel();
		roleInfoWindows.roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		roleInfoWindows.vipLevel = "0";
		roleInfoWindows.partyName = " ";
		roleInfoWindows.roleCreateTime = "";
		roleInfoWindows.setBalanceLevelOne = instance.GetPlayerCashCoin();
		roleInfoWindows.setBalanceLevelTwo = "0";
		roleInfoWindows.setSumPay = "0";
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(roleInfoWindows, options);
	}

	public override void OpenUserCenter()
	{
		UKuroSDKManager.BindAccount();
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
		UKuroSDKManager.QueryProductInfo(Json.Stringify((object)new QueryProductInfoParamWindows
		{
			goodsIds = text,
			payChannel = channelId
		}, (JsonSerializerOptions)null) ?? "");
	}

	protected override QueryProductSt[]? OnQueryProduct(string str)
	{
		XSXSdkQueryProductSt xSXSdkQueryProductSt = Json.Parse<XSXSdkQueryProductSt>(str, (JsonSerializerOptions)null);
		List<QueryProductSt> list = new List<QueryProductSt>();
		if (xSXSdkQueryProductSt?.data != null)
		{
			XSXSdkProductContentSt[] data = xSXSdkQueryProductSt.data;
			foreach (XSXSdkProductContentSt xSXSdkProductContentSt in data)
			{
				QueryProductSt queryProductSt = new QueryProductSt();
				queryProductSt.ChannelGoodId = xSXSdkProductContentSt.channelGoodsId;
				queryProductSt.Currency = xSXSdkProductContentSt.currency;
				queryProductSt.CurrencyCode = xSXSdkProductContentSt.currencyCode;
				queryProductSt.GoodId = xSXSdkProductContentSt.goodsId;
				queryProductSt.Name = xSXSdkProductContentSt.name;
				queryProductSt.Price = xSXSdkProductContentSt.price;
				list.Add(queryProductSt);
			}
		}
		return list.ToArray();
	}

	public override void SetFont()
	{
		SetFontParamWindows setFontParamWindows = new SetFontParamWindows();
		string currentFontName = KuroSdkModel.Instance.GetCurrentFontName();
		setFontParamWindows.name = currentFontName;
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		deviceFontAsset = ((!Info.Instance.IsWinGDKPlatform()) ? (UBlueprintPathsLibrary.RootDir() + "Client/Binaries/XSX/ThirdParty/KrXsxSdk_Global/" + deviceFontAsset) : (UBlueprintPathsLibrary.RootDir() + "Client/Binaries/WinGDK/ThirdParty/KrXboxPcSdk_Global/" + deviceFontAsset));
		setFontParamWindows.path = deviceFontAsset;
		string text = JsonSerializer.Serialize(setFontParamWindows, options);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("data", (object)text)));
		UKuroSDKManager.SetFont(text);
	}

	public override string GetChannelId()
	{
		return UKuroSDKManager.GetSdkParams("channel_id");
	}

	public override string GetChannelName()
	{
		return UKuroSDKManager.GetSdkParams("channel_name");
	}

	public override string GetGameId()
	{
		return UKuroSDKManager.GetSdkParams("project_id");
	}

	public override string GetDid()
	{
		return UKuroSDKManager.GetSdkParams("did");
	}

	public override string GetAccessToken()
	{
		return UKuroSDKManager.GetSdkParams("token");
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenTime = Time.Instance.Now;
		OpenWebView(title, url, isLandscape, transparent, webAccelerated, "");
	}

	public override bool GetProtocolState()
	{
		return true;
	}

	protected override void OnPaymentCallBack(FPaymentStruct payment, string strResult, Action<bool, string> paymentFunction)
	{
		XSXPaymentSt xSXPaymentSt = Json.Parse<XSXPaymentSt>(strResult, (JsonSerializerOptions)null);
		bool arg = false;
		if (xSXPaymentSt != null && xSXPaymentSt.error == 0)
		{
			arg = true;
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "OnPaymentCallBack Windows Success", default(ReadOnlySpan<(string, object)>));
		}
		paymentFunction(arg, strResult);
	}

	private long GetCurrentUserHandle()
	{
		if (CurrentUserHandle != 0L)
		{
			return CurrentUserHandle;
		}
		long num = 0L;
		UKuroStaticXSXLibrary.GetXboxDefaultUserHandle(ref num);
		CurrentUserHandle = num;
		return num;
	}

	public override string GetThirdUserId()
	{
		return UKuroStaticXSXLibrary.GetXboxUserId(GetCurrentUserHandle()).UserId.ToString();
	}

	public override string GetOnlineId()
	{
		return UKuroStaticXSXLibrary.GetXboxGamertagForDisplay(GetCurrentUserHandle(), (EXboxGamertagComponent)3).Gamertag;
	}

	public override void OpenProfileCard(string xuid)
	{
		UKuroStaticXSXLibrary.ShowXboxPlayerProfileCard(GetCurrentUserHandle(), long.Parse(xuid));
	}

	private void CacheBlockList()
	{
		Action<FXboxAvoidListResult> callback = null;
		callback = (FXboxAvoidListResult result) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "CacheBlockList", new ReadOnlySpan<(string, object)>(("result", (object)result)));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
			int num = result.Xuids.Num();
			for (int i = 0; i < num; i++)
			{
				long num2 = result.Xuids.Get(i);
				BlockMap.TryAdd(num2.ToString(), value: true);
			}
		};
		FOnXboxAvoidListResult val = DelegateUtils.ToManualReleaseDelegate<FOnXboxAvoidListResult>((Delegate)callback);
		UKuroStaticXSXLibrary.GetXboxAvoidListAsync(GetCurrentUserHandle(), val);
	}

	public override UniTask<Dictionary<string, bool>> GetSdkBlockingUser()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<Dictionary<string, bool>>(BlockMap);
	}

	public override bool NeedCheckPlayOnly()
	{
		return true;
	}

	public override bool GetSdkFriendOnlyState()
	{
		return LauncherStorageLib.Instance.GetGlobal<bool>((ELauncherStorageGlobalKey)7, false);
	}

	public override void SaveSdkFriendOnlyState(bool state)
	{
		LauncherStorageLib.Instance.SetGlobal<bool>((ELauncherStorageGlobalKey)7, state);
	}

	public override bool SupportSwitchFriendShowType()
	{
		return true;
	}

	public override bool NeedShowThirdPartyId()
	{
		return true;
	}

	public override string CreatePlayerSession(string id)
	{
		return id;
	}

	public override string GetSessionId(string playerSession)
	{
		return playerSession;
	}

	public override void SetMultiPlayerActivity(int currentPlayerCount, int maxPlayerCount, string playerSession, EXboxMultiplayerActivityJoinRestriction restriction)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		string text2 = "";
		if ((int)restriction != 1)
		{
			text = playerSession;
			text2 = "WutheringWaves" + playerSession;
		}
		string thirdUserId = GetThirdUserId();
		Action<bool> setMpCb = null;
		setMpCb = (bool bSuccess) =>
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "CreateXboxMultiplayerActivityAsync", new ReadOnlySpan<(string, object)>(("bSuccess", (object)bSuccess)));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)setMpCb);
		};
		FOnXboxCallResult val = DelegateUtils.ToManualReleaseDelegate<FOnXboxCallResult>((Delegate)setMpCb);
		UKuroStaticXSXLibrary.SetXboxMultiplayerActivityAsync(GetCurrentUserHandle(), long.Parse(thirdUserId), text, maxPlayerCount, currentPlayerCount, text2, restriction, true, val);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("currentPlayerCount", currentPlayerCount);
		buffer[1] = ("maxPlayerCount", maxPlayerCount);
		buffer[2] = ("playerSession", playerSession);
		buffer[3] = ("restriction", restriction);
		instance.Info((ELogModule)116, (ELogAuthor)28, "SetMultiPlayerActivity", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void GetMultiPlayerActivityInfo()
	{
		long currentUserHandle = GetCurrentUserHandle();
		string thirdUserId = GetThirdUserId();
		string text = "";
		int num = 0;
		int num2 = 0;
		string text2 = "";
		bool xboxMultiplayerActivity = UKuroStaticXSXLibrary.GetXboxMultiplayerActivity(currentUserHandle, long.Parse(thirdUserId), ref text, ref num, ref num2, ref text2);
		string item = text;
		int num3 = num;
		int num4 = num2;
		string item2 = text2;
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetXboxMultiplayerActivityInfo", new ReadOnlySpan<(string, object)>(("connectionString", (object)item)));
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetXboxMultiplayerActivityInfo", new ReadOnlySpan<(string, object)>(("maxPlayers", (object)num3)));
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetXboxMultiplayerActivityInfo", new ReadOnlySpan<(string, object)>(("currentPlayers", (object)num4)));
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetXboxMultiplayerActivityInfo", new ReadOnlySpan<(string, object)>(("groupId", (object)item2)));
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "GetXboxMultiplayerActivityInfo", new ReadOnlySpan<(string, object)>(("result", (object)xboxMultiplayerActivity)));
	}

	public override void LeaveMultiPlayerActivity()
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "LeaveMultiPlayerActivity", default(ReadOnlySpan<(string, object)>));
		Action<bool> deleteMpCb = null;
		deleteMpCb = (bool bSuccess) =>
		{
			OnDeleteMultiPlayerActivityAsyncComplete(bSuccess);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)deleteMpCb);
		};
		FOnXboxCallResult val = DelegateUtils.ToManualReleaseDelegate<FOnXboxCallResult>((Delegate)deleteMpCb);
		UKuroStaticXSXLibrary.DeleteXboxMultiplayerActivityAsync(GetCurrentUserHandle(), val);
	}

	private void OnDeleteMultiPlayerActivityAsyncComplete(bool bSuccess)
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "LeaveMultiPlayerActivity", new ReadOnlySpan<(string, object)>(("bSuccess", (object)bSuccess)));
	}

	public override bool CheckPrivilege(ESdkPrivilege privilege)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (PrivilegeCacheMap.TryGetValue((int)privilege, out var value) && value)
		{
			return true;
		}
		bool flag = false;
		EXboxUserPrivilege val = (EXboxUserPrivilege)13;
		switch (privilege)
		{
		case ESdkPrivilege.Multiplayer:
			flag = true;
			val = (EXboxUserPrivilege)13;
			break;
		case ESdkPrivilege.Communications:
			flag = true;
			val = (EXboxUserPrivilege)12;
			break;
		case ESdkPrivilege.UserGeneratedContent:
			flag = true;
			val = (EXboxUserPrivilege)11;
			break;
		case ESdkPrivilege.CrossPlay:
			flag = true;
			val = (EXboxUserPrivilege)0;
			break;
		}
		if (flag)
		{
			bool bHasPrivilege = UKuroStaticXSXLibrary.CheckXboxPrivilege(GetCurrentUserHandle(), val, (EXboxUserPrivilegeOptions)0).bHasPrivilege;
			PrivilegeCacheMap[(int)privilege] = bHasPrivilege;
			return bHasPrivilege;
		}
		return true;
	}

	public override bool ResolvePrivilege(ESdkPrivilege privilege)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (privilege == ESdkPrivilege.Invalid)
		{
			return true;
		}
		if (PrivilegeCacheMap.TryGetValue((int)privilege, out var value) && value)
		{
			return true;
		}
		EXboxUserPrivilege val = (EXboxUserPrivilege)13;
		switch (privilege)
		{
		case ESdkPrivilege.Multiplayer:
			val = (EXboxUserPrivilege)13;
			break;
		case ESdkPrivilege.Communications:
			val = (EXboxUserPrivilege)12;
			break;
		case ESdkPrivilege.UserGeneratedContent:
			val = (EXboxUserPrivilege)11;
			break;
		case ESdkPrivilege.CrossPlay:
			val = (EXboxUserPrivilege)0;
			break;
		}
		bool flag = UKuroStaticXSXLibrary.ResolveXboxPrivilegeWithUi(GetCurrentUserHandle(), val, (EXboxUserPrivilegeOptions)0);
		if (flag)
		{
			PrivilegeCacheMap[(int)privilege] = true;
		}
		return flag;
	}

	public override void JoinSessionBindFunction(Action<string, string> callback)
	{
		JoinSessionCallback = callback;
		if (PendingJoinSessionInfo != null)
		{
			string userId = PendingJoinSessionInfo.userId;
			string playerSession = PendingJoinSessionInfo.playerSession;
			PendingJoinSessionInfo = null;
			JoinSessionCallback(userId, playerSession);
		}
	}

	public override bool SupportSwitchFriendSearchByThirdPartyId()
	{
		return true;
	}

	public override void OnClear()
	{
		if (XboxGameInviteDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FXboxInviteInfo>(OnXboxGameInvite));
			XboxGameInviteDelegate = null;
		}
		UKuroStaticXSXLibrary.UnregisterFromXboxGameInviteEvent();
		if (QueryExternalAchievementDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new _003C_003EA_007B00000018_007D<bool, TArray<FXboxAchievementInfo>>(OnQueryExternalAchievement));
			QueryExternalAchievementDelegate = null;
		}
		UKuroStaticXSXLibrary.UnregisterXboxAchievementsCallback();
		if (CheckPermissionDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FXboxPermissionCheckResult>(OnCheckPermission));
			CheckPermissionDelegate = null;
		}
	}

	private void OnXboxGameInvite(FXboxInviteInfo info)
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "XboxGameInviteCallback", new ReadOnlySpan<(string, object)>(("inviteInfo", (object)info)));
		if (info.bHasInvite)
		{
			string text = info.InvitedXuid.ToString();
			string connectionString = info.ConnectionString;
			if (JoinSessionCallback != null)
			{
				JoinSessionCallback(text, connectionString);
				return;
			}
			PendingJoinSessionInfo = new XboxPendingJoinSessionInfo();
			PendingJoinSessionInfo.userId = text;
			PendingJoinSessionInfo.playerSession = connectionString;
		}
	}

	public new void QueryExternalAchievement()
	{
		long currentUserHandle = GetCurrentUserHandle();
		string thirdUserId = GetThirdUserId();
		UKuroStaticXSXLibrary.GetXboxAchievementsAsync(currentUserHandle, long.Parse(thirdUserId), (EXboxAchievementType)1, false, (EXboxAchievementOrderBy)0, 0, 0);
	}

	private void OnQueryExternalAchievement(bool bSuccess, in TArray<FXboxAchievementInfo>? Achievements)
	{
		if (bSuccess && Achievements != null)
		{
			int num = Achievements.Num();
			for (int i = 0; i < num; i++)
			{
				FXboxAchievementInfo val = Achievements.Get(i);
				SdkAchievementContentData sdkAchievementContentData = new SdkAchievementContentData();
				sdkAchievementContentData.AchievementId = val.Id;
				sdkAchievementContentData.Progress = ((val.ProgressState == 1) ? 100 : 0);
				AchievementMap[val.Id] = sdkAchievementContentData;
			}
		}
	}

	public override void UnlockSdkTrophy(string id)
	{
		if (AchievementMap.ContainsKey(id) && AchievementMap[id].Progress != 100)
		{
			long currentUserHandle = GetCurrentUserHandle();
			string thirdUserId = GetThirdUserId();
			UKuroStaticXSXLibrary.UpdateXboxAchievementAsync(currentUserHandle, long.Parse(thirdUserId), id, 100);
		}
	}

	public override void UpdateRecentPlayer(string[] ids)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		long userHandle = GetCurrentUserHandle();
		string thirdUserId = GetThirdUserId();
		TArray<FXboxRecentPlayerUpdate> val = new TArray<FXboxRecentPlayerUpdate>();
		foreach (string text in ids)
		{
			if (!(text == thirdUserId))
			{
				FXboxRecentPlayerUpdate val2 = new FXboxRecentPlayerUpdate();
				val2.Xuid = long.Parse(text);
				val.Add(val2);
			}
		}
		if (val.Num() != 0)
		{
			Action<bool> recentCb = null;
			recentCb = (bool bSuccess) =>
			{
				Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "UpdateXboxMultiplayerActivityRecentPlayersAsync", new ReadOnlySpan<(string, object)>(("bSuccess", (object)bSuccess)));
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)recentCb);
				UKuroStaticXSXLibrary.FlushXboxMultiplayerActivityRecentPlayersAsync(userHandle);
			};
			FOnXboxCallResult val3 = DelegateUtils.ToManualReleaseDelegate<FOnXboxCallResult>((Delegate)recentCb);
			UKuroStaticXSXLibrary.UpdateXboxMultiplayerActivityRecentPlayersAsync(userHandle, ref val, val3);
		}
	}

	public override bool CheckIfSingleServerAfterSelect()
	{
		return true;
	}

	[AsyncStateMachine(typeof(_003CGetOnlyRegionInfo_003Ed__70))]
	public override UniTask<string> GetOnlyRegionInfo(ILoginInfo result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetOnlyRegionInfo_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj.result = result;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetOnlyRegionInfo_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSaveSingleServerRegion_003Ed__71))]
	public override UniTask<bool> SaveSingleServerRegion(int loginType, string region, string userId, string userName, string token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveSingleServerRegion_003Ed__71 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.loginType = loginType;
		obj.region = region;
		obj.userId = userId;
		obj.userName = userName;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveSingleServerRegion_003Ed__71>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCheckPermission(FXboxPermissionCheckResult result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ESdkPermission eSdkPermission = ConvertPermissionToESdkPermission(result.Permission);
		string key = result.TargetXuid.ToString() + eSdkPermission;
		if (PermissionCallBackMap.TryGetValue(key, out Action<bool> value))
		{
			value(result.bIsAllowed);
			PermissionCallBackMap.Remove(key);
		}
		if (!UserPermissionMap.TryGetValue(result.TargetXuid.ToString(), out List<XboxPermissionCheckResultSt> value2))
		{
			return;
		}
		foreach (XboxPermissionCheckResultSt item in value2)
		{
			if (item.Permission == eSdkPermission)
			{
				item.Result = result.bIsAllowed;
				break;
			}
		}
	}

	public override void CheckPermission(string xuid, ESdkPermission permission, Action<bool> callback)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (xuid == "")
		{
			callback(obj: true);
			return;
		}
		if (UserPermissionMap.TryGetValue(xuid, out List<XboxPermissionCheckResultSt> value))
		{
			foreach (XboxPermissionCheckResultSt item in value)
			{
				if (item.Permission == permission)
				{
					callback(item.Result);
					return;
				}
			}
		}
		else
		{
			value = new List<XboxPermissionCheckResultSt>();
			UserPermissionMap[xuid] = value;
		}
		XboxPermissionCheckResultSt xboxPermissionCheckResultSt = new XboxPermissionCheckResultSt();
		xboxPermissionCheckResultSt.Permission = permission;
		xboxPermissionCheckResultSt.Result = false;
		value.Add(xboxPermissionCheckResultSt);
		PermissionCallBackMap[xuid + permission] = callback;
		EXboxPermission val = ConvertPermission(permission);
		UKuroStaticXSXLibrary.CheckXboxPermissionAsync(GetCurrentUserHandle(), long.Parse(xuid), val, CheckPermissionDelegate);
	}

	private EXboxPermission ConvertPermission(ESdkPermission permission)
	{
		return permission switch
		{
			ESdkPermission.CommunicateUsingText => (EXboxPermission)0, 
			ESdkPermission.CommunicateUsingVoice => (EXboxPermission)1, 
			ESdkPermission.ViewTargetProfile => (EXboxPermission)2, 
			_ => (EXboxPermission)0, 
		};
	}

	private ESdkPermission ConvertPermissionToESdkPermission(EXboxPermission permission)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)permission == 0)
		{
			return ESdkPermission.CommunicateUsingText;
		}
		if ((int)permission == 1)
		{
			return ESdkPermission.CommunicateUsingVoice;
		}
		if ((int)permission == 2)
		{
			return ESdkPermission.ViewTargetProfile;
		}
		return ESdkPermission.CommunicateUsingText;
	}

	private void InitXboxToken()
	{
		QueryXboxToken((string token) =>
		{
			XboxToken = token;
		});
	}

	private void QueryXboxToken(Action<string> finishTokenCallBack)
	{
		long currentUserHandle = GetCurrentUserHandle();
		string text = "https://sdk-prod-cdn-aws.kurogame-service.com";
		Action<FXboxTokenAndSignatureResult> tokenCb = null;
		tokenCb = (FXboxTokenAndSignatureResult result) =>
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)tokenCb);
			if (result.bSuccess)
			{
				finishTokenCallBack(result.Token);
			}
			else
			{
				QueryXboxToken(finishTokenCallBack);
			}
		};
		FOnXboxTokenAndSignatureResult val = DelegateUtils.ToManualReleaseDelegate<FOnXboxTokenAndSignatureResult>((Delegate)tokenCb);
		UKuroStaticXSXLibrary.GetXboxTokenAndSignatureAsync(currentUserHandle, text, val);
	}

	public override string GetExternalToken()
	{
		return XboxToken;
	}

	[AsyncStateMachine(typeof(_003CGetExternalCollectionId_003Ed__79))]
	public override UniTask<string> GetExternalCollectionId()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetExternalCollectionId_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetExternalCollectionId_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
