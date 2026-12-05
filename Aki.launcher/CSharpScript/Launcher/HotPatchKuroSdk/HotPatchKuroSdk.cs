using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class HotPatchKuroSdk : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPushReportMsgTrySendReport_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SdkReportData reportData;

		public HotPatchKuroSdk _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchKuroSdk hotPatchKuroSdk = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (!(reportData.GetEventName() == ""))
				{
					if (hotPatchKuroSdk.InitPromise != null)
					{
						UniTask task = hotPatchKuroSdk.InitPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPushReportMsgTrySendReport_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_008e;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				UKuroSDKManager.LogMarketingEvent(reportData.GetReportString());
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				goto IL_0095;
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

	private const string USESDK = "1";

	private UniTaskCompletionSource? InitPromise;

	private static HotPatchKuroSdk? _instance;

	public static HotPatchKuroSdk Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatchKuroSdk();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool GetIfGlobalSdk()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	public bool CanUseSdk()
	{
		if (UKuroStaticLibrary.IsModuleLoaded("KuroSDK") && BaseConfigController.Instance.GetPublicValue("UseSDK") == "1")
		{
			return true;
		}
		return false;
	}

	public void Init()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		LauncherSdk.Init();
		if (!CanUseSdk())
		{
			HotPatchKuroTdm.Init();
			return;
		}
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		InitPromise = tcs;
		if (UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			InitSdk(() =>
			{
				tcs.TrySetResult();
			});
			ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.Logo, null));
		}
		else
		{
			tcs.TrySetResult();
		}
	}

	private void InitSdk(Action resolve)
	{
		if (!CanUseSdk())
		{
			resolve?.Invoke();
			return;
		}
		UKuroSDKManager.Start();
		if (UKuroSDKManager.GetSdkInitState())
		{
			LauncherLog.Instance.Info("SDK初始化已完成，无需再次初始化", default(ReadOnlySpan<(string, object)>));
			HotPatchKuroTdm.Init();
			resolve?.Invoke();
			return;
		}
		Action<bool> cb = null;
		cb = (bool result) =>
		{
			UKuroSDKManager.Get().InitDelegate.Remove(cb);
			LauncherLog.Instance.Debug("SDK初始化完成", default(ReadOnlySpan<(string, object)>));
			HotPatchKuroTdm.Init();
			resolve?.Invoke();
		};
		UKuroSDKManager.Get().InitDelegate.Add(cb);
		UKuroSDKManager.DoInitSdkProcedure();
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExitDelegate).Clear();
		UKuroSDKManager.Get().ExitDelegate.Add((Action)(() =>
		{
			LauncherLog.Instance.Debug("HotPatchKuroSdk KuroSDKManager.Get()!.ExitDelegate Call", default(ReadOnlySpan<(string, object)>));
			KuroApplication.ExitWithReason(isForce: false, "SDK");
		}));
	}

	public void ReportEvent(SdkReportData? data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (data != null && CanUseSdk())
		{
			PushReportMsgTrySendReport(data);
		}
	}

	[AsyncStateMachine(typeof(_003CPushReportMsgTrySendReport_003Ed__7))]
	private UniTask PushReportMsgTrySendReport(SdkReportData reportData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPushReportMsgTrySendReport_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reportData = reportData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPushReportMsgTrySendReport_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public string GetChannelId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetChannelId();
		}
		if (!CanUseSdk())
		{
			return "";
		}
		return UKuroSDKManager.GetChannelId();
	}

	public string GetPackageId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetPackageId();
		}
		if (!CanUseSdk())
		{
			return "";
		}
		return UKuroSDKManager.GetPackageId();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatchKuroSdk? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatchKuroSdk()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
