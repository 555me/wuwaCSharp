using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FollowShootAutoAimUnit : HudUnitBase
{
	private enum EChildType
	{
		TargetItem,
		AnimStart,
		AnimClose,
		AnimStartAim,
		AnimCloseAim,
		AnimLoopAim,
		RingAim
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FollowShootAutoAimUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FollowShootAutoAimUnit CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				CS_0024_003C_003E8__locals11.StopTweenAnim(1);
				CS_0024_003C_003E8__locals11.PlayTweenAnim(2);
				if (CS_0024_003C_003E8__locals11.CloseAnimPromise == null)
				{
					CS_0024_003C_003E8__locals11.DestroyCloseAnimTimer();
					CS_0024_003C_003E8__locals11.CloseAnimPromise = new CustomPromise();
					CS_0024_003C_003E8__locals11.CloseAnimTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals11.CloseAnimTimer = null;
						if (CS_0024_003C_003E8__locals11.CloseAnimPromise != null)
						{
							CS_0024_003C_003E8__locals11.CloseAnimPromise.SetResult();
							CS_0024_003C_003E8__locals11.CloseAnimPromise = null;
						}
					}), 200f, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals11.CloseAnimPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00e2;
				}
				Log.Instance.Warn((ELogModule)173, (ELogAuthor)17, "重复隐藏FollowShootAutoAimUnit", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00e2:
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

	private UUIItem? TargetItem;

	private TimerHandle? CloseAnimTimer;

	private CustomPromise? CloseAnimPromise;

	private bool IsActive;

	private bool IsTargetItemActive;

	private UUIItem? RingAimItem;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		TargetItem = GetItem(0);
		RingAimItem = GetItem(6);
		IsTargetItemActive = false;
		TargetItem.SetUIActive(false);
		InitAllTweenAnim();
		IsActive = true;
	}

	protected override void OnAfterShow()
	{
		StopTweenAnim(2);
		PlayTweenAnim(1);
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__11))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TargetItem = null;
		DestroyCloseAnimTimer();
		base.OnBeforeDestroy();
	}

	public void SetTargetItemOffset(float x, float y)
	{
		if (TargetItem != null)
		{
			TargetItem.SetAnchorOffsetX(x);
			TargetItem.SetAnchorOffsetY(y);
		}
	}

	public void SetTargetAimVisible(bool isVisible, bool isTargetChanged)
	{
		if (TargetItem != null && IsTargetItemActive != isVisible)
		{
			IsTargetItemActive = isVisible;
			TargetItem.SetUIActive(isVisible);
			if (isVisible)
			{
				TargetItem.SetUIActive(true);
				PlayStartAimAnim();
				PlayLoopAimAnim();
			}
			else
			{
				StopLoopAimAnim();
				PlayCloseAimAnim();
			}
		}
	}

	public void SetRingAimVisible(bool isVisible)
	{
		if (RingAimItem != null)
		{
			RingAimItem.SetUIActive(isVisible);
		}
	}

	private void DestroyCloseAnimTimer()
	{
		if (CloseAnimTimer != null)
		{
			TimerSystem.Instance.Remove(CloseAnimTimer);
			CloseAnimTimer = null;
		}
		if (CloseAnimPromise != null)
		{
			CloseAnimPromise.SetResult();
			CloseAnimPromise = null;
		}
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(1);
		InitTweenAnim(2);
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
	}

	public void PlayStartAimAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(3);
		}
	}

	public void PlayCloseAimAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(4);
		}
	}

	public void PlayLoopAimAnim()
	{
		if (IsActive)
		{
			PlayTweenAnim(5);
		}
	}

	public void StopLoopAimAnim()
	{
		if (IsActive)
		{
			StopTweenAnim(5);
		}
	}
}
