using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportCore : TeleportContextHolder
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				UniTask val2;
				if (!GameModeController.Instance.IsInInstance() || GameModeModel.Instance.UseWorldPartition)
				{
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckVoxelStreamingStart;
					val2 = teleportCore.TeleportContext.TeleportStreamingHelper.CheckLiveLocationStreamingCompleted(isVoxel: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_011f:
				val.GetResult();
				GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckStreamingEnd;
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
				GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckVoxelStreamingEnd;
				GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckStreamingStart;
				val2 = teleportCore.TeleportContext.TeleportStreamingHelper.CheckLiveLocationStreamingCompleted();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed>(ref val, ref this);
					return;
				}
				goto IL_011f;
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
	private struct _003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Invalid comparison between Unknown and I4
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			bool result;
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
						goto IL_01b2;
					}
					string clientReason = teleportCore.TeleportContext.ClientReason;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("原因", teleportCore.TeleportContext.ServerReason);
					buffer[1] = ("Reason", clientReason);
					instance.Info((ELogModule)203, (ELogAuthor)80, "伪传送: 开始", (ReadOnlySpan<(string, object)>)buffer);
					CharacterModel.Instance.ExitAllSelfCenteredMode();
					TeleportModel.Instance.IsSkillBlocked = true;
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 慢放解除", new ReadOnlySpan<(string, object)>(("Reason", (object)clientReason)));
					if ((int)teleportCore.TeleportContext.ServerReason.GetValueOrDefault() != 4)
					{
						goto IL_014f;
					}
					val2 = teleportCore.TeleportContext.TeleportTransitionHelper.WaitTeleportTransition().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed>(ref val2, ref this);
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
				goto IL_014f;
				IL_01b2:
				val.GetResult();
				teleportCore.EmitTeleportCompleteEvent();
				result = true;
				goto end_IL_000e;
				IL_014f:
				TeleportModel.Instance.IsSkillBlocked = false;
				UniTask val3 = teleportCore.WaitServerResponse();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed>(ref val, ref this);
					return;
				}
				goto IL_01b2;
				end_IL_000e:;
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
	private struct _003C_003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if ((int)teleportCore.TeleportContext.ServerReason.GetValueOrDefault() != 14)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 更新载具状态(开始)", default(ReadOnlySpan<(string, object)>));
					UniTask val2 = VehicleController.Instance.UpdatePlayerVehiclePerform();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 无需更新载具状态", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00a9:
				val.GetResult();
				Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 更新载具状态(完成)", default(ReadOnlySpan<(string, object)>));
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
	private struct _003C_003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CreatureController.Instance.PreAwakeEntitiesFromPending((EAddEntityType)0);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					FKuroPerfSightHelper.BeginExtTag("Teleport.CheckRenderAssets");
					val = GameModeController.Instance.CheckRenderAssetsStreamingCompleted(teleportCore.TeleportContext.TargetPosition, "传送").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0_003Ed>(ref val, ref this);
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
				FKuroPerfSightHelper.EndExtTag("Teleport.CheckRenderAssets");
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
	private struct _003C_003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected Obj, but got Unknown
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				if ((int)CS_0024_003C_003E8__locals4.TeleportContext.ServerReason.GetValueOrDefault() == 2)
				{
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals4.TeleportContext.TeleportWaitRequest?.SetResult(value: true);
					}), 1500f, (Stat)null, (string)null, true, 1f);
					if (CS_0024_003C_003E8__locals4.TeleportContext.TeleportWaitRequest != null)
					{
						val = CS_0024_003C_003E8__locals4.TeleportContext.TeleportWaitRequest.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00bf;
					}
				}
				goto end_IL_000e;
				IL_00bf:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					TeleportFinishRequest val = TeleportFinishRequest.Create();
					Net.Instance.Call((ERequestMessageId)16649, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
					{
						CS_0024_003C_003E8__locals2.TeleportContext.TeleportFinishRequest.SetResult(value: true);
					}), 0);
					val2 = CS_0024_003C_003E8__locals2.TeleportContext.TeleportFinishRequest.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					FKuroPerfSightHelper.BeginExtTag("Teleport.LoadTeam");
					if (SceneTeamModel.Instance.LoadTeamPromise == null)
					{
						goto IL_0085;
					}
					val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0_003Ed>(ref val, ref this);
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
				goto IL_0085;
				IL_0085:
				FKuroPerfSightHelper.EndExtTag("Teleport.LoadTeam");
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
	private struct _003CCheckLiveLocationStreamingCompleted_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 流送检测 开始执行 CheckLiveLocationStreamingCompleted", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportCore._003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckLiveLocationStreamingCompleted_003Ed__19>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 流送检测 执行完成 CheckLiveLocationStreamingCompleted", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 流送检测 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CFakeTeleportPlayerWithLoading_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			bool result2;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========伪传送: 开始执行 FakeTeleportPlayerWithLoading", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = teleportCore._003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFakeTeleportPlayerWithLoading_003Ed__5>(ref val, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "==========伪传送: 执行完成 FakeTeleportPlayerWithLoading", default(ReadOnlySpan<(string, object)>));
					result2 = result;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "==========伪传送: 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CHandleStreamingLogic_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		public bool shouldCollectGarbage;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					PerfSightController.Instance.StartPersistentOrDungeon();
					FKuroPerfSightHelper.BeginExtTag("Teleport");
					FKuroPerfSightHelper.BeginExtTag("Teleport.CheckVoxelStreaming");
					GameModeModel.Instance.StartIndependentStreaming(teleportCore.TeleportContext.TargetPosition);
					teleportCore.TeleportContext.TeleportStreamingHelper.FlushWorldPartitionUnloadingStreamingCells();
					if (shouldCollectGarbage)
					{
						WorldController.Instance.ManuallyClearStreamingPool();
					}
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckVoxelStreamingStart;
					val2 = teleportCore.TeleportContext.TeleportStreamingHelper.CheckStreamingCompleted(isVoxel: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStreamingLogic_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00e8;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01a6:
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckStreamingStart;
					val2 = teleportCore.TeleportContext.TeleportStreamingHelper.CheckStreamingCompleted();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStreamingLogic_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_00e8:
					val.GetResult();
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckVoxelStreamingEnd;
					FKuroPerfSightHelper.EndExtTag("Teleport.CheckVoxelStreaming");
					FKuroPerfSightHelper.BeginExtTag("Teleport.CheckStreaming");
					if (shouldCollectGarbage)
					{
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
					}
					GameModeController.Instance.AddOrRemoveRenderAssetsQueryViewInfo(teleportCore.TeleportContext.TargetPosition, 42f);
					if (GameModeModel.Instance.PreAwakeEntityDuringLoad)
					{
						val2 = teleportCore.PreAwakeEntitiesFromPending();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleStreamingLogic_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_019f;
					}
					goto IL_01a6;
					IL_019f:
					val.GetResult();
					goto IL_01a6;
				}
				val.GetResult();
				GameModeModel.Instance.LoadingPhase = ELoadingPhase.CheckStreamingEnd;
				FKuroPerfSightHelper.EndExtTag("Teleport.CheckStreaming");
				if (shouldCollectGarbage)
				{
					WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
					WorldController.Instance.ManuallyResetStreamingPool();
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
	private struct _003CHandleTakeVehicleDuringTeleport_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 处理传送过程中乘坐载具 开始执行 HandleTakeVehicleDuringTeleport", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportCore._003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleTakeVehicleDuringTeleport_003Ed__25>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 处理传送过程中乘坐载具 执行完成 HandleTakeVehicleDuringTeleport", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 处理传送过程中乘坐载具 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CPreAwakeEntitiesFromPending_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 预唤醒实体 开始执行 PreAwakeEntitiesFromPending", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreAwakeEntitiesFromPending_003Ed__22>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 预唤醒实体 执行完成 PreAwakeEntitiesFromPending", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 预唤醒实体 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CTeleportElevatorAndPlayerSeparately_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					teleportCore.HandleTeleportStartProcess(renderAssetDone: true);
					Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "TeleportCore:电梯起点解暂停", default(ReadOnlySpan<(string, object)>));
					teleportCore.HandleTimeDilationBeforeTeleport();
					WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
					BaseActorComponent actorComp = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
					teleportCore.RecordStartAndTargetTransformData(isInVehicle: false, actorComp);
					teleportCore.EmitTeleportStartEvent((Entity?)(object)worldEntity);
					teleportCore.TeleportContext.ElevatorEntity.GetComponent<BaseActorComponent>().SetActorLocation(teleportCore.TeleportContext.TargetPosition);
					teleportCore.HandleCharacterInput();
					teleportCore.HandleCharacterTransform();
					teleportCore.HandleCameraTransform();
					GameModeModel.Instance.AddLoadMapHandle("TeleportEntity");
					UniTask val = teleportCore.CheckLiveLocationStreamingCompleted();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportElevatorAndPlayerSeparately_003Ed__4>(ref val2, ref this);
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
				GameModeModel.Instance.RemoveLoadMapHandle("TeleportEntity");
				teleportCore.CreateEntityFromPending();
				Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "TeleportCore:电梯收尾恢复时停", default(ReadOnlySpan<(string, object)>));
				teleportCore.HandleTimeDilationAfterTeleport();
				teleportCore.HandleTeleportEndProcess();
				result = true;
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
	private struct _003CTeleportPlayerNoLoading_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isInVehicle;

		public TeleportCore _003C_003E4__this;

		private Entity _003CvehicleEntity_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bc;
				}
				TeleportModel.Instance.IsSkillBlocked = true;
				WorldEntity entity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
				_003CvehicleEntity_003E5__2 = null;
				if (!isInVehicle)
				{
					goto IL_0087;
				}
				_003CvehicleEntity_003E5__2 = teleportCore.GetDriveVehicleEntityByPlayer();
				if (_003CvehicleEntity_003E5__2 != null)
				{
					goto IL_0087;
				}
				Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送失败: 获取当前驾驶载具实体失败", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_02c3:
				if (isInVehicle)
				{
					Entity val2 = _003CvehicleEntity_003E5__2;
					if (val2 != null && ((ObjectBase)val2).Valid)
					{
						BaseMovementSyncComponent component = _003CvehicleEntity_003E5__2.GetComponent<BaseMovementSyncComponent>();
						if (component != null)
						{
							component.SetEnableMovementSync(enable: true);
							VehicleActorComponent component2 = _003CvehicleEntity_003E5__2.GetComponent<VehicleActorComponent>();
							if (component2 != null && component2.IsMoveAutonomousProxy)
							{
								component.CollectSampleAndSend(immediately: true);
							}
						}
					}
				}
				Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "TeleportCore:NoLoading收尾恢复时停", default(ReadOnlySpan<(string, object)>));
				teleportCore.HandleTimeDilationAfterTeleport();
				teleportCore.HandleTeleportEndProcess();
				result = true;
				goto end_IL_000e;
				IL_0222:
				GameModeModel.Instance.RemoveLoadMapHandle("TeleportEntity");
				teleportCore.CreateEntityFromPending();
				TeleportModel.Instance.IsSkillBlocked = false;
				UniTask val3;
				if (isInVehicle && teleportCore.TeleportContext.NeedRequestToServer == true)
				{
					val3 = teleportCore.WaitServerResponse();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerNoLoading_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_02bc;
				}
				goto IL_02c3;
				IL_0087:
				teleportCore.HandleTeleportStartProcess(renderAssetDone: true);
				Log.Instance.Info((ELogModule)203, (ELogAuthor)40, "TeleportCore:NoLoading起点解暂停", default(ReadOnlySpan<(string, object)>));
				teleportCore.HandleTimeDilationBeforeTeleport();
				if (isInVehicle)
				{
					Entity val4 = _003CvehicleEntity_003E5__2;
					VehicleActorComponent vehicleActorComponent = ((val4 != null) ? val4.GetComponent<VehicleActorComponent>() : null);
					Entity val5 = _003CvehicleEntity_003E5__2;
					BaseMovementSyncComponent baseMovementSyncComponent = ((val5 != null) ? val5.GetComponent<BaseMovementSyncComponent>() : null);
					if (baseMovementSyncComponent != null)
					{
						if (vehicleActorComponent != null && vehicleActorComponent.IsMoveAutonomousProxy)
						{
							baseMovementSyncComponent.CollectSampleAndSend(immediately: true);
						}
						baseMovementSyncComponent.SetEnableMovementSync(enable: false);
					}
					teleportCore.RecordStartAndTargetTransformData(isInVehicle, vehicleActorComponent);
				}
				else
				{
					EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
					object obj;
					if (getCurrentEntity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity2 = getCurrentEntity.Entity;
						obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
					}
					BaseActorComponent actorComp = (BaseActorComponent)obj;
					teleportCore.RecordStartAndTargetTransformData(isInVehicle, actorComp);
				}
				teleportCore.EmitTeleportStartEvent((Entity?)(object)entity);
				CameraController.Instance.GetMainPlayerCameraManager().SetGameCameraCutThisFrame();
				if (isInVehicle)
				{
					teleportCore.HandleVehicleTransform();
					teleportCore.HandleVehicleCameraTransform();
				}
				else
				{
					teleportCore.HandleCharacterInput();
					teleportCore.HandleCharacterTransform();
					teleportCore.HandleCameraTransform();
				}
				GameModeModel.Instance.AddLoadMapHandle("TeleportEntity");
				teleportCore.TeleportContext.TeleportStreamingHelper.FlushWorldPartitionUnloadingStreamingCells();
				if (teleportCore.TeleportContext.NeedWaitStreaming == true)
				{
					val3 = teleportCore.CheckLiveLocationStreamingCompleted();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerNoLoading_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_021b;
				}
				goto IL_0222;
				IL_02bc:
				val.GetResult();
				goto IL_02c3;
				IL_021b:
				val.GetResult();
				goto IL_0222;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CvehicleEntity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CvehicleEntity_003E5__2 = null;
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
	private struct _003CTeleportPlayerWithLoading_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isInVehicle;

		public TeleportCore _003C_003E4__this;

		private EntityHandle _003CplayerEntityHandle_003E5__2;

		private bool _003CshouldCollectGarbage_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_060c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0611: Unknown result type (might be due to invalid IL or missing references)
			//IL_0619: Unknown result type (might be due to invalid IL or missing references)
			//IL_0684: Unknown result type (might be due to invalid IL or missing references)
			//IL_0689: Unknown result type (might be due to invalid IL or missing references)
			//IL_0691: Unknown result type (might be due to invalid IL or missing references)
			//IL_071f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0724: Unknown result type (might be due to invalid IL or missing references)
			//IL_072c: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0646: Unknown result type (might be due to invalid IL or missing references)
			//IL_064b: Unknown result type (might be due to invalid IL or missing references)
			//IL_064f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0654: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0669: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0704: Unknown result type (might be due to invalid IL or missing references)
			//IL_0706: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_056c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_057a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				UniTask val3;
				switch (num)
				{
				default:
					TeleportModel.Instance.IsSkillBlocked = true;
					_003CplayerEntityHandle_003E5__2 = SceneTeamModel.Instance.GetCurrentEntity;
					if (isInVehicle)
					{
						Entity? driveVehicleEntityByPlayer = teleportCore.GetDriveVehicleEntityByPlayer();
						VehicleActorComponent actorComp = ((driveVehicleEntityByPlayer != null) ? driveVehicleEntityByPlayer.GetComponent<VehicleActorComponent>() : null);
						teleportCore.RecordStartAndTargetTransformData(isInVehicle, actorComp);
					}
					else
					{
						EntityHandle entityHandle = _003CplayerEntityHandle_003E5__2;
						object obj;
						if (entityHandle == null)
						{
							obj = null;
						}
						else
						{
							WorldEntity? entity = entityHandle.Entity;
							obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
						}
						BaseActorComponent actorComp2 = (BaseActorComponent)obj;
						teleportCore.RecordStartAndTargetTransformData(isInVehicle, actorComp2);
					}
					teleportCore.HandleTeleportStartProcess(renderAssetDone: false);
					teleportCore.EmitTeleportStartEvent((Entity?)(object)_003CplayerEntityHandle_003E5__2?.Entity);
					GameModeModel.Instance.AddLoadMapHandle("TeleportPlayerWithLoading");
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.OpenLoadingStart;
					val2 = teleportCore.TeleportContext.TeleportTransitionHelper.PlayTeleportTransition().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportPlayerWithLoading_003Ed__3>(ref val2, ref this);
						return;
					}
					goto IL_014e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014e;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b7;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031f;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a8;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0433;
				case 5:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0495;
				case 6:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05c6;
				case 7:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0628;
				case 8:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06a0;
				case 9:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_073b;
					}
					IL_043a:
					val3 = teleportCore.WaitTeamLoaded();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0495;
					IL_02b7:
					val.GetResult();
					goto IL_02be;
					IL_0495:
					val.GetResult();
					teleportCore.EmitFixBornLocationEvent();
					FKuroPerfSightHelper.BeginExtTag("Teleport.CloseLoading");
					if (isInVehicle)
					{
						teleportCore.HandleVehicleTransform();
						teleportCore.HandleVehicleCameraTransform();
					}
					else
					{
						teleportCore.HandleCharacterInput();
						teleportCore.HandleCharacterTransform();
						EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
						if (getCurrentEntity != null)
						{
							WorldEntity? entity2 = getCurrentEntity.Entity;
							if (entity2 != null)
							{
								((Entity)entity2).GetComponent<BaseMoveComponent>()?.StopToIdleMovement("TeleportCore.TeleportPlayerWithLoading");
							}
						}
						if (teleportCore.TeleportContext.Seamless != true)
						{
							CharacterTeleportLockHelper.Unlock(ECharacterTeleportLockReason.Teleport);
						}
						teleportCore.HandleCameraTransform();
					}
					GameModeModel.Instance?.StopIndependentStreaming(RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined());
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CreateEntityEnd;
					RoleAudioController.Instance.SetUpdateAudioDynamicTrace(force: true);
					LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)6);
					if (_003CshouldCollectGarbage_003E5__3)
					{
						WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
					}
					val3 = teleportCore.HandleTakeVehicleDuringTeleport();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_05c6;
					IL_014e:
					val2.GetResult();
					if (!TeleportMisc.BackToGameIfTargetPositionInvalid(TeleportModel.Instance.TargetPosition, teleportCore.TeleportContext.ClientReason))
					{
						if (teleportCore.TeleportContext.Seamless == true && teleportCore.TeleportContext.ForceInGameLoadMode)
						{
							LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)4, (ELoadModeReason)6);
						}
						else
						{
							LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)3, (ELoadModeReason)6);
						}
						GameModeModel.Instance.LoadingPhase = ELoadingPhase.OpenLoadingEnd;
						teleportCore.EmitTeleportOpenLoadingEndEvent((Entity?)(object)_003CplayerEntityHandle_003E5__2?.Entity);
						if (!isInVehicle && teleportCore.TeleportContext.Seamless != true)
						{
							CharacterTeleportLockHelper.Lock(ECharacterTeleportLockReason.Teleport);
						}
						_003CshouldCollectGarbage_003E5__3 = teleportCore.TeleportContext.Seamless != true || Info.Instance.IsLowMemoryDevice;
						if (_003CshouldCollectGarbage_003E5__3)
						{
							WorldController.Instance.ForceGarbageCollection(bFullPurge: false);
						}
						teleportCore.HandleTimeDilationBeforeTeleport();
						if (teleportCore.TeleportContext.Seamless == true && teleportCore.TeleportContext.TeleportSeamlessHelper != null)
						{
							val3 = teleportCore.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportStart();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_02b7;
						}
						goto IL_02be;
					}
					result = false;
					goto end_IL_000e;
					IL_05c6:
					val.GetResult();
					val3 = teleportCore.WaitRollbackCompleted();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0628;
					IL_0628:
					val.GetResult();
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CloseLoadingStart;
					val2 = teleportCore.TeleportContext.TeleportTransitionHelper.WaitTeleportTransition().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportPlayerWithLoading_003Ed__3>(ref val2, ref this);
						return;
					}
					goto IL_06a0;
					IL_031f:
					val.GetResult();
					GameModeModel.Instance.RemoveLoadMapHandle("TeleportPlayerWithLoading");
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CreateEntityStart;
					CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
					val3 = teleportCore.WaitRenderAssetsStreamingCompleted();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_03a8;
					IL_03a8:
					val.GetResult();
					if (teleportCore.TeleportContext.Seamless == true && teleportCore.TeleportContext.TeleportSeamlessHelper != null)
					{
						val3 = teleportCore.TeleportContext.TeleportSeamlessHelper.SeamlessTeleportPreEnd();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0433;
					}
					goto IL_043a;
					IL_0433:
					val.GetResult();
					goto IL_043a;
					IL_06a0:
					val2.GetResult();
					GameModeModel.Instance.LoadingPhase = ELoadingPhase.CloseLoadingEnd;
					FKuroPerfSightHelper.EndExtTag("Teleport.CloseLoading");
					TeleportModel.Instance.IsSkillBlocked = false;
					if (teleportCore.TeleportContext.NeedRequestToServer != true)
					{
						break;
					}
					val3 = teleportCore.WaitServerResponse();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_073b;
					IL_02be:
					val3 = teleportCore.HandleStreamingLogic(_003CshouldCollectGarbage_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerWithLoading_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_031f;
					IL_073b:
					val.GetResult();
					break;
				}
				FKuroPerfSightHelper.BeginExtTag("Teleport.TeleportFinish");
				InputDistributeController.Instance.RefreshInputTag();
				BlackScreenFadeController.Instance.NeedGuarantee = true;
				PerfSightController.Instance.MarkLevelLoadCompleted();
				teleportCore.HandleTimeDilationAfterTeleport();
				teleportCore.HandleTeleportEndProcess();
				FKuroPerfSightHelper.EndExtTag("Teleport.TeleportFinish");
				FKuroPerfSightHelper.EndExtTag("Teleport");
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerEntityHandle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerEntityHandle_003E5__2 = null;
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
	private struct _003CWaitRenderAssetsStreamingCompleted_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 等待场景渲染资源完成 开始执行 WaitRenderAssetsStreamingCompleted", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportCore._003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitRenderAssetsStreamingCompleted_003Ed__23>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 等待场景渲染资源完成 执行完成 WaitRenderAssetsStreamingCompleted", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 等待场景渲染资源完成 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CWaitRollbackCompleted_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 回退强制延迟1.5秒 开始执行 WaitRollbackCompleted", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportCore._003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitRollbackCompleted_003Ed__26>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 回退强制延迟1.5秒 执行完成 WaitRollbackCompleted", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 回退强制延迟1.5秒 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CWaitServerResponse_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeleportCore _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportCore teleportCore = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 通知服务器传送完成 开始执行 WaitServerResponse", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = teleportCore._003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitServerResponse_003Ed__20>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 通知服务器传送完成 执行完成 WaitServerResponse", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 通知服务器传送完成 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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
	private struct _003CWaitTeamLoaded_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 等待编队加载 开始执行 WaitTeamLoaded", default(ReadOnlySpan<(string, object)>));
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitTeamLoaded_003Ed__24>(ref val2, ref this);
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
					Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 等待编队加载 执行完成 WaitTeamLoaded", default(ReadOnlySpan<(string, object)>));
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 等待编队加载 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
					throw;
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

	private const int DELAYCLOSETIME = 1500;

	public TeleportCore(TeleportContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerNoLoading_003Ed__2))]
	public UniTask<bool> TeleportPlayerNoLoading(bool isInVehicle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerNoLoading_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isInVehicle = isInVehicle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerNoLoading_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerWithLoading_003Ed__3))]
	public UniTask<bool> TeleportPlayerWithLoading(bool isInVehicle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerWithLoading_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isInVehicle = isInVehicle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerWithLoading_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportElevatorAndPlayerSeparately_003Ed__4))]
	public UniTask<bool> TeleportElevatorAndPlayerSeparately()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportElevatorAndPlayerSeparately_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportElevatorAndPlayerSeparately_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFakeTeleportPlayerWithLoading_003Ed__5))]
	public UniTask<bool> FakeTeleportPlayerWithLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFakeTeleportPlayerWithLoading_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFakeTeleportPlayerWithLoading_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecordStartAndTargetTransformData(bool isInVehicle, BaseActorComponent? actorComp)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		TeleportModel instance = TeleportModel.Instance;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			instance.StartPosition.DeepCopy(actorComp.ActorLocationProxy);
			instance.StartRotation.DeepCopy(actorComp.ActorRotationProxy);
			instance.StartGravityDirect.DeepCopy(actorComp.ActorGravityDirectProxy);
		}
		else
		{
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: RecordStartAndTargetTransformData时BaseActorComponent还未加载完毕", default(ReadOnlySpan<(string, object)>));
		}
		FVectorDouble targetPosition = TeleportContext.TargetPosition;
		IVector targetGravityDirect = TeleportContext.TargetGravityDirect;
		IRotator targetRotation = TeleportContext.TargetRotation;
		instance.TargetPosition.DeepCopy(ref targetPosition);
		if (targetGravityDirect != null)
		{
			instance.TargetGravityDirect.DeepCopy(targetGravityDirect);
		}
		else
		{
			instance.TargetGravityDirect.DeepCopy(instance.StartGravityDirect);
		}
		if (!instance.TargetGravityDirect.Normalize(9.99999993922529E-09))
		{
			instance.TargetGravityDirect.DeepCopy(Vector.DownVectorProxy);
		}
		if (MathUtils.Instance.IsNearlyEqual(instance.TargetGravityDirect.Z, -1.0, (double?)null) && instance.TargetGravityDirect.Inequality(Vector.DownVectorProxy))
		{
			instance.TargetGravityDirect.DeepCopy(Vector.DownVectorProxy);
		}
		if (targetRotation != null)
		{
			instance.TargetRotation.DeepCopy(targetRotation);
		}
		else if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			Quat.FindBetween(actorComp.ActorGravityDirectProxy, instance.TargetGravityDirect, MathUtils.Instance.CommonTempQuat);
			Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
			MathUtils.Instance.CommonTempQuat.Multiply(actorComp.ActorRotationProxy.Quaternion((Quat)null), val);
			val.Rotator(instance.TargetRotation);
		}
		else
		{
			instance.TargetRotation.Reset();
		}
		if (!isInVehicle)
		{
			Vector val2 = instance.TargetGravityDirect.Multiply(-1.0, Vector.Create());
			instance.TargetRotation.Quaternion((Quat)null).GetForwardVector(MathUtils.Instance.CommonTempVector);
			MathUtils.Instance.LookRotationUpFirst(MathUtils.Instance.CommonTempVector, val2, (object)instance.TargetRotation);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleStreamingLogic_003Ed__7))]
	private UniTask HandleStreamingLogic(bool shouldCollectGarbage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleStreamingLogic_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shouldCollectGarbage = shouldCollectGarbage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleStreamingLogic_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EmitTeleportStartEvent(Entity? entity)
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送开始事件 开始执行 EmitTeleportStartEvent", default(ReadOnlySpan<(string, object)>));
		try
		{
			EmitTeleportStartEventWithoutLog(entity);
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送开始事件 执行完成 EmitTeleportStartEvent", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 发送传送开始事件 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void EmitTeleportStartEventWithoutLog(Entity? val)
		{
			EventSystem.Instance.Emit(EEventName.TeleportStart, p1: true);
			if (val != null)
			{
				EventSystem.Instance.EmitWithTarget(val, EEventName.TeleportStartEntity, p1: true);
			}
		}
	}

	private void EmitTeleportOpenLoadingEndEvent(Entity? entity)
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送Loading打开完成事件 开始执行 EmitTeleportOpenLoadingEndEvent", default(ReadOnlySpan<(string, object)>));
		try
		{
			EmitTeleportOpenLoadingEndEventWithoutLog(entity);
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送Loading打开完成事件 执行完成 EmitTeleportOpenLoadingEndEvent", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 发送Loading打开完成事件 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void EmitTeleportOpenLoadingEndEventWithoutLog(Entity? val)
		{
			EventSystem.Instance.Emit(EEventName.TeleportOpenLoadingEnd);
			if (val != null)
			{
				EventSystem.Instance.EmitWithTarget(val, EEventName.TeleportOpenLoadingEnd);
			}
		}
	}

	private void EmitFixBornLocationEvent()
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送修正出生位置事件 开始执行 EmitFixBornLocationEvent", default(ReadOnlySpan<(string, object)>));
		try
		{
			EmitFixBornLocationEventWithoutLog();
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送修正出生位置事件 执行完成 EmitFixBornLocationEvent", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 发送修正出生位置事件 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void EmitFixBornLocationEventWithoutLog()
		{
			EventSystem.Instance.Emit(EEventName.FixBornLocation);
		}
	}

	private void EmitTeleportCompleteEvent()
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送完成事件 开始执行 EmitTeleportCompleteEvent", default(ReadOnlySpan<(string, object)>));
		try
		{
			EmitTeleportCompleteEventWithoutLog();
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送完成事件 执行完成 EmitTeleportCompleteEvent", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 发送传送完成事件 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		void EmitTeleportCompleteEventWithoutLog()
		{
			EventSystem.Instance.Emit(EEventName.TeleportComplete, TeleportContext);
		}
	}

	private void EmitTeleportChangeLocationEvent(Entity? entity)
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送位置变更事件 开始执行 EmitTeleportChangeLocationEvent", default(ReadOnlySpan<(string, object)>));
		try
		{
			EmitTeleportChangeLocationEventWithoutLog(entity);
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 发送传送位置变更事件 执行完成 EmitTeleportChangeLocationEvent", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 发送传送位置变更事件 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void EmitTeleportChangeLocationEventWithoutLog(Entity? val)
		{
			if (val != null)
			{
				EventSystem.Instance.EmitWithTarget(val, EEventName.TeleportChangeLocation);
			}
		}
	}

	private void HandleCharacterInput()
	{
		TeleportModel instance = TeleportModel.Instance;
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		CharacterActorComponent characterActorComponent = ((getCurrentEntity != null) ? ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: HandleCharacterInput失败, 找不到当前编队实体的CharacterActorComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		characterActorComponent.SetInputRotator((IRotator)(object)instance.TargetRotation);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("当前Rotator", characterActorComponent.InputRotatorProxy);
		buffer[1] = ("目标Rotator", instance.TargetRotation);
		instance2.Info((ELogModule)203, (ELogAuthor)80, "传送: 设置输入Rotator", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void HandleCharacterTransform()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		TeleportModel instance = TeleportModel.Instance;
		TeleportContext teleportContext = instance.TeleportContext;
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		CharacterActorComponent characterActorComponent = ((getCurrentEntity != null) ? ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: HandleCharacterTransform失败, 找不到当前编队实体的CharacterActorComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAnimationComponent>() : null);
		}
		((CharacterAnimationComponent)obj)?.StopModelBuffer();
		if (getCurrentEntity != null)
		{
			WorldEntity? entity2 = getCurrentEntity.Entity;
			if (entity2 != null)
			{
				((Entity)entity2).GetComponent<CharacterDriveVehicleComponent>()?.TryLeaveVehicleWhenTeleport();
			}
		}
		characterActorComponent.SetActorRotation(instance.TargetRotation.ToUeRotator(), "TeleportController", sweep: false);
		object obj2;
		if (getCurrentEntity == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity3 = getCurrentEntity.Entity;
			obj2 = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseGravityComponent>() : null);
		}
		((BaseGravityComponent)obj2)?.SetGravityByPriority(0, (IVector)(object)instance.TargetGravityDirect, true, -1f, true, true);
		characterActorComponent.TeleportAndFindStandLocation(instance.TargetPosition);
		if (teleportContext.KeepSpeedRelativeRotation == true)
		{
			Vector val = Vector.Create();
			instance.StartRotation.Quaternion((Quat)null).Inverse(MathUtils.Instance.CommonTempQuat);
			MathUtils.Instance.CommonTempQuat.RotateVector(characterActorComponent.ActorVelocityProxy, val);
			Vector val2 = Vector.Create();
			instance.TargetRotation.Quaternion((Quat)null).RotateVector(val, val2);
			characterActorComponent.MoveComp?.SetForceSpeed((IVector)(object)val2);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("当前位置", instance.StartPosition);
			buffer[1] = ("当前旋转", instance.StartRotation);
			buffer[2] = ("当前重力", instance.StartGravityDirect);
			buffer[3] = ("当前速度", characterActorComponent.ActorVelocityProxy);
			buffer[4] = ("目标位置", instance.TargetPosition);
			buffer[5] = ("目标旋转", instance.TargetRotation);
			buffer[6] = ("目标重力", instance.TargetGravityDirect);
			buffer[7] = ("目标速度", val2);
			instance2.Info((ELogModule)203, (ELogAuthor)80, "传送: 设置玩家位置(保持相对速度)", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("当前位置", instance.StartPosition);
			buffer2[1] = ("当前旋转", instance.StartRotation);
			buffer2[2] = ("当前重力", instance.StartGravityDirect);
			buffer2[3] = ("目标位置", instance.TargetPosition);
			buffer2[4] = ("目标旋转", instance.TargetRotation);
			buffer2[5] = ("目标重力", instance.TargetGravityDirect);
			instance3.Info((ELogModule)203, (ELogAuthor)80, "传送: 设置玩家位置", (ReadOnlySpan<(string, object)>)buffer2);
		}
		EmitTeleportChangeLocationEvent((Entity?)(object)getCurrentEntity.Entity);
		RoleTriggerController.Instance.UpdateTransform();
	}

	private void HandleVehicleTransform()
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		TeleportModel instance = TeleportModel.Instance;
		TeleportContext teleportContext = instance.TeleportContext;
		Entity driveVehicleEntityByPlayer = GetDriveVehicleEntityByPlayer();
		if (driveVehicleEntityByPlayer == null || !((ObjectBase)driveVehicleEntityByPlayer).Valid)
		{
			Log instance2 = Log.Instance;
			(string, object) reference = ("CreatureDataId", (driveVehicleEntityByPlayer == null) ? ((long?)null) : driveVehicleEntityByPlayer.CheckGetComponent<CreatureDataComponent>()?.GetCreatureDataId());
			instance2.Error((ELogModule)203, (ELogAuthor)80, "传送载具: 实体已无效", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		VehicleActorComponent component = driveVehicleEntityByPlayer.GetComponent<VehicleActorComponent>();
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("当前位置", instance.StartPosition);
		buffer[1] = ("当前旋转", instance.StartRotation);
		buffer[2] = ("当前重力", instance.StartGravityDirect);
		buffer[3] = ("当前速度", component.ActorVelocityProxy);
		buffer[4] = ("目标位置", instance.TargetPosition);
		buffer[5] = ("目标旋转", instance.TargetRotation);
		buffer[6] = ("目标重力", instance.TargetGravityDirect);
		ref(string, object) reference2 = ref buffer[7];
		IVector? item;
		if (teleportContext.TargetSpeed == null)
		{
			IVector zeroVectorProxy = (IVector)(object)Vector.ZeroVectorProxy;
			item = zeroVectorProxy;
		}
		else
		{
			item = teleportContext.TargetSpeed;
		}
		reference2 = ("目标速度", item);
		instance3.Info((ELogModule)203, (ELogAuthor)80, "传送: 设置载具位置", (ReadOnlySpan<(string, object)>)buffer);
		component.SetActorRotation(instance.TargetRotation.ToUeRotator(), "Teleport.HandleVehicleTransform", sweep: false);
		driveVehicleEntityByPlayer.GetComponent<VehicleGravityComponent>()?.SetGravityByPriority(0, (IVector)(object)instance.TargetGravityDirect, clearGround: true, -1f, withoutRotate: true);
		Vector val = Vector.Create((IVector)(object)instance.TargetPosition);
		component.SetActorLocation(val.ToUeVector(false), "Teleport.HandleVehicleTransform", sweep: false);
		component.VehicleMoveComp?.SetForceSpeed((IVector)(((object)teleportContext.TargetSpeed) ?? ((object)Vector.ZeroVectorProxy)));
		driveVehicleEntityByPlayer.GetComponent<MotorcycleSplineMoveComponent>()?.ForceClearUpdate();
		BaseMovementSyncComponent component2 = driveVehicleEntityByPlayer.GetComponent<BaseMovementSyncComponent>();
		component2?.ClearReplaySamples();
		if (component.IsMoveAutonomousProxy)
		{
			component2?.CollectSampleAndSend(immediately: true);
		}
		EmitTeleportChangeLocationEvent(driveVehicleEntityByPlayer);
		RoleTriggerController.Instance.UpdateTransform();
	}

	private Entity? GetDriveVehicleEntityByPlayer()
	{
		TeleportContext teleportContext = TeleportModel.Instance.TeleportContext;
		if (teleportContext.TeleportEntity != null)
		{
			return teleportContext.TeleportEntity;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return null;
		}
		BaseActorComponent baseActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			return null;
		}
		Entity entity = ((EntityComponent)baseActorComponent).Entity;
		return teleportContext.TeleportEntity = ((entity == null) ? null : entity.GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity);
	}

	private void HandleCameraTransform()
	{
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		TeleportModel instance = TeleportModel.Instance;
		TeleportContext teleportContext = instance.TeleportContext;
		Rotator cameraRotation = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraRotation;
		if (teleportContext.KeepCameraRelativeRotation == true)
		{
			Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
			instance.StartRotation.Quaternion((Quat)null).Inverse(MathUtils.Instance.CommonTempQuat);
			MathUtils.Instance.CommonTempQuat.Multiply(cameraRotation.Quaternion((Quat)null), val);
			Quat val2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			instance.TargetRotation.Quaternion((Quat)null).Multiply(val, val2);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("角色当前旋转", instance.StartRotation);
			buffer[1] = ("角色目标旋转", instance.TargetRotation);
			buffer[2] = ("相机当前旋转", cameraRotation);
			buffer[3] = ("相机目标旋转", val2.Rotator((Rotator)null));
			buffer[4] = ("相机相对角色旋转", val.Rotator((Rotator)null));
			buffer[5] = ("bRestoreAdjust", false);
			buffer[6] = ("bTeleport", true);
			instance2.Info((ELogModule)203, (ELogAuthor)80, "传送: 镜头调整(保持相对旋转)", (ReadOnlySpan<(string, object)>)buffer);
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(val2.Rotator((Rotator)null).ToUeRotator());
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(bRestoreAdjust: false, bTeleport: true);
		}
		else
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("相机当前旋转", cameraRotation);
			buffer2[1] = ("相机目标旋转", CameraUtility.GetCameraDefaultFocusUeRotator());
			buffer2[2] = ("bRestoreAdjust", teleportContext.NeedRestoreCamera);
			buffer2[3] = ("bTeleport", false);
			instance3.Info((ELogModule)203, (ELogAuthor)80, "传送: 镜头调整", (ReadOnlySpan<(string, object)>)buffer2);
			CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(CameraUtility.GetCameraDefaultFocusUeRotator());
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(teleportContext.NeedRestoreCamera == true);
		}
	}

	private void HandleVehicleCameraTransform()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.SetRotation(TeleportModel.Instance.TargetRotation.ToUeRotator());
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetFightCameraLogic(TeleportContext.NeedRestoreCamera == true);
	}

	[AsyncStateMachine(typeof(_003CCheckLiveLocationStreamingCompleted_003Ed__19))]
	private UniTask CheckLiveLocationStreamingCompleted()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckLiveLocationStreamingCompleted_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckLiveLocationStreamingCompleted_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitServerResponse_003Ed__20))]
	private UniTask WaitServerResponse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitServerResponse_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitServerResponse_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateEntityFromPending()
	{
		GameModeModel.Instance.LoadingPhase = ELoadingPhase.CreateEntityStart;
		CreatureController.Instance.CreateEntityFromPending((EAddEntityType)1);
		GameModeModel.Instance.LoadingPhase = ELoadingPhase.CreateEntityEnd;
	}

	[AsyncStateMachine(typeof(_003CPreAwakeEntitiesFromPending_003Ed__22))]
	private UniTask PreAwakeEntitiesFromPending()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPreAwakeEntitiesFromPending_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreAwakeEntitiesFromPending_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitRenderAssetsStreamingCompleted_003Ed__23))]
	private UniTask WaitRenderAssetsStreamingCompleted()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRenderAssetsStreamingCompleted_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRenderAssetsStreamingCompleted_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTeamLoaded_003Ed__24))]
	private UniTask WaitTeamLoaded()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTeamLoaded_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTeamLoaded_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleTakeVehicleDuringTeleport_003Ed__25))]
	private UniTask HandleTakeVehicleDuringTeleport()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleTakeVehicleDuringTeleport_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleTakeVehicleDuringTeleport_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitRollbackCompleted_003Ed__26))]
	private UniTask WaitRollbackCompleted()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRollbackCompleted_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRollbackCompleted_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleTimeDilationBeforeTeleport()
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 传送前解除时停 开始执行 HandleTimeDilationBeforeTeleport", default(ReadOnlySpan<(string, object)>));
		try
		{
			HandleTimeDilationBeforeTeleportWithoutLog();
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 传送前解除时停 执行完成 HandleTimeDilationBeforeTeleport", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 传送前解除时停 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void HandleTimeDilationBeforeTeleportWithoutLog()
		{
			GameModeController.Instance.ForceDisableGamePaused(value: true);
		}
	}

	private void HandleTimeDilationAfterTeleport()
	{
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 传送后恢复时停 开始执行 HandleTimeDilationAfterTeleport", default(ReadOnlySpan<(string, object)>));
		try
		{
			HandleTimeDilationAfterTeleportWithoutLog();
			Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 传送后恢复时停 执行完成 HandleTimeDilationAfterTeleport", default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 传送后恢复时停 执行异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			throw;
		}
		static void HandleTimeDilationAfterTeleportWithoutLog()
		{
			GameModeController.Instance.ForceDisableGamePaused(value: false);
			CommonQteController.Instance.RecoverTimeDilationAfterTeleport();
			QtaController.Instance.RecoverTimeDilationAfterTeleport();
		}
	}

	private void HandleTeleportStartProcess(bool renderAssetDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel.Instance.SetBornInfo((IVector?)(object)TeleportContext.TargetPosition, TeleportContext.TargetRotation);
		GameModeModel.Instance.IsTeleport = true;
		GameModeModel.Instance.LoadingPhase = ELoadingPhase.Start;
		GameModeModel.Instance.RenderAssetDone = renderAssetDone;
		WorldController.Instance.SetEnableWorldOriginTickCheck(TeleportContext.ClientReason, enableCheck: false);
		WorldController.Instance.StartWorldOriginInLoadingMode("Teleport");
		CharacterModel.Instance.ExitAllSelfCenteredMode();
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.Teleport, skip: true);
		Log.Instance.Info((ELogModule)203, (ELogAuthor)80, "传送: 慢放解除", new ReadOnlySpan<(string, object)>(("Reason", (object)TeleportContext.ClientReason)));
	}

	private void HandleTeleportEndProcess()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		RoleAudioController.Instance.SetUpdateAudioDynamicTrace(force: true);
		GameModeModel.Instance.IsTeleport = false;
		GameModeModel.Instance.LoadingPhase = ELoadingPhase.Finished;
		WorldController.Instance.SetEnableWorldOriginTickCheck(TeleportContext.ClientReason, enableCheck: true);
		WorldController.Instance.EndWorldOriginInLoadingMode("Teleport", TeleportContext.TargetPosition);
		DeadReviveModel.Instance.SetSkipFallInjure(ESkipFallInjureReason.Teleport, skip: false);
		EmitTeleportCompleteEvent();
		EventSystem.Instance.Emit(EEventName.RestartHangingPreloadTask);
	}

	[AsyncStateMachine(typeof(_003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed))]
	[CompilerGenerated]
	private UniTask<bool> _003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CFakeTeleportPlayerWithLoading_003Eg__FakeTeleportPlayerWithLoadingWithoutLog_007C5_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CCheckLiveLocationStreamingCompleted_003Eg__CheckLiveLocationStreamingCompletedWithoutLog_007C19_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CWaitServerResponse_003Eg__WaitServerResponseWithoutLog_007C20_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CPreAwakeEntitiesFromPending_003Eg__PreAwakeEntitiesFromPendingWithoutLog_007C22_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CWaitRenderAssetsStreamingCompleted_003Eg__WaitRenderAssetsStreamingCompletedWithoutLog_007C23_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0_003Ed))]
	[CompilerGenerated]
	internal static UniTask _003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CWaitTeamLoaded_003Eg__WaitTeamLoadedWithoutLog_007C24_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CHandleTakeVehicleDuringTeleport_003Eg__HandleTakeVehicleDuringTeleportWithoutLog_007C25_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003C_003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0_003Ed))]
	[CompilerGenerated]
	private UniTask _003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003C_003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0_003Ed obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003C_003CWaitRollbackCompleted_003Eg__WaitRollbackCompletedWithoutLog_007C26_0_003Ed>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
