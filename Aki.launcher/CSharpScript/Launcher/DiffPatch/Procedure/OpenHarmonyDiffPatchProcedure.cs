using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.DiffPatch.OH;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Procedure;

public class OpenHarmonyDiffPatchProcedure : MobileDiffPatchProcedure
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003C_002Dctor_003Eb__8_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpenHarmonyDiffPatchProcedure _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenHarmonyDiffPatchProcedure openHarmonyDiffPatchProcedure = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010b;
					}
					if (openHarmonyDiffPatchProcedure.ViewMgr == null)
					{
						goto IL_009b;
					}
					val2 = openHarmonyDiffPatchProcedure.ViewMgr.ShowDialog(false, "HotFixTipsTitle", "HotFix_OH_NearbyTransfer", null, null, "ConfirmText").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003C_002Dctor_003Eb__8_0_003Ed>(ref val2, ref this);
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
				goto IL_009b;
				IL_010b:
				val.GetResult();
				goto end_IL_000e;
				IL_009b:
				AppUtil.QuitGame("Nearby Receive Complete");
				if (openHarmonyDiffPatchProcedure.ViewMgr != null)
				{
					UniTask val3 = openHarmonyDiffPatchProcedure.ViewMgr.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003C_002Dctor_003Eb__8_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_010b;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAfterResolveManifests_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpenHarmonyDiffPatchProcedure _003C_003E4__this;

		public DiffUpdate update;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenHarmonyDiffPatchProcedure openHarmonyDiffPatchProcedure = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LauncherLog.Instance.Info("OpenHarmony OnAfterResolveManifests", default(ReadOnlySpan<(string, object)>));
					UniTask val = openHarmonyDiffPatchProcedure.PresetConsumer.ConsumeAfterManifest(update, openHarmonyDiffPatchProcedure.ViewMgr, openHarmonyDiffPatchProcedure.bActiveIsLauncher);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAfterResolveManifests_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateResource_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public OpenHarmonyDiffPatchProcedure _003C_003E4__this;

		public DiffUpdate update;

		public bool bIsLauncher;

		public bool bUseBgDownload;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpenHarmonyDiffPatchProcedure openHarmonyDiffPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					openHarmonyDiffPatchProcedure.ActiveUpdate = update;
					openHarmonyDiffPatchProcedure.bActiveIsLauncher = bIsLauncher;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = ((MobileDiffPatchProcedure)openHarmonyDiffPatchProcedure).UpdateResource(bUseBgDownload, update, bIsLauncher).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__10>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						openHarmonyDiffPatchProcedure.ActiveUpdate = null;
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

	private const int NearbyStateReceiveFinish = 6;

	private readonly OHPresetResourceConsumer PresetConsumer = new OHPresetResourceConsumer();

	private readonly Action<int> TransferCb;

	private UOHNearbyNotify NearbyNotify;

	private FKuroNearbyTransferEvent TransferEvent;

	private DiffUpdate ActiveUpdate;

	private bool bActiveIsLauncher;

	private bool bFinishHandled;

	public OpenHarmonyDiffPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
		: base(pathMisc, viewMgr)
	{
		LauncherLog.Instance.Info("Create OpenHarmony DiffPatchProcedure", default(ReadOnlySpan<(string, object)>));
		NearbyQuitGate.SetPresenter([AsyncStateMachine(typeof(_003C_003C_002Dctor_003Eb__8_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003C_002Dctor_003Eb__8_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003C_002Dctor_003Eb__8_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		NearbyNotify = UOHNearbyNotifyLib.GetNotify();
		TransferCb = (int state) =>
		{
			if (state == 6)
			{
				OnNearbyReceiveFinish();
			}
		};
		if (NearbyNotify != null)
		{
			TransferEvent = NearbyNotify.OnTransferEvent;
			TransferEvent.Add(TransferCb);
			if (NearbyNotify.GetLastTransferState() == 6)
			{
				OnNearbyReceiveFinish();
			}
		}
	}

	private void OnNearbyReceiveFinish()
	{
		if (!bFinishHandled)
		{
			bFinishHandled = true;
			LauncherLog.Instance.Info("NotifyNearbyReceiveComplete", default(ReadOnlySpan<(string, object)>));
			NearbyQuitGate.Trip();
			ActiveUpdate?.Stop();
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateResource_003Ed__10))]
	public override UniTask<bool> UpdateResource(bool bUseBgDownload, DiffUpdate update, bool bIsLauncher)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResource_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bUseBgDownload = bUseBgDownload;
		obj.update = update;
		obj.bIsLauncher = bIsLauncher;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResource_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnAfterResolveManifests_003Ed__11))]
	protected override UniTask OnAfterResolveManifests(DiffUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnAfterResolveManifests_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAfterResolveManifests_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CleanupPresetResources()
	{
		LauncherLog.Instance.Info("OpenHarmony CleanupPresetResources", default(ReadOnlySpan<(string, object)>));
		if (NearbyNotify != null)
		{
			FKuroNearbyTransferEvent transferEvent = TransferEvent;
			if (transferEvent != null)
			{
				transferEvent.Remove(TransferCb);
			}
			TransferEvent = null;
			NearbyNotify = null;
		}
		PresetConsumer.Cleanup();
	}

	public override void PreComplete()
	{
		base.PreComplete();
		VersionItem versionItem = RemoteInfo.Instance?.NewConfig?.ResVersions.GetValueOrDefault("resource");
		if (versionItem != null)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.OH_Preset_Version, versionItem.Version);
		}
	}
}
