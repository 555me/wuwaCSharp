using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class ManipulateAimUnit : HudUnitBase
{
	private enum EChildType
	{
		TargetItem,
		WeaknessItem,
		AnimStart,
		AnimClose,
		AnimStartAim,
		AnimCloseAim,
		AnimLoopAim
	}

	private const int CLOSE_ANIM_TIME = 200;

	private UUIItem? TargetItem;

	private UUIItem? WeaknessItem;

	private bool ExistAnim;

	private TimerHandle? CloseTimer;

	private Action? CloseAnimCallback;

	private bool IsActive;

	private bool IsTargetItemActive;

	protected override void OnRegisterComponent()
	{
		if (ResourceId == "UiView_Sight")
		{
			ExistAnim = true;
		}
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (ExistAnim)
		{
			num2 = 7;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			span = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUIItem));
			num++;
			span[num] = (4, typeof(UUIItem));
			num++;
			span[num] = (5, typeof(UUIItem));
			num++;
			span[num] = (6, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	protected override void OnStart()
	{
		TargetItem = GetItem(0);
		WeaknessItem = GetItem(1);
		IsTargetItemActive = false;
		TargetItem.SetUIActive(false);
		InitAllTweenAnim();
		PlayStartAnim();
	}

	protected override void OnBeforeDestroy()
	{
		TargetItem = null;
		WeaknessItem = null;
		CloseAnimCallback = null;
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

	public void SetTargetAimVisible(bool isVisible)
	{
		if (TargetItem != null && IsTargetItemActive != isVisible)
		{
			IsTargetItemActive = isVisible;
			if (!ExistAnim)
			{
				TargetItem.SetUIActive(isVisible);
			}
			else if (isVisible)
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

	public void SetIsWeakness(bool isWeakness)
	{
		if (WeaknessItem != null && WeaknessItem.IsUIActiveSelf() != isWeakness)
		{
			WeaknessItem.SetUIActive(isWeakness);
		}
	}

	private void InitAllTweenAnim()
	{
		if (ExistAnim)
		{
			InitTweenAnim(2);
			InitTweenAnim(3);
			InitTweenAnim(4);
			InitTweenAnim(5);
			InitTweenAnim(6);
		}
	}

	public void PlayStartAnim()
	{
		IsActive = true;
		StopCloseAnim();
		TryPlayTweenAnim(2);
	}

	public void PlayCloseAnim()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		if (!IsActive)
		{
			return;
		}
		IsActive = false;
		DestroyCloseTimer();
		if (InAsyncLoading())
		{
			CloseAnimCallback?.Invoke();
			return;
		}
		CloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnCloseAnimTimerEnd();
		}), 200f, (Stat)null, (string)null, true, 1f);
		TryPlayTweenAnim(3);
	}

	private void OnCloseAnimTimerEnd()
	{
		CloseTimer = null;
		CloseAnimCallback?.Invoke();
	}

	public void StopCloseAnim()
	{
		DestroyCloseTimer();
		TryStopTweenAnim(3);
	}

	private void DestroyCloseTimer()
	{
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
		}
	}

	public void SetCloseAnimCallback(Action closeAnimCallback)
	{
		CloseAnimCallback = closeAnimCallback;
	}

	public void PlayStartAimAnim()
	{
		if (IsActive)
		{
			TryPlayTweenAnim(4);
		}
	}

	public void PlayCloseAimAnim()
	{
		if (IsActive)
		{
			TryPlayTweenAnim(5);
		}
	}

	public void PlayLoopAimAnim()
	{
		if (IsActive)
		{
			TryPlayTweenAnim(6);
		}
	}

	public void StopLoopAimAnim()
	{
		if (IsActive)
		{
			TryStopTweenAnim(6);
		}
	}

	private void TryPlayTweenAnim(int componentType)
	{
		if (ExistAnim)
		{
			PlayTweenAnim(componentType);
		}
	}

	private void TryStopTweenAnim(int componentType)
	{
		if (ExistAnim)
		{
			StopTweenAnim(componentType);
		}
	}
}
