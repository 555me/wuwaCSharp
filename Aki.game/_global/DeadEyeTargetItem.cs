using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DeadEyeTargetItem(in FVectorDouble TargetLocation, Vector2D AimRange, EntityHandle? TargetEntity = null) : CommonMarkItem(in TargetLocation)
{
	private class EViewComponent
	{
		public const int RootButton = 0;

		public const int PanelNotLock = 1;

		public const int PanelLocked = 2;

		public const int InsideItem = 3;

		public const int OutsideItem = 4;

		public const int OutsideNormalItem = 5;

		public const int OutsideLockItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeTargetItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadEyeTargetItem deadEyeTargetItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				UniTask val2;
				if (deadEyeTargetItem.IsLocked)
				{
					if (deadEyeTargetItem.LockedSequencePlayer != null)
					{
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						val2 = deadEyeTargetItem.LockedSequencePlayer.PlaySequenceAsync("Close", stopPromise);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00a4;
					}
				}
				else if (deadEyeTargetItem.NotLockSequencePlayer != null)
				{
					CustomPromise<bool> stopPromise2 = new CustomPromise<bool>();
					val2 = deadEyeTargetItem.NotLockSequencePlayer.PlaySequenceAsync("Close", stopPromise2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_012d;
				}
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
				goto end_IL_000e;
				IL_00a4:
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
	private struct _003CPlayClickSequence_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeadEyeTargetItem _003C_003E4__this;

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
			DeadEyeTargetItem deadEyeTargetItem = _003C_003E4__this;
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
				if (deadEyeTargetItem.LockedSequencePlayer != null)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = deadEyeTargetItem.LockedSequencePlayer.PlaySequenceAsync("Click", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayClickSequence_003Ed__18>(ref val, ref this);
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

	private bool IsHover;

	private bool IsLockedInner;

	private LevelSequencePlayer? LockedSequencePlayer;

	private LevelSequencePlayer? NotLockSequencePlayer;

	private LevelSequencePlayer? OutsideItemSequencePlayer;

	public readonly Vector2D AimRange = AimRange;

	public readonly EntityHandle? TargetEntity = TargetEntity;

	public bool IsLocked
	{
		get
		{
			return IsLockedInner;
		}
		set
		{
			IsLockedInner = value;
			OnLockStateChange(value);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(1);
		NotLockSequencePlayer = new LevelSequencePlayer(item);
		UUIItem item2 = GetItem(2);
		LockedSequencePlayer = new LevelSequencePlayer(item2);
		UUIItem item3 = GetItem(4);
		OutsideItemSequencePlayer = new LevelSequencePlayer(item3);
		UpdatePositionAndRotation();
		IsLocked = false;
	}

	protected override void OnAfterShow()
	{
		InRangeStateChanged(IsInRange(), bFirst: true);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__15))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
	}

	public override void OnTick(float delta)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null && GetActive() && DeadEyeModeModel.Instance.ViewStartSequenceFinish)
		{
			base.OnTick(delta);
			bool flag = CheckIsHover(RootItem.GetAnchorOffset());
			if (flag != IsHover)
			{
				OnHoverStateChanged(flag);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayClickSequence_003Ed__18))]
	public UniTask PlayClickSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayClickSequence_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayClickSequence_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnScreenPositionChanged(bool bInRange)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		if (!bInRange && item != null)
		{
			FRotator val = new FRotator
			{
				Yaw = (float)Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * (180f / (float)Math.PI)
			};
			item.SetUIRelativeRotation(ref val);
		}
	}

	protected override void InRangeStateChanged(bool bInRange, bool bFirst = false)
	{
		UUIItem? item = GetItem(3);
		UUIItem item2 = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(bInRange);
		}
		if (item2 != null)
		{
			item2.SetUIActive(!bInRange && !IsLocked);
		}
		if (!GetActive() || IsHideOrHiding)
		{
			return;
		}
		if (bInRange)
		{
			if (IsLocked)
			{
				LockedSequencePlayer?.PlayLevelSequenceByName(bFirst ? "Start" : "ShowView");
			}
			else
			{
				NotLockSequencePlayer?.PlayLevelSequenceByName("Start");
			}
			OutsideItemSequencePlayer?.PlayLevelSequenceByName("Close");
		}
		else
		{
			if (IsLocked)
			{
				LockedSequencePlayer?.PlayLevelSequenceByName("Close");
			}
			else
			{
				NotLockSequencePlayer?.PlayLevelSequenceByName("Close");
			}
			OutsideItemSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	private void OnHoverStateChanged(bool bHover)
	{
		IsHover = bHover;
		EventSystem.Instance.Emit(EEventName.DeadEyeModeTargetPointCanLockStateChange, IsHover);
		LockTarget();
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
		if (IsLocked)
		{
			return;
		}
		if (!DeadEyeModeModel.Instance.CheckEnergyEnoughLockTarget())
		{
			Log.Instance.Info((ELogModule)40, (ELogAuthor)19, "当前能量不足以再射一发子弹", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsLocked = true;
		if (TargetEntity != null)
		{
			DeadEyeModeModel.Instance.RecordLockedTarget(TargetEntity);
		}
		EventSystem.Instance.Emit(EEventName.DeadEyeModeTargetPointLocked);
		LockedSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	private void OnLockStateChange(bool bLock)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!bLock);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(bLock);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(bLock);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(!bLock);
		}
		if (bLock && TargetEntity != null)
		{
			DeadEyeModeController.Instance.EnableSingleEntityHighlight(TargetEntity, ETargetHighlightType.Locked);
		}
	}
}
