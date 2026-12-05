using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkServer : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryStoreProductsAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(string, bool, List<IQueryGoodsResponseData>?)> _003C_003Et__builder;

		public PlatformSdkServer _003C_003E4__this;

		public TMap<string, string> payHeader;

		public object[] keyValPairs;

		private Awaiter<(string, bool, List<IQueryGoodsResponseData>?)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlatformSdkServer platformSdkServer = _003C_003E4__this;
			(string, bool, List<IQueryGoodsResponseData>) result;
			try
			{
				Awaiter<(string, bool, List<IQueryGoodsResponseData>)> val;
				if (num != 0)
				{
					UniTaskCompletionSource<(string, bool, List<IQueryGoodsResponseData>?)> tcs = new UniTaskCompletionSource<(string, bool, List<IQueryGoodsResponseData>)>();
					platformSdkServer.QueryStoreProducts(payHeader, (string msg, bool needRelogin, List<IQueryGoodsResponseData>? data) =>
					{
						tcs.TrySetResult((msg, needRelogin, data));
					}, keyValPairs);
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(string, bool, List<IQueryGoodsResponseData>)>, _003CQueryStoreProductsAsync_003Ed__34>(ref val, ref this);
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

	private const int HttpTimeout = 10;

	private bool IsUseSpareUrl;

	private string Language = "en";

	private string CommonParam = "";

	private IConnectResponseData? ConnectData;

	private bool IsLogining;

	private static PlatformSdkServer? _instance;

	public bool IsConnected => ConnectData != null;

	public bool? IsReportEnable => ConnectData?.clientSwitch?.td;

	public bool? IsCustomerServiceEnable => ConnectData?.clientSwitch?.sobot;

	public bool? IsPsnLoginEnable
	{
		get
		{
			IConnectResponseData? connectData = ConnectData;
			return connectData != null && connectData.thirdLogin?.psnLogin?.enabled == 1;
		}
	}

	public bool? IsPsnEmailLoginEnable
	{
		get
		{
			IConnectResponseData? connectData = ConnectData;
			return connectData != null && connectData.thirdLogin?.psnEmailLogin?.enabled == 1;
		}
	}

	public static PlatformSdkServer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PlatformSdkServer();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void SetLanguage(string lang)
	{
		Language = lang;
	}

	public string? GetUserCenterUrl()
	{
		return ConnectData?.clientUrl?.accCenterUrl;
	}

	public void Initialize()
	{
	}

	public void InitCommonParam(string commonParam)
	{
		CommonParam = commonParam;
		LauncherLog.Instance.Info("[PlatformSdkNew]PlatformSdkServer.InitCommonParam", ("CommonParam", (object)CommonParam));
	}

	public TMap<string, string> GenerateCommonHeader()
	{
		TMap<string, string> val = new TMap<string, string>();
		val.Add("Kr-Ver", PlatformSdkConfig.Instance.GetSdkServerVersion());
		val.Add("Content-Type", "application/x-www-form-urlencoded");
		val.Add("Accept-Language", Language);
		return val;
	}

	public TMap<string, string> GeneratePayHeader(string productId, string version, string sdkVersion)
	{
		TMap<string, string> val = new TMap<string, string>();
		val.Add("Content-Type", "application/x-www-form-urlencoded");
		val.Add("kuro_gid", PlatformSdkConfig.Instance.GetProjectId());
		val.Add("kuro_app_id", productId);
		val.Add("kuro_version", version);
		val.Add("kuro_sdk_version", sdkVersion);
		val.Add("kuro_lang", Language);
		return val;
	}

	public void SwitchUrl()
	{
		IsUseSpareUrl = !IsUseSpareUrl;
		LauncherLog.Instance.Info("[PlatformSdkNew]PlatformSdkServer.SwitchUrl", ("this.IsUseSpareUrl", (object)IsUseSpareUrl));
	}

	private bool CheckHttpSuccess(bool success, int httpCode)
	{
		if (success)
		{
			return httpCode == 200;
		}
		return false;
	}

	private bool CheckHttpHasResult(string data)
	{
		if (data.Length == 0 || data == "{}" || data == "[]")
		{
			return false;
		}
		return true;
	}

	public void Connect(string param, TSDKConnectCallback callback)
	{
		string text = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/sys/conf.lg";
		string text2 = CommonParam + param;
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text2);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.Connect", buffer);
		UKuroHttp.Post(text, ref item, text2, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.Connect Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, success: false);
			}
			else if (CheckHttpHasResult(result))
			{
				IConnectResponse connectResponse = LauncherJson.Parse<IConnectResponse>(result);
				string text3 = connectResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = connectResponse?.code ?? (-1);
				bool flag = num == -3;
				bool flag2 = num == 0;
				if (flag2 && connectResponse != null)
				{
					ConnectData = connectResponse.data;
				}
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text3);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("isSuccess", flag2);
				buffer3[3] = ("data", ConnectData);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.Connect Response Debug", buffer3);
				if (num != 0)
				{
					PlatformReportSdkInitFail eventData = new PlatformReportSdkInitFail
					{
						code = code.ToString()
					};
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
				}
				else
				{
					PlatformReportSdkInitSuccess eventData2 = new PlatformReportSdkInitSuccess();
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData2);
				}
				callback(text3, flag, flag2);
			}
			else
			{
				LauncherLog.Instance.Error("[PlatformSdkNew]PlatformSdkServer.Connect failed, empty response", default(ReadOnlySpan<(string, object)>));
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, success: false);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	private void LoginWithSpecifyUrl(string specifyUrl, string param, TSDKLoginCallback callback)
	{
		if (!IsConnected)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]PlatformSdkServer.Login failed, not connect to server", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsLogining)
		{
			LauncherLog.Instance.Error("[PlatformSdkNew]PlatformSdkServer.Login duplicate call", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsLogining = true;
		string text = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + specifyUrl;
		string text2 = CommonParam + param;
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text2);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.Login", buffer);
		PlatformReportLogin eventData = new PlatformReportLogin();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
		HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.SdkLoginStart);
		UKuroHttp.Post(text, ref item, text2, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.Login Response", buffer2);
			IsLogining = false;
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, needSelectLoginFunction: false, null);
			}
			else if (CheckHttpHasResult(result))
			{
				ILoginResponse loginResponse = LauncherJson.Parse<ILoginResponse>(result);
				string text3 = loginResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = loginResponse?.code ?? (-1);
				bool flag = num == -3;
				bool flag2 = num == 20180;
				bool flag3 = num == 0;
				ILoginResponseData loginResponseData = ((!flag3) ? null : loginResponse?.data);
				if (loginResponseData != null)
				{
					HotPatchLogReport.Instance.StartupUserId = loginResponseData.cuid;
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.SdkLoginSuccess);
				}
				PlatformSdkReportBaseData.SetCuid(loginResponseData?.cuid ?? "");
				PlatformSdkReportBaseData.SetPuid(loginResponseData?.id ?? 0);
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text3);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("needSelectLoginFunction", flag2);
				buffer3[3] = ("isSuccess", flag3);
				buffer3[4] = ("data", loginResponseData);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.Login Response Debug", buffer3);
				callback(text3, flag, flag2, loginResponseData);
				bool mailLogin = true;
				bool isregister = false;
				if (specifyUrl == "/v2/login/third/psn.lg")
				{
					mailLogin = false;
				}
				if (specifyUrl == "/v2/login/third/psnBind.lg")
				{
					isregister = true;
				}
				PlatformSdkManagerNew.Instance.GetPlatformSdk().SetThirdUnionId(loginResponseData?.thirdUnionId ?? "");
				PlatformSdkManagerNew.Instance.GetPlatformSdk().InitDataReport();
				if (num == 0)
				{
					PlatformReportLoginSuccess eventData2 = PlatformReportLoginSuccess.Create(mailLogin, isregister);
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData2);
				}
				else if (num != 0 && !flag2)
				{
					PlatformReportLoginFail eventData3 = PlatformReportLoginFail.Create(mailLogin, num.ToString(), text3);
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData3);
				}
			}
			else
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, needSelectLoginFunction: false, null);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public void Login(string param, TSDKLoginCallback callback)
	{
		LoginWithSpecifyUrl("/v2/login/third/psn.lg", param, callback);
	}

	public void BindAccountThenLogin(string param, TSDKLoginCallback callback)
	{
		LoginWithSpecifyUrl("/v2/login/third/psnBind.lg", param, callback);
	}

	public void GetAccessToken(string loginCode, TSDKGetAccessTokenCallback callback)
	{
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string clientSecret = PlatformSdkConfig.Instance.GetClientSecret();
		string text = CommonParam + $"&code={loginCode}&client_id={clientId}&client_secret={clientSecret}&grant_type=authorization_code&redirect_uri=1";
		string text2 = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/auth/getToken.lg";
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text2);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.GetAccessToken", buffer);
		UKuroHttp.Post(text2, ref item, text, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.GetAccessToken Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, null);
			}
			else if (CheckHttpHasResult(result))
			{
				IGetAccessTokenResponse getAccessTokenResponse = LauncherJson.Parse<IGetAccessTokenResponse>(result);
				string text3 = getAccessTokenResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = getAccessTokenResponse?.code ?? (-1);
				bool flag = num == -3;
				bool flag2 = num == 0;
				IGetAccessTokenResponseData getAccessTokenResponseData = ((!flag2) ? null : getAccessTokenResponse?.data);
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text3);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("isSuccess", flag2);
				buffer3[3] = ("data", getAccessTokenResponseData);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.GetAccessToken Response Debug", buffer3);
				callback(text3, flag, getAccessTokenResponseData);
			}
			else
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, null);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public void GetSdkRelation(string param, TSDKQuerySdkBlockCallBack callBack)
	{
		string text = CommonParam + param;
		string text2 = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/psn/block/states.lg";
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text2);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.GetSdkRelation", buffer);
		UKuroHttp.Post(text2, ref item, text, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.GetSdkRelation Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callBack(success: false, null);
			}
			else
			{
				IBlockResponseData blockResponseData = LauncherJson.Parse<IBlockResponseData>(result);
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("data", blockResponseData);
				buffer3[1] = ("msg", result);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.GetSdkRelation Response Debug", buffer3);
				callBack(success: true, blockResponseData);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public void RenewAccessToken(string access_token, TSDKRenewAccessTokenCallback callback)
	{
		string text = CommonParam + "&access_token=" + access_token;
		string text2 = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/heartbeat/tokenCheck.lg";
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text2);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.RenewAccessToken", buffer);
		PlatformReportSdkKeepAlive eventData = new PlatformReportSdkKeepAlive();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
		UKuroHttp.Post(text2, ref item, text, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.RenewAccessToken Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, success: false);
			}
			else
			{
				IRenewAccessTokenResponse? renewAccessTokenResponse = LauncherJson.Parse<IRenewAccessTokenResponse>(result);
				string text3 = renewAccessTokenResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = renewAccessTokenResponse?.code ?? (-1);
				bool flag = num == -3;
				bool flag2 = num == 0;
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text3);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("isSuccess", flag2);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.RenewAccessToken Response Debug", buffer3);
				if (flag)
				{
					PlatformReportSdkOffLine eventData2 = new PlatformReportSdkOffLine();
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData2);
				}
				callback(text3, flag, flag2);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public void RequestEmailAddressCode(string param, TSdkRequestEmailCodeCallback callBack)
	{
		string text = CommonParam + param;
		string text2 = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/email/psnLogin/send.lg";
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("url", text2);
		buffer[1] = ("header", item);
		buffer[2] = ("params", text);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.RequestEmailAddressCode", buffer);
		PlatformReportClickSendCode eventData = new PlatformReportClickSendCode();
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
		UKuroHttp.Post(text2, ref item, text, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.RequestEmailAddressCode Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callBack(success, code, PlatformSdkServerMsg.BadHttp.ToEnumString(), 0L);
			}
			else if (CheckHttpHasResult(result))
			{
				ISdkRequestEmailCodeResponse sdkRequestEmailCodeResponse = LauncherJson.Parse<ISdkRequestEmailCodeResponse>(result);
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("data", sdkRequestEmailCodeResponse);
				buffer3[1] = ("msg", result);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.RequestEmailAddressCode Response Debug", buffer3);
				if (sdkRequestEmailCodeResponse != null)
				{
					callBack(success, sdkRequestEmailCodeResponse.code, sdkRequestEmailCodeResponse.msg, sdkRequestEmailCodeResponse.timestamp);
				}
				else
				{
					callBack(success, code, PlatformSdkServerMsg.BadHttp.ToEnumString(), 0L);
				}
			}
			else
			{
				callBack(success, code, PlatformSdkServerMsg.BadHttp.ToEnumString(), 0L);
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public void QueryStoreProducts(TMap<string, string> payHeader, TSDKQueryGoodsCallback callback, params object[] keyValPairs)
	{
		string text = PlatformSdkConfig.Instance.GetPayUrl(IsUseSpareUrl) + "/api/v1/prop/query.lg";
		string text2 = SdkServerEncodeHelper.MarkData(keyValPairs);
		string text3 = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string projectId = PlatformSdkConfig.Instance.GetProjectId();
		string value = SdkServerEncodeHelper.MarkSign(clientId, "pcode", projectId, "data", text2, "timestamp", text3);
		string text4 = $"pcode={projectId}&data={Uri.EscapeDataString(text2)}&sign={value}&timestamp={text3}";
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("url", text);
		buffer[1] = ("url", payHeader);
		buffer[2] = ("params", text4);
		buffer[3] = ("rawData", keyValPairs);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.QueryStoreProducts", buffer);
		UKuroHttp.Post(text, ref payHeader, text4, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.QueryStoreProducts Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, null);
			}
			else
			{
				IQueryGoodsResponse queryGoodsResponse = LauncherJson.Parse<IQueryGoodsResponse>(result);
				string text5 = queryGoodsResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = queryGoodsResponse?.code ?? (-1);
				bool flag = num == 401;
				bool flag2 = num == 0;
				List<IQueryGoodsResponseData> list = ((!flag2) ? null : queryGoodsResponse?.data);
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text5);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("isSuccess", flag2);
				buffer3[3] = ("data", list);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.QueryStoreProducts Response Debug", buffer3);
				callback(text5, flag, list);
				if (num == 0 && list != null)
				{
					string text6 = "";
					int num2 = 0;
					for (int i = 0; i < list.Count; i++)
					{
						IQueryGoodsResponseData queryGoodsResponseData = list[i];
						text6 = text6 + queryGoodsResponseData.goodsId + ",";
						num2++;
					}
					if (text6.Length > 0)
					{
						text6 = text6.Substring(0, text6.Length - 1);
					}
					PlatformReportGetGoodsListSuccess eventData = new PlatformReportGetGoodsListSuccess
					{
						channel_goodsid = text6,
						channel_goodsid_count = num2
					};
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
				}
				else
				{
					PlatformReportGetGoodsListFail eventData2 = new PlatformReportGetGoodsListFail
					{
						code = num.ToString(),
						msg = text5
					};
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData2);
				}
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	[AsyncStateMachine(typeof(_003CQueryStoreProductsAsync_003Ed__34))]
	public UniTask<(string, bool, List<IQueryGoodsResponseData>?)> QueryStoreProductsAsync(TMap<string, string> payHeader, params object[] keyValPairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryStoreProductsAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(string, bool, List<IQueryGoodsResponseData>)>.Create();
		obj._003C_003E4__this = this;
		obj.payHeader = payHeader;
		obj.keyValPairs = keyValPairs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryStoreProductsAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestCheckoutProduct(ECheckoutReason reason, int env, TSdkCheckoutProductCallback callback, TMap<string, string> payHeader, params object[] keyValPairs)
	{
		string text = PlatformSdkConfig.Instance.GetPayUrl(IsUseSpareUrl) + "/api/v1/callback/psn";
		string text2 = SdkServerEncodeHelper.MarkData(keyValPairs);
		string text3 = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		string clientId = PlatformSdkConfig.Instance.GetClientId();
		string projectId = PlatformSdkConfig.Instance.GetProjectId();
		string value = SdkServerEncodeHelper.MarkSign(clientId, "pcode", projectId, "data", text2, "timestamp", text3);
		string text4 = $"pcode={projectId}&data={Uri.EscapeDataString(text2)}&sign={value}&timestamp={text3}";
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("url", text);
		buffer[1] = ("productKey", clientId);
		buffer[2] = ("payHeader", payHeader);
		buffer[3] = ("params", text4);
		buffer[4] = ("rawData", keyValPairs);
		instance.Info("[PlatformSdkNew]PlatformSdkServer.RequestCheckoutProduct", buffer);
		PlatformReportUploadPsnBill platformReportUploadPsnBill = new PlatformReportUploadPsnBill();
		platformReportUploadPsnBill.psn_scene = GetReportScene(reason);
		PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(platformReportUploadPsnBill);
		UKuroHttp.Post(text, ref payHeader, text4, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("success", success);
			buffer2[1] = ("code", code);
			buffer2[2] = ("result", result);
			instance2.Info("[PlatformSdkNew]PlatformSdkServer.RequestCheckoutProduct Response", buffer2);
			if (!CheckHttpSuccess(success, code))
			{
				callback(PlatformSdkServerMsg.BadHttp.ToEnumString(), needReLogin: false, success: false);
			}
			else
			{
				ICheckoutProductResponse? checkoutProductResponse = LauncherJson.Parse<ICheckoutProductResponse>(result);
				string text5 = checkoutProductResponse?.msg ?? PlatformSdkServerMsg.BadHttp.ToEnumString();
				int num = checkoutProductResponse?.code ?? (-1);
				bool flag = num == 401;
				bool flag2 = num == 0;
				LauncherLog instance3 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("msg", text5);
				buffer3[1] = ("needReLogin", flag);
				buffer3[2] = ("isSuccess", flag2);
				instance3.Debug("[PlatformSdkNew]PlatformSdkServer.RequestCheckoutProduct Response Debug", buffer3);
				callback(text5, flag, flag2);
				if (num != 0)
				{
					PlatformReportUploadPsnBillFail eventData = new PlatformReportUploadPsnBillFail
					{
						code = num.ToString(),
						msg = text5,
						psn_scene = GetReportScene(reason),
						psnenvlssuer = env.ToString()
					};
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData);
				}
				else
				{
					PlatformReportUploadPsnBillSuccess eventData2 = new PlatformReportUploadPsnBillSuccess
					{
						psnenvlssuer = env.ToString(),
						psn_scene = GetReportScene(reason)
					};
					PlatformSdkManagerNew.Instance.GetPlatformSdk().ReportToThirdParty(eventData2);
				}
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	private string GetReportScene(ECheckoutReason scene)
	{
		string result = "";
		switch (scene)
		{
		case ECheckoutReason.Login:
			result = "2";
			break;
		case ECheckoutReason.AfterPay:
			result = "1";
			break;
		case ECheckoutReason.StopGame:
			result = "3";
			break;
		}
		return result;
	}

	public void RequestReportData(string accessToken, string param, TSdkReportCallBack callBack)
	{
		string text = "JRps7QAydqSkYFN-T4wnBDhKLr8H3.u69mG2WjPgOxco0avZE5IUflMVbtzeX1iC";
		string text2 = UKuroStaticLibrary.Base64EncodeWithSpecifyCharWithConvertToUTF8(param, text);
		text2 = text2.Replace("=", "");
		string text3 = "rOLe" + param + "jar";
		string text4 = UKuroStaticLibrary.Md5HashUTF8String(text3).ToUpper();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("param", param);
		buffer[1] = ("r_role", text2);
		buffer[2] = ("signUpper", text4);
		buffer[3] = ("trySignStr", text3);
		instance.Debug("[PlatformSdkNew]PlatformSdkServer.RequestReportData", buffer);
		string text5 = $"&access_token={accessToken}&r_role={text2}&r_sign={text4}";
		string text6 = CommonParam + text5;
		string text7 = PlatformSdkConfig.Instance.GetServerUrl(IsUseSpareUrl) + "/v2/user/game/role.lg";
		TMap<string, string> item = GenerateCommonHeader();
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("url", text7);
		buffer2[1] = ("header", item);
		buffer2[2] = ("params", text6);
		instance2.Info("[PlatformSdkNew]PlatformSdkServer.RequestReportData", buffer2);
		UKuroHttp.Post(text7, ref item, text6, DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(ResponseCallBack)), 10f);
		void ResponseCallBack(bool success, int code, string result)
		{
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("success", success);
			buffer3[1] = ("code", code);
			buffer3[2] = ("result", result);
			instance3.Info("[PlatformSdkNew]PlatformSdkServer.RequestReportData Response", buffer3);
			if (!CheckHttpSuccess(success, code))
			{
				callBack(code, PlatformSdkServerMsg.BadHttp.ToEnumString(), 0L);
			}
			else
			{
				IReportResponse reportResponse = LauncherJson.Parse<IReportResponse>(result);
				LauncherLog instance4 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("data", reportResponse);
				buffer4[1] = ("msg", result);
				instance4.Debug("[PlatformSdkNew]PlatformSdkServer.RequestReportData Response Debug", buffer4);
				if (reportResponse != null)
				{
					callBack(reportResponse.code, reportResponse.msg, reportResponse.timestamp);
				}
				else
				{
					callBack(code, PlatformSdkServerMsg.BadHttp.ToEnumString(), 0L);
				}
			}
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(ResponseCallBack));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PlatformSdkServer? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PlatformSdkServer()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
