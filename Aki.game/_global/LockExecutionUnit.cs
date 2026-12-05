using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LockExecutionUnit : HudUnitBase
{
	private enum EChildType
	{
		AnimStart,
		AnimLoop,
		AnimClose
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LockExecutionUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LockExecutionUnit CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				CS_0024_003C_003E8__locals10.StopTweenAnim(0);
				CS_0024_003C_003E8__locals10.StopTweenAnim(1);
				if (CS_0024_003C_003E8__locals10.PlayCloseAnim)
				{
					if (CS_0024_003C_003E8__locals10.Promise != null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "重复调用隐藏", default(ReadOnlySpan<(string, object)>));
						CS_0024_003C_003E8__locals10.Promise.SetResult();
					}
					CS_0024_003C_003E8__locals10.Promise = new CustomPromise();
					CS_0024_003C_003E8__locals10.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals10.OnCloseAnimTimerEnd();
					}), 200f, (Stat)null, (string)null, true, 1f);
					CS_0024_003C_003E8__locals10.PlayTweenAnim(2);
					UniTask promise = CS_0024_003C_003E8__locals10.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00f1;
				}
				goto end_IL_000e;
				IL_00f1:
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

	private const int CLOSE_ANIM_TIME = 200;

	private TimerHandle? CloseTimer;

	private bool PlayCloseAnim;

	private CustomPromise? Promise;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RootItem.SetAnchorAlign((UIAnchorHorizontalAlign)2, (UIAnchorVerticalAlign)2);
		InitTweenAnim(0);
		InitTweenAnim(1);
		InitTweenAnim(2);
	}

	public void TryShow()
	{
		if (!IsShowOrShowing)
		{
			Show();
		}
	}

	protected override void OnAfterShow()
	{
		StopTweenAnim(2);
		PlayTweenAnim(0);
		PlayTweenAnim(1);
	}

	public void TryHide(bool playCloseAnim)
	{
		PlayCloseAnim = playCloseAnim;
		if (!IsHideOrHiding)
		{
			Hide();
		}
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
		}
	}
}
