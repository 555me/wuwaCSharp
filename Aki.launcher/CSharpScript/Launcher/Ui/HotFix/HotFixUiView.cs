using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Launcher.Action;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.PlayerInput;
using CSharpScript.Launcher.Ui.SdkView;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixUiView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int ContainerItem = 0;

		public const int VersionText = 1;

		public const int ProgressBarBg = 2;

		public const int ProgressBar = 3;

		public const int ProgressText = 4;

		public const int BottomText = 5;

		public const int Logo = 6;

		public const int SpeedText = 7;

		public const int PatchText = 8;

		public const int ButtonRepair = 9;

		public const int ButtonMask = 10;

		public const int RepairText = 11;

		public const int ButtonNotice = 12;

		public const int NoticeText = 13;

		public const int ButtonExit = 14;

		public const int ExitText = 15;

		public const int ButtonLogOut = 16;

		public const int LogOutText = 17;

		public const int ButtonLoginIn = 18;

		public const int LoginInText = 19;

		public const int PopUi = 100;

		public const int ToolPop = 101;

		public const int DownLoadPop = 102;

		public const int FreeSpaceTipsPop = 103;

		public const int ClearSubPackagePop = 104;

		public const int ChangeTierPop = 105;

		public const int LogUploadProgress = 106;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public HotFixChangeTierPopupView changeTierPop;

		internal void _003CLoadResourceAsync_003Eb__0(EResUpdateType resDownLoadType, ETier oldTier, ETier newTier)
		{
			changeTierPop.ShowChangeTier(resDownLoadType, oldTier, newTier);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public Dictionary<string, string> logoDataMap;

		public UniTaskCompletionSource tcs;

		public HotFixUiView _003C_003E4__this;

		public UniTaskCompletionSource tcs2;

		internal void _003CLoadHotFixLogo_003Eb__0(UDataTable? prefabAsset, string path)
		{
			logoDataMap = LaunchUtil.GetDataTableMap(prefabAsset, "Path");
			tcs.TrySetResult();
		}

		internal void _003CLoadHotFixLogo_003Eb__1(UTexture? prefabAsset, string p)
		{
			((UUITextureBase)_003C_003E4__this.GetTexture(6)).SetTexture(prefabAsset);
			tcs2.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHide_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixUiView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixUiView hotFixUiView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					hotFixUiView.SequencePlayer.StopSequence("Start", toLastFrame: true);
					hotFixUiView.SequencePlayer.PlaySequence("Close", () =>
					{
						tcs.TrySetResult();
					});
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHide_003Ed__63>(ref val, ref this);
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
	private struct _003CInitAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixUiView _003C_003E4__this;

		public UObject worldContext;

		private Awaiter _003C_003Eu__1;

		private Awaiter<AActor> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Expected Obj, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixUiView hotFixUiView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<AActor> val2;
				switch (num)
				{
				default:
					hotFixUiView.WorldContext = worldContext;
					val3 = UniTask.WhenAll(new UniTask[3]
					{
						HotPatchEventSystem.Instance.InitRuntimeEventSystemActor(worldContext),
						HotPatchInputManager.Instance.Init(worldContext),
						UniTask<AActor>.op_Implicit(LaunchUtil.LoadResourceAsync("/Game/Aki/UI/Module/HotFix/Prefab/ScreenSpaceUIRoot.ScreenSpaceUIRoot", hotFixUiView.WorldContext, null, hotFixUiView.OnUiRootLoadCallback, "Launch.Ui"))
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00e4;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_016c:
					val2.GetResult();
					val3 = hotFixUiView.LoadResourceAsync(worldContext);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_00e4:
					val.GetResult();
					val2 = LaunchUtil.LoadResourceAsync("/Game/Aki/UI/Module/HotFix/Prefab/UiView_HotFix.UiView_HotFix", hotFixUiView.WorldContext, hotFixUiView.UiRoot.RootComponent, hotFixUiView.OnViewLoadCallback, "Launch.Ui").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitAsync_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_016c;
				}
				val.GetResult();
				hotFixUiView.TickManager = new UKuroTickManager((UnrealUObject)(object)hotFixUiView.WorldContext, "HotFixUiTickManager", (EObjectFlags)0);
				hotFixUiView.OnShow();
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
	private struct _003CLoadHotFixLogo_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixUiView _003C_003E4__this;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask task;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ae;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.logoDataMap = new Dictionary<string, string>();
					_003C_003E8__1.tcs = new UniTaskCompletionSource();
					LauncherResourceLib.Instance.LoadAsync<UDataTable>("/Game/Aki/HotPatch/Splash/SplashTable.SplashTable", (Action<UDataTable?, string>)((UDataTable? prefabAsset, string path) =>
					{
						_003C_003E8__1.logoDataMap = LaunchUtil.GetDataTableMap(prefabAsset, "Path");
						_003C_003E8__1.tcs.TrySetResult();
					}), 0, "Launch.Ui");
					task = _003C_003E8__1.tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadHotFixLogo_003Ed__17>(ref val, ref this);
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
				if (!_003C_003E8__1.logoDataMap.TryGetValue("WutheringWave_" + LauncherLanguageLib.Instance.PackageLanguage, out string value))
				{
					value = _003C_003E8__1.logoDataMap.GetValueOrDefault("WutheringWave_en");
				}
				_003C_003E8__1.tcs2 = new UniTaskCompletionSource();
				LauncherResourceLib.Instance.LoadAsync<UTexture>(value, (Action<UTexture?, string>)((UTexture? prefabAsset, string p) =>
				{
					((UUITextureBase)_003C_003E8__1._003C_003E4__this.GetTexture(6)).SetTexture(prefabAsset);
					_003C_003E8__1.tcs2.TrySetResult();
				}), 0, "Launch.Ui");
				task = _003C_003E8__1.tcs2.Task;
				val = task.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadHotFixLogo_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_01ae;
				IL_01ae:
				val.GetResult();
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
	private struct _003CLoadResourceAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixUiView _003C_003E4__this;

		public UObject worldContext;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private HotFixDownLoadView _003CdownLoadView_003E5__2;

		private Awaiter<HotFixPopupUiView> _003C_003Eu__1;

		private Awaiter<HotFixToolWindowView> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private Awaiter<HotFixDownLoadView> _003C_003Eu__4;

		private Awaiter<HotFixDownLoadFreeSpaceTipsView> _003C_003Eu__5;

		private Awaiter<HotFixDownSubPackageDownLoadMobileClearPopView> _003C_003Eu__6;

		private Awaiter<HotFixChangeTierPopupView> _003C_003Eu__7;

		private Awaiter<LauncherLogUploadView> _003C_003Eu__8;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_0526: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixUiView hotFixUiView = _003C_003E4__this;
			try
			{
				Awaiter<HotFixPopupUiView> val8;
				Awaiter<HotFixToolWindowView> val7;
				Awaiter val;
				Awaiter<HotFixDownLoadView> val6;
				Awaiter<HotFixDownLoadFreeSpaceTipsView> val5;
				Awaiter<HotFixDownSubPackageDownLoadMobileClearPopView> val4;
				Awaiter<HotFixChangeTierPopupView> val3;
				Awaiter<LauncherLogUploadView> val2;
				HotFixDownLoadFreeSpaceTipsView result;
				HotFixPopupUiView result2;
				LauncherLogUploadView result3;
				UniTask val9;
				HotFixToolWindowView result4;
				HotFixDownSubPackageDownLoadMobileClearPopView result5;
				HotFixChangeTierPopupView result6;
				HotFixDownLoadView result7;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					val8 = hotFixUiView.AttachElementAsyncFromPath<HotFixPopupUiView>(100, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_HotFixPopup.UiView_HotFixPopup").GetAwaiter();
					if (!val8.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val8;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixPopupUiView>, _003CLoadResourceAsync_003Ed__15>(ref val8, ref this);
						return;
					}
					goto IL_00a9;
				case 0:
					val8 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				case 1:
					val7 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018f;
				case 3:
					val6 = _003C_003Eu__4;
					_003C_003Eu__4 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f8;
				case 4:
					val5 = _003C_003Eu__5;
					_003C_003Eu__5 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a0;
				case 5:
					val4 = _003C_003Eu__6;
					_003C_003Eu__6 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0333;
				case 6:
					val = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ae;
				case 7:
					val3 = _003C_003Eu__7;
					_003C_003Eu__7 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0417;
				case 8:
					val2 = _003C_003Eu__8;
					_003C_003Eu__8 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04ce;
				case 9:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02a0:
					result = val5.GetResult();
					hotFixUiView.SetFreeSpaceTipsPopActive(value: false);
					result.SetDownLoadActiveCallBack = hotFixUiView.SetDownLoadActive;
					result.SetClearSubPackagePopActiveCallBack = hotFixUiView.SetClearSubPackagePopActive;
					val4 = hotFixUiView.AttachElementAsyncFromPath<HotFixDownSubPackageDownLoadMobileClearPopView>(104, "/Game/Aki/UI/Module/HotFix/Prefab/UiItem_ResourceCleanup.UiItem_ResourceCleanup").GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__6 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixDownSubPackageDownLoadMobileClearPopView>, _003CLoadResourceAsync_003Ed__15>(ref val4, ref this);
						return;
					}
					goto IL_0333;
					IL_00a9:
					result2 = val8.GetResult();
					hotFixUiView.HotFixPopupView = result2;
					hotFixUiView.SetConfirmationItemActive(value: false);
					val7 = hotFixUiView.AttachElementAsyncFromPath<HotFixToolWindowView>(101, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_ToolPopup.UiView_ToolPopup").GetAwaiter();
					if (!val7.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val7;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixToolWindowView>, _003CLoadResourceAsync_003Ed__15>(ref val7, ref this);
						return;
					}
					goto IL_0121;
					IL_04ce:
					result3 = val2.GetResult();
					hotFixUiView.LogUploadProgressView = result3;
					hotFixUiView.SetLogUploadProgressActive(value: false);
					val9 = hotFixUiView.LoadHotFixLogo();
					val = val9.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadResourceAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0121:
					result4 = val7.GetResult();
					hotFixUiView.SetToolWindowActive(value: false);
					val9 = result4.LoadAsync(worldContext);
					val = val9.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadResourceAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_018f;
					IL_0333:
					result5 = val4.GetResult();
					hotFixUiView.SetClearSubPackagePopActive(value: false);
					result5.ShowConfirmBox = hotFixUiView.ShowClearSubPackagePopConfirmBox;
					val9 = result5.OnInitTipsView();
					val = val9.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadResourceAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_03ae;
					IL_018f:
					val.GetResult();
					val6 = hotFixUiView.AttachElementAsyncFromPath<HotFixDownLoadView>(102, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_Download.UiView_Download").GetAwaiter();
					if (!val6.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__4 = val6;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixDownLoadView>, _003CLoadResourceAsync_003Ed__15>(ref val6, ref this);
						return;
					}
					goto IL_01f8;
					IL_0417:
					result6 = val3.GetResult();
					_003C_003E8__1.changeTierPop = result6;
					hotFixUiView.SetChangeTierPopActive(value: false);
					_003C_003E8__1.changeTierPop.SetDownLoadActiveCallBack = hotFixUiView.SetDownLoadActive;
					_003CdownLoadView_003E5__2.ShowChangeTierPopupCallBack = (EResUpdateType resDownLoadType, ETier oldTier, ETier newTier) =>
					{
						_003C_003E8__1.changeTierPop.ShowChangeTier(resDownLoadType, oldTier, newTier);
					};
					val2 = hotFixUiView.AttachElementAsyncFromPath<LauncherLogUploadView>(106, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_LogUploadProgress.UiView_LogUploadProgress").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__8 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<LauncherLogUploadView>, _003CLoadResourceAsync_003Ed__15>(ref val2, ref this);
						return;
					}
					goto IL_04ce;
					IL_01f8:
					result7 = val6.GetResult();
					_003CdownLoadView_003E5__2 = result7;
					_003CdownLoadView_003E5__2.SetFreeSpaceTipsPopActiveCallBack = hotFixUiView.SetFreeSpaceTipsPopActive;
					_003CdownLoadView_003E5__2.SetClearSubPackagePopActiveCallBack = hotFixUiView.SetClearSubPackagePopActive;
					hotFixUiView.SetDownLoadActive(value: false);
					val5 = hotFixUiView.AttachElementAsyncFromPath<HotFixDownLoadFreeSpaceTipsView>(103, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_DownloadMemory.UiView_DownloadMemory").GetAwaiter();
					if (!val5.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__5 = val5;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixDownLoadFreeSpaceTipsView>, _003CLoadResourceAsync_003Ed__15>(ref val5, ref this);
						return;
					}
					goto IL_02a0;
					IL_03ae:
					val.GetResult();
					val3 = hotFixUiView.AttachElementAsyncFromPath<HotFixChangeTierPopupView>(105, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_HotFixPopup.UiView_HotFixPopup").GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__7 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixChangeTierPopupView>, _003CLoadResourceAsync_003Ed__15>(ref val3, ref this);
						return;
					}
					goto IL_0417;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CdownLoadView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CdownLoadView_003E5__2 = null;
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
	private struct _003CShowProtocolView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixUiView _003C_003E4__this;

		public SdkProtocolViewData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixUiView hotFixUiView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotFixUiView.ProtocolView = new SdkProtocolView();
					hotFixUiView.ProtocolView.SetViewData(data);
					UniTask val = hotFixUiView.ProtocolView.Init(hotFixUiView.WorldContext, hotFixUiView.UiRoot.RootComponent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowProtocolView_003Ed__14>(ref val2, ref this);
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

	protected AActor? UiRoot;

	protected UObject? WorldContext;

	private HotFixListenDeviceSwitchText? ProgressText;

	private UUIText? PatchText;

	private UUIText? SpeedText;

	private UUITexture? ProgressBar;

	private UKuroTickManager? TickManager;

	private SdkProtocolView? ProtocolView;

	private HotFixPopupUiView? HotFixPopupView;

	private LauncherLogUploadView? LogUploadProgressView;

	private const string LogoName = "WutheringWave_";

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__12))]
	public UniTask InitAsync(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetProtocolViewViewState(bool state)
	{
		ProtocolView?.SetActive(state);
	}

	[AsyncStateMachine(typeof(_003CShowProtocolView_003Ed__14))]
	public UniTask ShowProtocolView(SdkProtocolViewData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowProtocolView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowProtocolView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadResourceAsync_003Ed__15))]
	protected UniTask LoadResourceAsync(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadResourceAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadResourceAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetChangeTierPopActive(bool value)
	{
		GetElement<HotFixChangeTierPopupView>(105).SetActive(value);
	}

	[AsyncStateMachine(typeof(_003CLoadHotFixLogo_003Ed__17))]
	private UniTask LoadHotFixLogo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHotFixLogo_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHotFixLogo_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetButton(12).OnClickCallBack.Bind((Action)OnBtnNoticeClick);
		GetButton(18).OnClickCallBack.Bind((Action)OnBtnLoginClick);
		GetButton(14).OnClickCallBack.Bind((Action)OnBtnExitClick);
		GetButton(16).OnClickCallBack.Bind((Action)OnBtnLogOutClick);
		SetLogOutButtonActive(bEnable: false);
		SetExitButtonActive(bEnable: false);
		SetLoginInButtonActive(bEnable: false);
	}

	protected override void OnBeforeDestroy()
	{
		if (TickManager != null)
		{
			TickManager = null;
		}
		if (ProgressText != null)
		{
			ProgressText.RemoveGamepadChange();
			ProgressText = null;
		}
		if (PatchText != null)
		{
			PatchText = null;
		}
		if (SpeedText != null)
		{
			SpeedText = null;
		}
		if (ProgressBar != null)
		{
			ProgressBar = null;
		}
		((FScriptDelegate)GetButton(12).OnClickCallBack).Unbind();
	}

	private void OnUiRootLoadCallback(AActor actor)
	{
		UiRoot = actor;
	}

	private void OnViewLoadCallback(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
		SetContainerItemActive(value: false);
	}

	protected override void OnShow()
	{
		if (ProgressText == null)
		{
			Dictionary<string, (string, actionMappings)> gamepadDataMap = new Dictionary<string, (string, actionMappings)> { ["DownloadContinue"] = ("Ps5_Cilck_Continue", actionMappings.手柄右边下键) };
			ProgressText = new HotFixListenDeviceSwitchText(GetText(4), gamepadDataMap);
			ProgressText.AddGamepadChange();
		}
		PatchText = GetText(8);
		SpeedText = GetText(7);
		ProgressBar = GetTexture(3);
		ShowAppInfoText(WorldContext);
		SetRepairButtonText("PatchClearbutton");
		SetRepairButtonEnable(bEnable: false);
		SetRepairButtonCallBack(() =>
		{
			SetToolWindowActive(value: true);
		});
		HotFixManager.SetLocalText(GetText(13), "Notice_Btn_Text");
		HotFixManager.SetLocalText(GetText(15), "Exit_Btn_Text");
		HotFixManager.SetLocalText(GetText(17), "Exchange_Btn_Text");
		HotFixManager.SetLocalText(GetText(19), "SignIn_Btn_Text");
		SetNoticeBtnActive(!CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform());
	}

	public void SetContainerItemActive(bool value)
	{
		UUIItem item = GetItem(0);
		if (value && value != item.IsUIActiveSelf())
		{
			SequencePlayer.PlaySequence("Start");
		}
		GetItem(0).SetUIActive(value);
	}

	public void UpdateProgressRate(float rate)
	{
		SetProgressActive(value: true);
		ProgressBar.SetFillAmount(rate);
	}

	public void SetProgressActive(bool value)
	{
		((UUIItem)GetTexture(2)).SetUIActive(value);
		((UUIItem)ProgressBar).SetUIActive(value);
	}

	public void SetConfirmationItemActive(bool value)
	{
		GetElement<HotFixPopupUiView>(100).SetActive(value);
	}

	public void SetToolWindowActive(bool value)
	{
		GetElement<HotFixToolWindowView>(101).SetActive(value);
		LauncherLog.Instance.Info("SetToolWindowActive", ("value", (object)value));
	}

	public void SetDownLoadActive(bool value)
	{
		GetElement<HotFixDownLoadView>(102).SetActive(value);
		LauncherLog.Instance.Info("SetDownLoadActive", ("value", (object)value));
	}

	public void SetFreeSpaceTipsPopActive(bool value)
	{
		GetElement<HotFixDownLoadFreeSpaceTipsView>(103).SetActive(value);
		LauncherLog.Instance.Info("SetHotFixDownLoadFreeSpaceTipsViewActive", ("value", (object)value));
	}

	private void SetClearSubPackagePopActive(bool value, Action? onCloseCallBack = null)
	{
		LauncherLog.Instance.Info("HotFixDownSubPackageDownLoadMobileClearPopView", ("value", (object)value));
		HotFixDownSubPackageDownLoadMobileClearPopView element = GetElement<HotFixDownSubPackageDownLoadMobileClearPopView>(104);
		if (value && onCloseCallBack != null)
		{
			ETier? clearResourceQualityTier = GetElement<HotFixDownLoadView>(102).GetClearResourceQualityTier();
			if (clearResourceQualityTier.HasValue)
			{
				ETier restoreTier = HotFixManager.LocalResourceQualityTier;
				ResourceDiffUpdaterManager.Instance.SwitchResTier(clearResourceQualityTier);
				element.OnCloseCallBack = () =>
				{
					ResourceDiffUpdaterManager.Instance.SwitchResTier(restoreTier);
					onCloseCallBack();
				};
			}
			else
			{
				element.OnCloseCallBack = onCloseCallBack;
			}
		}
		element.SetActive(value);
	}

	private void ShowClearSubPackagePopConfirmBox(Action onConfirmBox)
	{
		LauncherLog.Instance.Info("ShowClearSubPackagePopConfirmBox", default(ReadOnlySpan<(string, object)>));
		SetConfirmationItemActive(value: true);
		SetConfirmationTitle("HotFixTipsTitle");
		SetConfirmationContent("HotFixSubPackageClearConfirmContent");
		SetConfirmationLeftButtonActive(value: true);
		SetConfirmationLeftButtonText("HotFixCancel");
		SetConfirmationLeftButtonCallBack(() =>
		{
			SetConfirmationItemActive(value: false);
			SetClearSubPackagePopActive(value: true);
		});
		SetConfirmationMiddleButtonActive(value: false);
		SetConfirmationRightButtonActive(value: true);
		SetConfirmationRightButtonText("ConfirmText");
		SetConfirmationRightButtonCallBack(() =>
		{
			SetConfirmationItemActive(value: false);
			onConfirmBox();
		});
		SetConfirmationCloseButtonActive(value: true);
		SetConfirmationCloseButtonCallBack(() =>
		{
			SetConfirmationItemActive(value: false);
			SetClearSubPackagePopActive(value: true);
		});
	}

	public void SetNoticeBtnActive(bool value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(13)).SetUIActive(value);
		((UUISelectableComponent)GetButton(12)).SetSelfInteractive(value);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(value);
	}

	public void SetProgressLeftTips(string tableId, params string[] args)
	{
		ProgressText.SetLocalText(tableId, args);
		PatchText.SetText("", true);
		SpeedText.SetText("", true);
	}

	public void SetProgressLeftTipsEmpty()
	{
		ProgressText.SetEmptyText();
		PatchText.SetText("", true);
		SpeedText.SetText("", true);
	}

	public void SetProgressText(string tableId, params string[] args)
	{
		ProgressText.SetLocalText(tableId, args);
	}

	public void SetPatchText(string tableId, params string[] args)
	{
		HotFixManager.SetLocalText(PatchText, tableId, args);
	}

	public void SetSpeedText(string tableId, params string[] args)
	{
		HotFixManager.SetLocalText(SpeedText, tableId, args);
	}

	public void SetProgressLeftActive(bool value)
	{
		ProgressText.SetUiActive(value);
		((UUIItem)PatchText).SetUIActive(value);
		((UUIItem)SpeedText).SetUIActive(value);
	}

	public void SetProgressRightTips(string tableId)
	{
		HotFixManager.SetLocalText(GetText(5), tableId);
	}

	public void SetProgressRightActive(bool value)
	{
		((UUIItem)GetText(5)).SetUIActive(value);
	}

	public void SetConfirmationTitle(string tableId)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationTitle(tableId);
	}

	public void SetConfirmationContent(string tableId, params string[] args)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationContent(tableId, args);
	}

	public void SetConfirmationLeftButtonCallBack(Action callback)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationLeftButtonCallBack(callback);
	}

	public void SetConfirmationRightButtonCallBack(Action callback)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationRightButtonCallBack(callback);
	}

	public void SetConfirmationLeftButtonText(string? tableId)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationLeftButtonText(tableId);
	}

	public void SetConfirmationRightButtonText(string? tableId)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationRightButtonText(tableId);
	}

	public void SetConfirmationLeftButtonActive(bool value)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationLeftButtonActive(value);
	}

	public void SetConfirmationRightButtonActive(bool value)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationRightButtonActive(value);
	}

	public void SetConfirmationMiddleButtonCallBack(Action callback)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationMiddleButtonCallBack(callback);
	}

	public void SetConfirmationMiddleButtonText(string? tableId)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationMiddleButtonText(tableId);
	}

	public void SetConfirmationMiddleButtonActive(bool value)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationMiddleButtonActive(value);
	}

	public void SetConfirmationCloseButtonCallBack(Action callback)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationCloseButtonCallBack(callback);
	}

	public void SetConfirmationCloseButtonActive(bool value)
	{
		GetElement<HotFixPopupUiView>(100).SetConfirmationCloseButtonActive(value);
	}

	public void SetMaskButtonCallBack(Action callback)
	{
		((FScriptDelegate)GetButton(10).OnClickCallBack).Unbind();
		GetButton(10).OnClickCallBack.Bind(callback);
	}

	public void SetRepairButtonText(string tableId)
	{
		HotFixManager.SetLocalText(GetText(11), tableId);
	}

	public void SetRepairButtonEnable(bool bEnable)
	{
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(bEnable);
	}

	public void SetLoginInButtonActive(bool bEnable)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(bEnable);
	}

	public void SetExitButtonActive(bool bEnable)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(bEnable);
	}

	public void SetLogOutButtonActive(bool bEnable)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(bEnable);
	}

	public void SetRepairButtonCallBack(Action callback)
	{
		((FScriptDelegate)GetButton(9).OnClickCallBack).Unbind();
		GetButton(9).OnClickCallBack.Bind(callback);
	}

	public bool GetLoginButtonActive()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return ((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().IsUIActiveSelf();
	}

	public void ShowAppInfoText(UObject worldContext)
	{
		GetText(1).SetText(UCSharpBlueprintFunctionLibrary.HasCSharpEnvironmentInitialized() ? (BaseConfigController.Instance.GetVersionString() + " *") : (BaseConfigController.Instance.GetVersionString() ?? ""), true);
	}

	[AsyncStateMachine(typeof(_003CHide_003Ed__63))]
	public UniTask Hide()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHide_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHide_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Destroy()
	{
		base.Destroy();
		if (UiRoot != null)
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(UiRoot, true);
			UiRoot = null;
		}
		HotPatchInputManager.Instance.Destroy();
		HotPatchEventSystem.Instance.Destroy();
		if (WorldContext != null)
		{
			WorldContext = null;
		}
	}

	public void RefreshLoginStateOnLoginSuccess()
	{
		ShowSdkLogInState();
	}

	public void RefreshLoginStateBeforeLogin()
	{
		ShowSdkLogOutState();
	}

	private void OnBtnNoticeClick()
	{
		HotFixManager.ShowNoticeWindowByUser();
	}

	public void OnBtnLoginClick()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("HotFixView OnBtnLoginClick", default(ReadOnlySpan<(string, object)>));
		HotFixManager.SdkLogin(RefreshLoginStateOnLoginSuccess, isFormView: true);
	}

	private void OnBtnExitClick()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("HotFixView OnBtnExitClick", default(ReadOnlySpan<(string, object)>));
		UKuroSDKEventType val = (UKuroSDKEventType)5;
		UKuroSDKManager.KuroSDKEvent(ref val, "");
	}

	private void OnBtnLogOutClick()
	{
		LauncherLog.Instance.Warn("HotFixView OnBtnLogOutClick,不应该触发", default(ReadOnlySpan<(string, object)>));
	}

	private void ShowSdkLogOutState()
	{
		LauncherLog.Instance.Info("HotFixView ShowSdkLogOutState", default(ReadOnlySpan<(string, object)>));
		if (LauncherSdk.canUseSdk() && !CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			SetLoginInButtonActive(bEnable: true);
		}
		SetExitButtonActive(bEnable: false);
		SetLogOutButtonActive(bEnable: false);
	}

	private void ShowSdkLogInState()
	{
		LauncherLog.Instance.Info("HotFixView ShowSdkLogInState", default(ReadOnlySpan<(string, object)>));
		SetLoginInButtonActive(bEnable: false);
	}

	public void SetUploadLogToggleActive(bool active)
	{
		HotFixPopupView?.SetUploadLogToggleActive(active);
	}

	public bool GetUploadLogToggleOn()
	{
		return HotFixPopupView?.GetUploadLogToggleOn() ?? false;
	}

	public void SetLogUploadProgressActive(bool value)
	{
		LogUploadProgressView?.SetActive(value);
	}

	public LauncherLogUploadView? GetLogUploadProgressView()
	{
		return LogUploadProgressView;
	}
}
