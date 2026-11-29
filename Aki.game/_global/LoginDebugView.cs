using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LoginDebugView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class ELoginChildCom
	{
		public const int QuitBtn = 0;

		public const int LoginBtn = 1;

		public const int AccountTextInput = 2;

		public const int ServerComboBox = 3;

		public const int SingleMapComboBox = 4;

		public const int QuickLoginUseNewBtn = 5;

		public const int QuickLoginUseCurBtn = 6;

		public const int SexToggle = 7;

		public const int SexSprite = 8;

		public const int CloudToggle = 9;

		public const int CloudSprite = 10;

		public const int SkipPlotToggle = 11;

		public const int SkipPlotSprite = 12;

		public const int SearchMapInput = 13;

		public const int TargetIPInput = 14;

		public const int GmAccountDropDown = 15;

		public const int RecentlyAccountDropDown = 16;

		public const int SourceAccountTextInput = 17;

		public const int CopyAccountLoginDropDown = 18;

		public const int ServerIpInput = 19;
	}

	private class IpPortInfo
	{
		public string Ip { get; set; } = "";

		public string? Port { get; set; }
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResolveDomainThenApply_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string domain;

		public LoginDebugView _003C_003E4__this;

		public Action onDone;

		private Awaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginDebugView loginDebugView = _003C_003E4__this;
			try
			{
				Awaiter<string> val;
				if (num != 0)
				{
					val = ResolveDomainToIp(domain).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CResolveDomainThenApply_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!StringUtils.IsEmpty(val.GetResult()))
				{
					loginDebugView.ApplyCustomServer(domain, "");
				}
				else
				{
					Log.Instance.Warn((ELogModule)57, (ELogAuthor)64, "手动输入的域名解析失败, 忽略本次输入", new ReadOnlySpan<(string, object)>(("Domain", (object)domain)));
				}
				onDone();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResolveDomainToIp_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public string domain;

		private TimerHandle _003CtimeoutHandle_003E5__2;

		private Awaiter<(int winArgumentIndex, string result1, string result2)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				UniTaskCompletionSource<string> dnsTcs;
				Awaiter<(int, string, string)> val;
				if (num != 0)
				{
					dnsTcs = new UniTaskCompletionSource<string>();
					UKuroDNS.DNSResolution(domain, ref FName.NAME_None, DelegateUtils.ToManualReleaseDelegate<FDNSResolutionDelegate>((Delegate)new Action<int, TArray<string>>(Callback)));
					UniTaskCompletionSource<string> timeoutTcs = new UniTaskCompletionSource<string>();
					_003CtimeoutHandle_003E5__2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						timeoutTcs.TrySetResult("");
					}), 1000f, (Stat)null, (string)null, true, 1f);
					val = UniTask.WhenAny<string, string>(dnsTcs.Task, timeoutTcs.Task).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, string, string)>, _003CResolveDomainToIp_003Ed__38>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				var (num2, text, _) = val.GetResult();
				TimerSystem.Instance.Remove(_003CtimeoutHandle_003E5__2);
				result = ((num2 == 0) ? text : "");
				void Callback(int errorCode, TArray<string> addr)
				{
					string text2 = "";
					if (errorCode == 0 && addr != null && addr.Num() > 0)
					{
						text2 = addr.Get(0);
					}
					DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int, TArray<string>>(Callback));
					dnsTcs.TrySetResult(text2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtimeoutHandle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtimeoutHandle_003E5__2 = null;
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

	private TimerHandle? TimerId;

	private int GmAccountIndex = -1;

	private TArray<FUIDropdownOptionData>? OrigiMapData;

	private TArray<FUIDropdownOptionData>? ToShowMapData;

	private FPingCallExDelegate? IcmpPingCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (3, typeof(UUIDropdownComponent));
		num2++;
		span[num2] = (4, typeof(UUIDropdownComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (14, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (15, typeof(UUIDropdownComponent));
		num2++;
		span[num2] = (16, typeof(UUIDropdownComponent));
		num2++;
		span[num2] = (17, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (18, typeof(UUIDropdownComponent));
		num2++;
		span[num2] = (19, typeof(UUITextInputComponent));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(QuitBtnClickCallBack));
		num++;
		span2[num] = (1, new Action(LoginBtnClickCallBack));
		num++;
		span2[num] = (5, new Action(QuickLoginUseNewBtnClickCallBack));
		num++;
		span2[num] = (6, new Action(QuickLoginUseCurBtnClickCallBack));
		num++;
		span2[num] = (7, new Action<EToggleState>(ToggleStateChange));
		num++;
		span2[num] = (9, new Action<EToggleState>(CloudToggleChanged));
		num++;
		span2[num] = (11, new Action<EToggleState>(SkipPlotToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		IcmpPingCallBack = DelegateUtils.ToManualReleaseDelegate<FPingCallExDelegate>((Delegate)new Action<string, float, int>(IcmpCallBack));
		IcmpPingCallBack.Bind((Action<string, float, int>)IcmpCallBack);
		LoginModel.Instance.InitConfig();
		LoginModel.Instance.FixLoginFailInfo();
		LoginModel.Instance.InitRecentlyAccountList();
		InitCopyAccountLoginDropDown();
		OrigiMapData = new TArray<FUIDropdownOptionData>();
		ToShowMapData = new TArray<FUIDropdownOptionData>();
		GetInputText(13).OnTextChange.Bind((Action<string>)SearchMap);
		GetDropdown(3).OnSelectChange.Bind((Action<int>)OnSelectServer);
		RefreshServerIpInputText();
		GetInputText(2).SetText(LoginModel.Instance.GetAccount(), false);
		HttpLogin();
	}

	private void OnHttpLoginInit()
	{
		InitServer();
		InitMap();
		InitSex();
		InitCloud();
		InitSkip();
		if (GlobalData.IsPlayInEditor && !UiManager.Instance.IsViewShow(EUiViewName.LoginStatusView))
		{
			UiManager.Instance.OpenView(EUiViewName.LoginStatusView);
		}
		InitGmCountDropDown();
		InitRecentlyAccountDropDown();
		LoginModel.Instance.SmokeTestReady = true;
	}

	private void InitServer()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		UUIDropdownComponent dropdown = GetDropdown(3);
		if (dropdown == null)
		{
			return;
		}
		ULGUISpriteData_BaseObject sprite = dropdown.GetOption(0).Sprite;
		dropdown.Options.Empty(true);
		List<ServerConfig> serverInfoList = LoginModel.Instance.GetServerInfoList();
		string serverIp = GetServerIp();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("serverIp", serverIp);
		buffer[1] = ("serverInfoList", serverInfoList);
		instance.Info((ELogModule)57, (ELogAuthor)8, "debug 登录信息", (ReadOnlySpan<(string, object)>)buffer);
		bool flag = false;
		if (serverInfoList != null)
		{
			for (int i = 0; i < serverInfoList.Count; i++)
			{
				ServerConfig serverConfig = serverInfoList[i];
				dropdown.Options.Add(new FUIDropdownOptionData
				{
					TextOrConfigTableName = serverConfig.Name,
					Sprite = sprite,
					TextId = 0
				});
				if (serverConfig.Ip == serverIp)
				{
					Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "设置服务器下拉列表", new ReadOnlySpan<(string, object)>(("Value", (object)i)));
					dropdown.Value = i;
					dropdown.CaptionText.Get().UIText.SetText(serverConfig.Name, true);
					RefreshServerIpInputText();
					flag = true;
				}
			}
		}
		if (!flag && serverInfoList != null && serverInfoList.Count > 0)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "设置服务器下拉列表", new ReadOnlySpan<(string, object)>(("Value", (object)0)));
			dropdown.Value = 0;
			ServerConfig serverConfig2 = serverInfoList[0];
			dropdown.CaptionText.Get().UIText.SetText(serverConfig2.Name, true);
		}
	}

	private void RefreshServerIpInputText()
	{
		string text = GetServerIp() ?? "";
		Log.Instance.Info((ELogModule)57, (ELogAuthor)64, "设置服务器IP", new ReadOnlySpan<(string, object)>(("ServerIp", (object)text)));
		GetInputText(14).SetText(text, false);
	}

	private void InitMap()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		UUIDropdownComponent dropdown = GetDropdown(4);
		if (dropdown == null)
		{
			return;
		}
		ULGUISpriteData_BaseObject sprite = dropdown.GetOption(0).Sprite;
		dropdown.Options.Empty(true);
		List<LoginMapConfig> singleMapList = LoginModel.Instance.GetSingleMapList();
		int singleMapId = LoginModel.Instance.GetSingleMapId();
		int? defaultSingleMapId = LoginConfig.Instance.GetDefaultSingleMapId();
		int? num = null;
		bool flag = false;
		if (singleMapList != null)
		{
			for (int i = 0; i < singleMapList.Count; i++)
			{
				LoginMapConfig loginMapConfig = singleMapList[i];
				string text = loginMapConfig.MapId + "-" + loginMapConfig.MapName;
				FUIDropdownOptionData val = new FUIDropdownOptionData
				{
					TextOrConfigTableName = text,
					Sprite = sprite
				};
				OrigiMapData.Add(val);
				dropdown.Options.Add(val);
				if (loginMapConfig.MapId == singleMapId)
				{
					dropdown.Value = i;
					dropdown.CaptionText.Get().UIText.SetText(text, true);
					flag = true;
				}
				if (loginMapConfig.MapId == defaultSingleMapId)
				{
					num = i;
				}
			}
		}
		if (!flag)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (singleMapList != null && singleMapList.Count > valueOrDefault)
			{
				dropdown.Value = valueOrDefault;
				LoginMapConfig loginMapConfig2 = singleMapList[valueOrDefault];
				string text2 = loginMapConfig2.MapId + "-" + loginMapConfig2.MapName;
				dropdown.CaptionText.Get().UIText.SetText(text2, true);
			}
		}
	}

	private void InitSex()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (GetExtendToggle(7) != null)
		{
			EToggleState val = (EToggleState)(LocalStorage.GetGlobal(ELocalStorageGlobalKey.LoginSex, defaultValue: true) ? 1 : 0);
			GetExtendToggle(7).SetToggleState(val, false, false, false);
			ToggleStateChange(val);
		}
	}

	private void InitCloud()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (GetExtendToggle(9) != null)
		{
			EToggleState val = (EToggleState)0;
			GetExtendToggle(9).SetToggleState(val, false, false, false);
			CloudToggleChanged(val);
		}
	}

	private void InitSkip()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(11);
		if (extendToggle != null)
		{
			EToggleState val = (EToggleState)(LocalStorage.GetGlobal(ELocalStorageGlobalKey.SkipPlot, defaultValue: false) ? 1 : 0);
			extendToggle.SetToggleState(val, false, false, false);
			SkipPlotToggle(val);
			((ULGUIBehaviour)extendToggle).GetRootComponent().SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (IcmpPingCallBack != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string, float, int>(IcmpCallBack));
			IcmpPingCallBack = null;
		}
		((FScriptDelegate)GetDropdown(15).OnSelectChange).Unbind();
		((FScriptDelegate)GetDropdown(18).OnSelectChange).Unbind();
		LoginModel.Instance.SaveRecentlyAccountList();
		LoginModel.Instance.CleanConfig();
		LoginModel.Instance.SetServerId(GetInputText(19).GetText());
	}

	private void InitCopyAccountLoginDropDown()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		UUIDropdownComponent dropdown = GetDropdown(18);
		ULGUISpriteData_BaseObject sprite = dropdown.GetOption(0).Sprite;
		dropdown.Options.Empty(true);
		string[] array = new string[3] { "新号登录", "复制账号", "复制账号（快速编队）" };
		foreach (string textOrConfigTableName in array)
		{
			dropdown.Options.Add(new FUIDropdownOptionData
			{
				TextOrConfigTableName = textOrConfigTableName,
				Sprite = sprite
			});
		}
		LoginDefine.EAccountLoginMode eAccountLoginMode = LoginDefine.EAccountLoginMode.CopyAccount;
		if (GlobalData.IsPlayInEditor)
		{
			eAccountLoginMode = LoginDefine.EAccountLoginMode.CopyAccountQuickFormation;
		}
		int num = LocalStorage.GetGlobal(ELocalStorageGlobalKey.LoginDebugAccountLoginMode, (int)eAccountLoginMode);
		if (num < 0 || num > 2)
		{
			num = (int)eAccountLoginMode;
		}
		dropdown.SetValue(-1, false);
		dropdown.SetValue(num, false);
		OnCopyAccountLoginModeChanged(num);
		dropdown.OnSelectChange.Bind((Action<int>)OnCopyAccountLoginModeChanged);
	}

	private void InitRecentlyAccountDropDown()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		UUIDropdownComponent dropdown = GetDropdown(16);
		if (dropdown == null)
		{
			return;
		}
		dropdown.CaptionText.Get().UIText.SetText("选择最近登录账号", true);
		ULGUISpriteData_BaseObject sprite = dropdown.GetOption(0).Sprite;
		dropdown.Options.Empty(true);
		List<string> recentlyAccountList = LoginModel.Instance.GetRecentlyAccountList();
		if (recentlyAccountList != null)
		{
			foreach (string item in recentlyAccountList)
			{
				dropdown.Options.Add(new FUIDropdownOptionData
				{
					TextOrConfigTableName = item,
					Sprite = sprite
				});
			}
		}
		dropdown.OnSelectChange.Bind((Action<int>)OnRecentlyAccountSelectChange);
	}

	private void InitGmCountDropDown()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UUIDropdownComponent dropdown = GetDropdown(15);
		if (dropdown == null)
		{
			return;
		}
		ULGUISpriteData_BaseObject sprite = dropdown.GetOption(0).Sprite;
		dropdown.Options.Empty(true);
		foreach (GmAccount config in ConfigGmAccountAll.GetConfigList(true))
		{
			GmAccount current = config;
			dropdown.Options.Add(new FUIDropdownOptionData
			{
				TextOrConfigTableName = current.GmName,
				Sprite = sprite
			});
		}
		dropdown.CaptionText.Get().UIText.SetText("创建指定GM账号", true);
		dropdown.OnSelectChange.Bind((Action<int>)OnGmAccountSelectChange);
	}

	private void CheckPakKeyAndLogin()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(PakKeyUpdate.Instance.CheckPakKey((Action)(() =>
		{
			if (UKuroPakKeyLibrary.HasPendingEncryptedPaks() && !BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
			{
				Log.Instance.Info((ELogModule)57, (ELogAuthor)22, "存在未成功挂载的Pak包！", default(ReadOnlySpan<(string, object)>));
				LoginController.Instance.GetAndShowStopServerNotice();
			}
			else
			{
				LoginController.Instance.GetHttp(isSmokeTest: true);
			}
		}), (Action)null), (Action<Exception>)((Exception error) =>
		{
		}), true);
	}

	private void QuitBtnClickCallBack()
	{
		ReConnectController.Instance.Logout(ELogoutReason.LoginViewQuit);
	}

	private void LoginBtnClickCallBack()
	{
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 请勿重复操作！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (GetInputText(2).Text == "")
		{
			ScrollingTipsController.Instance.ShowTipsById("LoginFailEmptyAccount");
			return;
		}
		SetLoginData(() =>
		{
			if (!Platform.Instance.IsWindowsPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DepthOfFieldQuality 1", (APlayerController)null);
			}
			CloseMe((bool success) =>
			{
				if (success)
				{
					UiManager.Instance.OpenView(EUiViewName.LoginView);
				}
			});
		});
	}

	private void QuickLoginUseCurBtnClickCallBack()
	{
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 请勿重复操作！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (GetInputText(2).Text == "")
		{
			ScrollingTipsController.Instance.ShowTipsById("LoginFailEmptyAccount");
			return;
		}
		SetLoginData(() =>
		{
			if (!Platform.Instance.IsWindowsPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DepthOfFieldQuality 1", (APlayerController)null);
			}
			LoginModel.Instance.SetPlayerName("一键登录账号");
			CheckPakKeyAndLogin();
		});
	}

	private void QuickLoginUseNewBtnClickCallBack()
	{
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 请勿重复操作！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SetLoginData(() =>
		{
			if (!Platform.Instance.IsWindowsPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DepthOfFieldQuality 1", (APlayerController)null);
			}
			string newAccount = GetNewAccount();
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "生成账号", new ReadOnlySpan<(string, object)>(("ip", (object)newAccount)));
			GetInputText(2).SetText(newAccount, false);
			LoginModel.Instance.SetAccount(newAccount);
			LoginModel.Instance.SetPlayerName("一键登录账号");
			CheckPakKeyAndLogin();
		});
	}

	private void ToggleStateChange(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		((UUIItem)GetSprite(8)).SetUIActive((int)state == 1);
	}

	private void CloudToggleChanged(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		((UUIItem)GetSprite(10)).SetUIActive((int)state == 1);
		Platform.Instance.IsFakeCloudGame = (int)state == 1;
		GameSettingsManager.Instance.Clear();
	}

	private void SkipPlotToggle(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		((UUIItem)GetSprite(12)).SetUIActive((int)state == 1);
	}

	private void OnCopyAccountLoginModeChanged(int index)
	{
		if (index >= 0 && index <= 2)
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.LoginDebugAccountLoginMode, index);
			LoginModel.Instance.SelectedAccountLoginMode = (LoginDefine.EAccountLoginMode)index;
		}
	}

	private void OnRecentlyAccountSelectChange(int index)
	{
		if (index == -1)
		{
			return;
		}
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 请勿重复操作！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<string> recentlyAccountList = LoginModel.Instance.GetRecentlyAccountList();
		GetInputText(2).SetText(recentlyAccountList[index], false);
		if (GetInputText(2).Text == "")
		{
			ScrollingTipsController.Instance.ShowTipsById("LoginFailEmptyAccount");
			return;
		}
		SetLoginData(() =>
		{
			CheckPakKeyAndLogin();
		});
	}

	private void OnGmAccountSelectChange(int index)
	{
		GmAccountIndex = index;
		if (index != -1)
		{
			if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.Init))
			{
				Log.Instance.Info((ELogModule)57, (ELogAuthor)8, "正在登录中, 请勿重复操作！", default(ReadOnlySpan<(string, object)>));
			}
			UiManager.Instance.OpenView(EUiViewName.LoginDebugPlayerNameView, new Action(OnGmAccountSetName));
		}
	}

	private void OnGmAccountSetName()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		int gmAccountIndex = GmAccountIndex;
		if (gmAccountIndex < 0)
		{
			return;
		}
		string playerName = LoginModel.Instance.GetPlayerName();
		IReadOnlyList<GmAccount> configList = ConfigGmAccountAll.GetConfigList(true);
		GmAccount val = configList[gmAccountIndex];
		string firstName = val.FirstName;
		string newAccount = GetNewAccount();
		GetInputText(2).SetText(playerName + firstName + "-" + newAccount, false);
		SundryModel instance = SundryModel.Instance;
		val = configList[gmAccountIndex];
		instance.AccountGmId = val.GmOrderListId;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("index", $"{gmAccountIndex}");
		ref(string, object) reference = ref buffer[1];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 1);
		val = configList[gmAccountIndex];
		defaultInterpolatedStringHandler.AppendFormatted(val.Id);
		reference = ("配置id", defaultInterpolatedStringHandler.ToStringAndClear());
		instance2.Info((ELogModule)57, (ELogAuthor)8, "创建新的GM账号", (ReadOnlySpan<(string, object)>)buffer);
		if (GetInputText(2).Text == "")
		{
			ScrollingTipsController.Instance.ShowTipsById("LoginFailEmptyAccount");
			return;
		}
		SetLoginData(() =>
		{
			CheckPakKeyAndLogin();
		});
	}

	private void SearchMap(string value)
	{
		string text = GetInputText(13).GetText();
		UUIDropdownComponent dropdown = GetDropdown(4);
		if (StringUtils.IsEmpty(text))
		{
			dropdown.SetOptions(ref OrigiMapData);
			return;
		}
		ToShowMapData.Empty(true);
		for (int i = 0; i < OrigiMapData.Num(); i++)
		{
			FUIDropdownOptionData val = OrigiMapData.Get(i);
			if (val.TextOrConfigTableName.Contains(text))
			{
				ToShowMapData.Add(val);
			}
		}
		if (ToShowMapData.Num() != 0)
		{
			dropdown.Options.Empty(true);
			dropdown.SetOptions(ref ToShowMapData);
		}
	}

	private void OnSelectServer(int index)
	{
		if (index < 0)
		{
			return;
		}
		List<ServerConfig> serverInfoList = LoginModel.Instance.GetServerInfoList();
		if (serverInfoList == null)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)64, "切换服务器IP失败, 服务器列表为空", new ReadOnlySpan<(string, object)>(("SelectIndex", (object)index)));
			return;
		}
		ServerConfig serverConfig = serverInfoList[index];
		if (serverConfig != null)
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)64, "切换服务器IP", new ReadOnlySpan<(string, object)>(("ServerIp", (object)serverConfig.Ip)));
			GetInputText(14).SetText(serverConfig.Ip, false);
		}
	}

	private string GetNewAccount()
	{
		return PublicUtil.Instance.GetLocalHost() + "[" + TimeUtil.Instance.DateFormat(DateTime.Now) + "]";
	}

	private IpPortInfo? ParseServerIpAndPort(string str)
	{
		str = str.Trim();
		str = Regex.Replace(str, "^https?://", "");
		str = str.TrimEnd('/');
		if (StringUtils.IsEmpty(str))
		{
			return null;
		}
		if (str.StartsWith("["))
		{
			int num = str.IndexOf(']');
			if (num < 0)
			{
				return null;
			}
			string text = str.Substring(num + 1);
			return new IpPortInfo
			{
				Ip = str.Substring(0, num + 1),
				Port = (text.StartsWith(":") ? text.Substring(1) : null)
			};
		}
		int num2 = 0;
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == ':')
			{
				num2++;
			}
		}
		if (num2 >= 2)
		{
			return new IpPortInfo
			{
				Ip = "[" + str + "]"
			};
		}
		int num3 = str.IndexOf(':');
		if (num3 >= 0)
		{
			return new IpPortInfo
			{
				Ip = str.Substring(0, num3),
				Port = str.Substring(num3 + 1)
			};
		}
		return new IpPortInfo
		{
			Ip = str
		};
	}

	private static bool IsIpAddress(string host)
	{
		if (!host.StartsWith("["))
		{
			return Regex.IsMatch(host, "^(\\d{1,3}\\.){3}\\d{1,3}$");
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CResolveDomainToIp_003Ed__38))]
	private static UniTask<string> ResolveDomainToIp(string domain)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveDomainToIp_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj.domain = domain;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveDomainToIp_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResolveDomainThenApply_003Ed__39))]
	private UniTask ResolveDomainThenApply(string domain, Action onDone)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveDomainThenApply_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.domain = domain;
		obj.onDone = onDone;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveDomainThenApply_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyCustomServer(string ip, string? port)
	{
		LoginModel.Instance.SetServerName("手动输入IP地址服务器");
		SetServerIp(ip, 2);
		LoginModel.Instance.TrySetCustomServerPort(port, 2);
	}

	private void SetLoginData(Action onDone)
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Invalid comparison between Unknown and I4
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Invalid comparison between Unknown and I4
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		UUIDropdownComponent? dropdown = GetDropdown(4);
		int num = ((dropdown != null) ? dropdown.Value : 0);
		if (num == -1)
		{
			num = 0;
		}
		FUIDropdownOptionData option = dropdown.GetOption(num);
		int num2 = -1;
		for (int i = 0; i < OrigiMapData.Num(); i++)
		{
			if (OrigiMapData.Get(i).TextOrConfigTableName == option.TextOrConfigTableName)
			{
				num2 = i;
				break;
			}
		}
		if (num2 == -1)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)10, "当前选择的地图 在初始地图数据集合里 不存在", new ReadOnlySpan<(string, object)>(("地图名称", (object)option.TextOrConfigTableName)));
			num2 = 0;
		}
		if (num2 >= 0)
		{
			int? singleMapIp = LoginModel.Instance.GetSingleMapIp(num2);
			if (singleMapIp.HasValue)
			{
				LoginModel.Instance.SetSingleMapId(singleMapIp.Value);
			}
		}
		UUIDropdownComponent dropdown2 = GetDropdown(3);
		if (dropdown2 != null)
		{
			int num3 = dropdown2.GetValue();
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "获取服务器下拉列表当前设置值", new ReadOnlySpan<(string, object)>(("serverValue", (object)num3)));
			if (num3 < 0)
			{
				Log.Instance.Warn((ELogModule)57, (ELogAuthor)10, "服务器下拉列表当前设置值不符合预期,默认为0", default(ReadOnlySpan<(string, object)>));
				num3 = 0;
			}
			ServerConfig serverInfo = LoginModel.Instance.GetServerInfo(num3);
			if (serverInfo != null)
			{
				LoginModel.Instance.SetServerName(serverInfo.Name);
				SetServerIp(serverInfo.Ip, 1);
			}
			else
			{
				List<ServerConfig> serverInfoList = LoginModel.Instance.GetServerInfoList();
				Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "获取服务器数据为空", new ReadOnlySpan<(string, object)>(("serverInfoList", (object)serverInfoList)));
			}
		}
		else
		{
			Log.Instance.Info((ELogModule)57, (ELogAuthor)10, "服务器下拉列表节点获取不到", default(ReadOnlySpan<(string, object)>));
		}
		string text = null;
		string text2 = GetInputText(14).GetText();
		if (!StringUtils.IsEmpty(text2))
		{
			IpPortInfo ipPortInfo = ParseServerIpAndPort(text2);
			if (ipPortInfo != null)
			{
				if (IsIpAddress(ipPortInfo.Ip))
				{
					ApplyCustomServer(ipPortInfo.Ip, ipPortInfo.Port);
				}
				else
				{
					text = ipPortInfo.Ip;
				}
			}
		}
		LoginDefine.ELoginSex eLoginSex = (((int)GetExtendToggle(7).ToggleState != 1) ? LoginDefine.ELoginSex.Boy : LoginDefine.ELoginSex.Girl);
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.LoginSex, eLoginSex == LoginDefine.ELoginSex.Girl);
		LoginModel.Instance.SetPlayerSex(eLoginSex);
		LoginModel.Instance.SetAccount(GetInputText(2).Text);
		LoginModel.Instance.SetSourceAccount(GetInputText(17).Text);
		bool value = (int)GetExtendToggle(11).ToggleState == 1;
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.SkipPlot, value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("ServerIp", GetServerIp());
		buffer[1] = ("CustomServerPort", LoginModel.Instance.GetCustomServerPort());
		buffer[2] = ("SingleId", LoginModel.Instance.GetSingleMapId());
		buffer[3] = ("MultiMapId", LoginModel.Instance.GetMultiMapId());
		buffer[4] = ("Account", LoginModel.Instance.GetAccount());
		buffer[5] = ("LoginSex", eLoginSex);
		instance.Info((ELogModule)57, (ELogAuthor)8, "已保存登录数据", (ReadOnlySpan<(string, object)>)buffer);
		if (text != null)
		{
			UniTaskExtensions.Forget(ResolveDomainThenApply(text, onDone));
		}
		else
		{
			onDone();
		}
	}

	private void HttpLogin()
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			return;
		}
		IPrivateServersData privateServers = BaseConfigController.Instance.GetPrivateServers();
		if (privateServers == null)
		{
			return;
		}
		LoginModel.Instance.AddServerInfoByCdn();
		if (privateServers.enable)
		{
			MatchCollection matchCollection = Regex.Matches(privateServers.serverUrl, "://.*?/");
			string[] array = new string[matchCollection.Count];
			for (int i = 0; i < matchCollection.Count; i++)
			{
				array[i] = matchCollection[i].Value;
			}
			if (array.Length >= 0)
			{
				string text = array[0];
				UKuroStaticLibrary.IcmpPing(text.Substring(3, text.Length - 4), 5f, ref IcmpPingCallBack);
			}
			else
			{
				ErrorCodeController.Instance.OpenConfirmBoxByText("私服域名截取失败[" + privateServers.serverUrl + "]");
			}
		}
		else
		{
			HttpCallBackInternal(success: false, null, null, addDataTableServers: false);
		}
	}

	private void IcmpCallBack(string ipAddress, float time, int responseState)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		switch (responseState)
		{
		case 0:
		{
			IPrivateServersData privateServers = BaseConfigController.Instance.GetPrivateServers();
			if (privateServers != null)
			{
				Http.Get(privateServers.serverUrl, (Dictionary<string, string>)null, (Action<bool, int, string>)HttpCallBack, (float?)null);
				TimerId = TimerSystem.Instance.Delay((TTimerAction)((float t) =>
				{
					TimerId = null;
					HttpCallBackInternal();
				}), (float)(TimeUtil.Instance.InverseMillisecond * 5), (Stat)null, (string)null, true, 1f);
			}
			break;
		}
		case 3:
			ErrorCodeController.Instance.OpenConfirmBoxByText("私服列表域名解析失败[" + ipAddress + "], 可能是本地开了VPN, 请关闭后重试");
			break;
		default:
			ErrorCodeController.Instance.OpenConfirmBoxByText($"私服列表获取失败[{ipAddress}], EIcmpResponseStatus:{responseState}");
			break;
		}
	}

	private void HttpCallBack(bool success, int code, string data)
	{
		HttpCallBackInternal(success, code, data);
	}

	private void HttpCallBackInternal(bool success = false, int? code = null, string? data = null, bool addDataTableServers = true)
	{
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
		LoginModel.Instance.AddExtraServer();
		if (data != null)
		{
			ServerInfo[] array = Json.Parse<ServerInfo[]>(data, (JsonSerializerOptions)null);
			if (array != null)
			{
				LoginModel.Instance.AddServerInfos(array);
			}
		}
		if (addDataTableServers)
		{
			LoginModel.Instance.AddDataTableServers();
		}
		OnHttpLoginInit();
	}

	private void SetServerIp(string serverIp, int reason)
	{
		LoginModel.Instance.SetServerIp(serverIp, reason);
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.LoginDebugServerIp, serverIp);
	}

	private string? GetServerIp()
	{
		string global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.LoginDebugServerIp, "-1");
		if (global == "-1")
		{
			return LoginModel.Instance.GetServerIp();
		}
		return global;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.LoginRequestResult, CreateCharacterResult);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LoginRequestResult, (Delegate)new Action<bool>(CreateCharacterResult));
	}

	private void CreateCharacterResult(bool result)
	{
		if (result)
		{
			BlackScreenController.Instance.AddBlackScreen("None", "LoginFinish");
		}
	}
}
