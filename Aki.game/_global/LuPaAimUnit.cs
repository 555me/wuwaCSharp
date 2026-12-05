using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LuPaAimUnit : HudUnitBase
{
	private enum EChildType
	{
		ProgressSprite,
		StateItem1,
		StateItem2,
		AniStart,
		AniClose,
		AniSwitch
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LuPaAimUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected Obj, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LuPaAimUnit CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.StopTweenAnim(5);
					CS_0024_003C_003E8__locals7.StopTweenAnim(3);
					CS_0024_003C_003E8__locals7.PlayTweenAnim(4);
					CS_0024_003C_003E8__locals7.Promise = new CustomPromise();
					CS_0024_003C_003E8__locals7.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals7.OnCloseAnimTimerEnd();
					}), 100f, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals7.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__10>(ref val, ref this);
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

	private const int CLOSE_ANIM_TIME = 100;

	private bool TargetVisible;

	private bool IsInitLockState;

	private bool LockState;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
	}

	protected override void OnBeforeShow()
	{
		StopTweenAnim(4);
		PlayTweenAnim(3);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__10))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseAnimTimerEnd()
	{
		CloseTimer = null;
		Promise.SetResult();
		Promise = null;
	}

	protected override void OnBeforeDestroy()
	{
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
			Promise = null;
		}
	}

	public void SetTargetVisible(bool visible)
	{
		TargetVisible = visible;
		SetVisible(visible);
	}

	public bool GetTargetVisible()
	{
		return TargetVisible;
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility || TargetVisible)
		{
			base.SetActive(visibility);
		}
	}

	public void SetProgress(float percent)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(percent);
		}
	}

	public void SetLockState(bool hasTarget)
	{
		if (LockState != hasTarget || !IsInitLockState)
		{
			LockState = hasTarget;
			GetItem(1).SetUIActive(!hasTarget);
			GetItem(2).SetUIActive(hasTarget);
			if (!IsInitLockState)
			{
				IsInitLockState = true;
			}
			if (IsShowOrShowing)
			{
				PlayTweenAnim(5);
			}
		}
	}
}
