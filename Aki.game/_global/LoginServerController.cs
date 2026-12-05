using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Login;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class LoginServerController : UiControllerBase
{
	public enum ELoginGetPlayerInfoEnum
	{
		TestMode,
		SdkMode
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPingGARAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string garUrl;

		public LoginServerController _003C_003E4__this;

		private string _003Cdomain_003E5__2;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginServerController loginServerController = _003C_003E4__this;
			try
			{
				Awaiter<string> val;
				if (num != 0)
				{
					_003Cdomain_003E5__2 = garUrl.Replace("https://", "").Replace("http://", "").Split('/')[0].Split(':')[0];
					val = LoginGatewayController.ResolveHostToIp(_003Cdomain_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CPingGARAsync_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				string result = val.GetResult();
				if (string.IsNullOrEmpty(result))
				{
					Log.Instance.Warn((ELogModule)113, (ELogAuthor)28, "GAR域名解析失败", new ReadOnlySpan<(string, object)>(("domain", (object)_003Cdomain_003E5__2)));
				}
				else
				{
					loginServerController.GarIpAddress = result;
					UKuroStaticLibrary.IcmpPing(result, 2f, ref loginServerController.IcmpPingCallBack);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdomain_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdomain_003E5__2 = null;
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

	public const int ICMP_TIME_OUT = 2;

	public FPingCallExDelegate IcmpPingCallBack;

	private string GarIpAddress = "";

	private readonly Action SaveFirstLogin = () =>
	{
		if (LoginServerModel.Instance.CurrentSelectServerData != null)
		{
			LoginServerModel.Instance.SaveFirstLogin(LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "", LoginServerModel.Instance.CurrentSelectServerData);
		}
	};

	private readonly Action OnGetBasicInfo = () =>
	{
		if (LoginServerModel.Instance.CurrentSelectServerData != null)
		{
			LoginServerModel.Instance.SaveLocalRegionLevel(LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "", LoginServerModel.Instance.CurrentSelectServerData.Region, FunctionModel.Instance.GetPlayerLevel().Value);
		}
	};

	private readonly Action<int, int, int, int, int, int, int> SaveServerLevel = (int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp) =>
	{
		if (LoginServerModel.Instance.CurrentSelectServerData != null)
		{
			LoginServerModel.Instance.SaveLocalRegionLevel(LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "", LoginServerModel.Instance.CurrentSelectServerData.Region, currentLevel);
		}
	};

	private readonly Action<string, float, int> IcmpCallBack = (string ipAddress, float time, int responseState) =>
	{
		if (ipAddress == Instance.GarIpAddress)
		{
			Instance.GarIpAddress = "";
			string garPingResults = Json.Stringify((object)new GARPingResult
			{
				IpAddress = ipAddress,
				Time = time
			}, (JsonSerializerOptions)null);
			LoginModel.Instance.GarPingResults = garPingResults;
		}
		else if (KuroSdkController.Instance.GetIfGlobalSdk())
		{
			LoginServerModel.Instance.RefreshIpPing(ipAddress, time);
		}
	};

	private readonly Action<bool, int, string> SetLoginPlayerInfoData = (bool success, int code, string data) =>
	{
		if (code == 200)
		{
			LoginPlayerInfo loginPlayerInfo = Json.Parse<LoginPlayerInfo>(data, (JsonSerializerOptions)null);
			if (loginPlayerInfo != null && loginPlayerInfo.Code == 0 && loginPlayerInfo.SdkLoginCode == 0)
			{
				LoginServerModel.Instance.SetPlayerLoginInfo(loginPlayerInfo.UserId, loginPlayerInfo);
				EventSystem.Instance.Emit(EEventName.OnGetLoginPlayerInfo);
			}
		}
	};

	private static LoginServerController? _Instance;

	public static LoginServerController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, SaveFirstLogin);
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, OnGetBasicInfo);
		EventSystem.Instance.Add(EEventName.OnPlayerLevelChanged, SaveServerLevel);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, SaveFirstLogin);
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, OnGetBasicInfo);
		EventSystem.Instance.Remove(EEventName.OnPlayerLevelChanged, SaveServerLevel);
	}

	protected override bool OnInit()
	{
		IcmpPingCallBack = DelegateUtils.ToManualReleaseDelegate<FPingCallExDelegate>((Delegate)IcmpCallBack);
		return true;
	}

	public void PingAllRegion()
	{
		if (!KuroSdkController.Instance.CanUseSdk() || !KuroSdkController.Instance.GetIfGlobalSdk())
		{
			return;
		}
		List<ILoginServersData> loginServersByClientRegion = LoginServerModel.Instance.GetLoginServersByClientRegion();
		foreach (ILoginServersData item in loginServersByClientRegion)
		{
			LoginServerModel.Instance.AddRegionPingValue(item, 9999f);
		}
		foreach (ILoginServersData item2 in loginServersByClientRegion)
		{
			UKuroStaticLibrary.IcmpPing(item2.PingUrl, 2f, ref IcmpPingCallBack);
		}
	}

	public void PingGAR()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string gARUrl = BaseConfigController.Instance.GetGARUrl();
		if (!string.IsNullOrEmpty(gARUrl))
		{
			UniTaskExtensions.Forget(PingGARAsync(gARUrl));
		}
	}

	[AsyncStateMachine(typeof(_003CPingGARAsync_003Ed__12))]
	private UniTask PingGARAsync(string garUrl)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPingGARAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.garUrl = garUrl;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPingGARAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryGetServerPlayerInfo()
	{
		if (LoginController.Instance.IsGlobalSdkLoginMode())
		{
			GetLoginPlayerInfo(ELoginGetPlayerInfoEnum.SdkMode, LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "", LoginModel.Instance.GetSdkLoginConfig()?.UserName ?? "", LoginModel.Instance.GetSdkLoginConfig()?.Token ?? "", LoginServerModel.Instance.GetCurrentArea());
		}
	}

	public void GetLoginPlayerInfo(ELoginGetPlayerInfoEnum loginType, string userId, string userName, string token, string area)
	{
		if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
		{
			return;
		}
		long garUrlVersion = BaseConfigController.Instance.GarUrlVersion;
		string gARUrl = PublicUtil.Instance.GetGARUrl((int)loginType, userId, userName, token, area);
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "获得GetLoginPlayerInfo", new ReadOnlySpan<(string, object)>(("url", (object)gARUrl)));
		if (string.IsNullOrEmpty(gARUrl))
		{
			Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "没有GetLoginPlayerInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Http.Get(gARUrl, (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			BaseConfigController.Instance.SetGARRequestResult(success && code == 200, garUrlVersion);
			SetLoginPlayerInfoData(success, code, data);
		}), (float?)null);
	}

	protected override bool OnClear()
	{
		if (IcmpPingCallBack != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)IcmpCallBack);
			IcmpPingCallBack = null;
		}
		GarIpAddress = "";
		return true;
	}

	public static LoginServerController GetOrCreateInstance()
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
		_Instance = new LoginServerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoginServerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
