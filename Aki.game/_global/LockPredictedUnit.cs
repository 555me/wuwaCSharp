using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LockPredictedUnit : HudUnitBase
{
	private enum EChildType
	{
		Arrow,
		CenterPoint,
		AnimStart,
		AnimClose
	}

	private enum EVisibleReason
	{
		Default
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LockPredictedUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LockPredictedUnit CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals5.PlayCloseAnim();
					CS_0024_003C_003E8__locals5.Promise = new CustomPromise();
					CS_0024_003C_003E8__locals5.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals5.OnCloseAnimTimerEnd();
					}), 200f, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals5.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__8>(ref val, ref this);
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

	private const int CLOSE_ANIM_TIME = 200;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(2);
		InitTweenAnim(3);
	}

	protected override void OnAfterShow()
	{
		PlayStartAnim();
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

	public void Activate()
	{
		SetVisible(bVisible: true);
	}

	public void Deactivate()
	{
		SetVisible(bVisible: false);
	}

	private void PlayStartAnim()
	{
		StopTweenAnim(3);
		PlayTweenAnim(2);
	}

	private void PlayCloseAnim()
	{
		StopTweenAnim(2);
		PlayTweenAnim(3);
	}
}
