using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DeadEyeFloaterShooterTargetItem(in FVectorDouble TargetLocation, Vector2D AimRange, EntityHandle? TargetEntity = null) : CommonMarkItem(in TargetLocation)
{
	private class EViewComponent
	{
		public const int RootItem = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterTargetItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterTargetItem deadEyeFloaterShooterTargetItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (deadEyeFloaterShooterTargetItem.IsLocked && deadEyeFloaterShooterTargetItem.LockedSequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = deadEyeFloaterShooterTargetItem.LockedSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0097;
				}
				goto end_IL_000e;
				IL_0097:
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
	private struct _003CPlayClickSequence_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeFloaterShooterTargetItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeFloaterShooterTargetItem deadEyeFloaterShooterTargetItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (deadEyeFloaterShooterTargetItem.LockedSequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = deadEyeFloaterShooterTargetItem.LockedSequencePlayer.PlaySequenceAsync("Click", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClickSequence_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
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

	private bool IsLockedInner;

	private LevelSequencePlayer? LockedSequencePlayer;

	public readonly Vector2D AimRange = AimRange;

	public readonly EntityHandle? TargetEntity = TargetEntity;

	public bool IsLocked => IsLockedInner;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LockedSequencePlayer = new LevelSequencePlayer(RootItem);
		UpdatePositionAndRotation();
		GetItem(0).SetUIActive(false);
		IsLockedInner = false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__8))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnTick(float delta)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null || IsCreateOrCreating)
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref TargetPosition, ref ScreenPositionRef, false);
			ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			Vector2D val = ScreenPosition.AdditionEqual(Center);
			RootItem.SetAnchorOffset(val.ToUeVector2D(false));
			if (!IsLocked && CheckIsHover(RootItem.GetAnchorOffset()))
			{
				LockTarget();
				IsLockedInner = true;
			}
			GetItem(0).SetUIActive(IsLocked);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayClickSequence_003Ed__10))]
	public UniTask PlayClickSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClickSequence_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClickSequence_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckIsHover(in FVector2D offset)
	{
		double num = AimRange.X * 0.5;
		double num2 = AimRange.Y * 0.5;
		if ((double)offset.X >= 0.0 - num && (double)offset.X <= num && (double)offset.Y >= 0.0 - num2)
		{
			return (double)offset.Y <= num2;
		}
		return false;
	}

	private void LockTarget()
	{
		if (!IsLocked)
		{
			if (TargetEntity != null)
			{
				DeadEyeModeModel.Instance.RecordLockedTarget(TargetEntity);
			}
			EventSystem.Instance.Emit(EEventName.DeadEyeModeTargetPointLocked);
			LockedSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}
}
