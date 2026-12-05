using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.PackageUpdate;

public class PackageUpdateController : Singleton
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public PackageUpdateController _003C_003E4__this;

		public bool ifTapTap;

		public bool ifOpenHarmony;

		public bool ifPlayState;

		public bool needLoop;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIfHaveNewVersionAndShowTips_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager view;

		public bool canSelect;

		public Action rightCallBack;

		public Action leftCallBack;

		public Action middleCallBack;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					string contentId = (PlatformSdkManagerNew.Instance.IsSdkOn ? "NewVersionDownloadTips" : "NewVersionDetailDownloadGetReward");
					val = view.ShowDialog(canSelect, "HotFixTipsTitle", contentId, "NewVersionDetailDesc", "ConfirmText", "ConfirmText").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIfHaveNewVersionAndShowTips_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (canSelect)
				{
					if (result)
					{
						rightCallBack?.Invoke();
					}
					else
					{
						leftCallBack?.Invoke();
					}
				}
				else
				{
					middleCallBack();
				}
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
	private struct _003COnGetPackageUpdateData_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PackageUpdateController _003C_003E4__this;

		public HotFixManager view;

		private _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

		private bool _003CcanSelect_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PackageUpdateController packageUpdateController = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass25_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.ifTapTap = false;
					_003C_003E8__1.ifOpenHarmony = false;
					_003C_003E8__1.ifPlayState = false;
					_003CcanSelect_003E5__2 = true;
					if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk() || PlatformSdkManagerNew.Instance.IsSdkOn)
					{
						if (packageUpdateController.CurrentPackageId == "A1425")
						{
							_003C_003E8__1.ifTapTap = true;
						}
						else if (packageUpdateController.CurrentPackageId == "A1529")
						{
							_003C_003E8__1.ifOpenHarmony = true;
						}
						else if (packageUpdateController.PlayStationPackageIdListContains(packageUpdateController.CurrentPackageId))
						{
							_003C_003E8__1.ifPlayState = true;
							_003CcanSelect_003E5__2 = false;
						}
					}
					_003C_003E8__1.needLoop = true;
					if (_003C_003E8__1.ifTapTap && !packageUpdateController.TapInitState)
					{
						TaptapWrapper.Init();
						packageUpdateController.TapInitState = true;
					}
					goto IL_01a6;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_019f;
				IL_01a6:
				if (_003C_003E8__1.needLoop)
				{
					UniTask val2 = packageUpdateController.CheckIfHaveNewVersionAndShowTips(view, _003CcanSelect_003E5__2, LeftCallBack, RightCallBack, RightCallBack);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnGetPackageUpdateData_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_019f;
				}
				goto end_IL_000e;
				IL_019f:
				val.GetResult();
				goto IL_01a6;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
			void LeftCallBack()
			{
				IUpdateUrl packageUpdateDescUrl = BaseConfigController.Instance.GetCdnReturnConfigInfo().PackageUpdateDescUrl;
				((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.TryOpenUrl(packageUpdateDescUrl, ((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.ExtraParam, ((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.HttpUpdateDescDelegate);
			}
			void RightCallBack()
			{
				string value;
				if (((_003C_003Ec__DisplayClass25_0)(object)this).ifTapTap)
				{
					TaptapWrapper.UpdateGame();
				}
				else if (((_003C_003Ec__DisplayClass25_0)(object)this).ifOpenHarmony)
				{
					UKuroOpenHarmonyLibrary.JumpToAppGalleryStore("com.kurogame.mingchao.hongmeng.huawei");
				}
				else if (((_003C_003Ec__DisplayClass25_0)(object)this).ifPlayState)
				{
					((_003C_003Ec__DisplayClass25_0)(object)this).needLoop = true;
				}
				else if (((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.PkgIdLinkMap.TryGetValue(((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.CurrentPackageId, out value))
				{
					LauncherLog.Instance.Info("打开链接", ("finalUrl", (object)value));
					PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenExternalUrl(value);
				}
				else if (!CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
				{
					IUpdateUrl packageUpdateUrl = BaseConfigController.Instance.GetCdnReturnConfigInfo().PackageUpdateUrl;
					((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.TryOpenUrl(packageUpdateUrl, ((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.ExtraParam, ((_003C_003Ec__DisplayClass25_0)(object)this)._003C_003E4__this.HttpUpdateDelegate);
				}
				else
				{
					((_003C_003Ec__DisplayClass25_0)(object)this).needLoop = false;
				}
			}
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
	private struct _003CTryOpenPackageUpdateTipsView_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PackageUpdateController _003C_003E4__this;

		public HotFixManager view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PackageUpdateController packageUpdateController = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						packageUpdateController.InitParam();
						packageUpdateController.HttpUpdateDelegate = DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(packageUpdateController.OnHttpUpdateCallBack));
						packageUpdateController.HttpUpdateDescDelegate = DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(packageUpdateController.OnHttpDescCallBack));
						UniTask val = packageUpdateController.OnGetPackageUpdateData(view);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryOpenPackageUpdateTipsView_003Ed__15>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(packageUpdateController.OnHttpUpdateCallBack));
					DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(packageUpdateController.OnHttpDescCallBack));
					packageUpdateController.HttpUpdateDelegate = null;
					packageUpdateController.HttpUpdateDescDelegate = null;
				}
				catch (Exception ex)
				{
					LauncherLog.Instance.ErrorWithStack(ex.Message, ex, default(ReadOnlySpan<(string, object)>));
				}
				finally
				{
					if (num < 0)
					{
						AppUtil.QuitGame("整包更新");
					}
				}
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

	private const string TAPPACKAGEID = "A1425";

	private const string CNIOS = "A1351";

	private const string GLOBALIOS = "A1725";

	private const string GLOBALANDROID = "A1723";

	private const string CNMAC = "A1475";

	private const string GLOBALMAC = "A1828";

	private const string CNOPENHARMONY = "A1529";

	private bool TapInitState;

	private FHttpResponseHandle? HttpUpdateDelegate;

	private FHttpResponseHandle? HttpUpdateDescDelegate;

	private FHttpResponseHandle? HttpParallelUpdateDelegate;

	private string ExtraParam = "";

	private string CurrentPackageId = "";

	private readonly Dictionary<string, string> PkgIdLinkMap = new Dictionary<string, string>
	{
		["A1351"] = "https://apps.apple.com/cn/app/%E9%B8%A3%E6%BD%AE/id6450693428",
		["A1725"] = "https://apps.apple.com/us/app/wuthering-waves/id6475033368",
		["A1723"] = "https://play.google.com/store/apps/details?id=com.kurogame.wutheringwaves.global",
		["A1475"] = "https://apps.apple.com/cn/app/%E9%B8%A3%E6%BD%AE/id6450693428",
		["A1828"] = "https://apps.apple.com/us/app/wuthering-waves/id6475033368"
	};

	private readonly string[] PlayStationPackageIdList = new string[4] { "A1768", "A1788", "A1801", "A1865" };

	private static PackageUpdateController? _instance;

	public static PackageUpdateController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PackageUpdateController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CTryOpenPackageUpdateTipsView_003Ed__15))]
	public UniTask TryOpenPackageUpdateTipsView(HotFixManager view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenPackageUpdateTipsView_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenPackageUpdateTipsView_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitParam()
	{
		string text = "";
		if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk())
		{
			text = UKuroSDKManager.GetPackageId();
		}
		else if (PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPackageId() != "")
		{
			text = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPackageId();
		}
		CurrentPackageId = text;
		ExtraParam = GetExtraParam();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("currentPackageId", text);
		buffer[1] = ("exParam", ExtraParam);
		instance.Info("整包配置", buffer);
	}

	private string GetExtraParam()
	{
		string packageConfigOrDefault = BaseConfigController.Instance.GetPackageConfigOrDefault("PatchVersion");
		string value = KuroApplication.IniPlatformName();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string publicValue = BaseConfigController.Instance.GetPublicValue("SdkArea");
		string value2 = LauncherLanguageLib.Instance.PackageLanguage ?? "";
		return $"packageId={CurrentPackageId}&platform={value}&appVersion={appVersion}&patchVersion={packageConfigOrDefault}&area={publicValue}&lang={value2}";
	}

	public void TryOpenParallelPackageUpdateUrl()
	{
		InitParam();
		HttpParallelUpdateDelegate = DelegateUtils.ToManualReleaseDelegate<FHttpResponseHandle>((Delegate)new Action<bool, int, string>(OnHttpParallelCallBack));
		OpenParallelPackageUpdateUrl();
	}

	private void TryOpenUrl(IUpdateUrl prefix, string extraParam, FHttpResponseHandle httpDelegate)
	{
		string text = prefix.MainUrl + "?" + extraParam;
		TMap<string, string> defaultHeader = UKuroHttp.GetDefaultHeader();
		UKuroHttp.Get(text, ref defaultHeader, httpDelegate, 0f);
	}

	private void OnHttpDescCallBack(bool state, int code, string data)
	{
		EntryJson cdnReturnConfigInfo = BaseConfigController.Instance.GetCdnReturnConfigInfo();
		OnHttpCallBack(cdnReturnConfigInfo.PackageUpdateDescUrl, ExtraParam, state, code, data);
	}

	private void OnHttpUpdateCallBack(bool state, int code, string data)
	{
		EntryJson cdnReturnConfigInfo = BaseConfigController.Instance.GetCdnReturnConfigInfo();
		OnHttpCallBack(cdnReturnConfigInfo.PackageUpdateUrl, ExtraParam, state, code, data);
	}

	private void OnHttpParallelCallBack(bool state, int code, string data)
	{
		EntryJson cdnReturnConfigInfo = BaseConfigController.Instance.GetCdnReturnConfigInfo();
		OnHttpCallBack(cdnReturnConfigInfo.PackageUpdateUrl, ExtraParam, state, code, data);
		DelegateUtils.ReleaseManualReleaseDelegate(new Action<bool, int, string>(OnHttpParallelCallBack));
		HttpParallelUpdateDelegate = null;
	}

	private void OnHttpCallBack(IUpdateUrl prefix, string extraParam, bool state, int code, string data)
	{
		if (code != 200)
		{
			string text = prefix.SubUrl + "?" + extraParam;
			LauncherLog.Instance.Info("打开链接", ("updateData!.descUrl", (object)text));
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenExternalUrl(text);
		}
		else
		{
			string text2 = prefix.MainUrl + "?" + extraParam;
			LauncherLog.Instance.Info("打开链接", ("updateData!.descUrl", (object)text2));
			PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenExternalUrl(text2);
		}
	}

	private void OpenParallelPackageUpdateUrl()
	{
		IUpdateUrl packageUpdateUrl = BaseConfigController.Instance.GetCdnReturnConfigInfo().PackageUpdateUrl;
		TryOpenUrl(packageUpdateUrl, ExtraParam, HttpParallelUpdateDelegate);
	}

	[AsyncStateMachine(typeof(_003COnGetPackageUpdateData_003Ed__25))]
	private UniTask OnGetPackageUpdateData(HotFixManager view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnGetPackageUpdateData_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnGetPackageUpdateData_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool PlayStationPackageIdListContains(string id)
	{
		for (int i = 0; i < PlayStationPackageIdList.Length; i++)
		{
			if (PlayStationPackageIdList[i] == id)
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CCheckIfHaveNewVersionAndShowTips_003Ed__27))]
	private UniTask CheckIfHaveNewVersionAndShowTips(HotFixManager view, bool canSelect, Action leftCallBack, Action rightCallBack, Action middleCallBack)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckIfHaveNewVersionAndShowTips_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj.canSelect = canSelect;
		obj.leftCallBack = leftCallBack;
		obj.rightCallBack = rightCallBack;
		obj.middleCallBack = middleCallBack;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckIfHaveNewVersionAndShowTips_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PackageUpdateController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PackageUpdateController()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
