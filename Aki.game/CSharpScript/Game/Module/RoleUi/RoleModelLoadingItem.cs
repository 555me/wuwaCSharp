using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class RoleModelLoadingItem : UiPanelBase
{
	private class EComponent
	{
		public const int IconItem = 0;
	}

	private bool CacheActiveState = true;

	private TimerHandle? TimerHandle;

	private bool IsOpen = true;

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
		RefreshLoadingActive();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimerHandle();
	}

	private void ClearTimerHandle()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void RefreshLoadingActive()
	{
		SetActive(CacheActiveState && IsOpen);
	}

	public void SetLoadingOpen(bool value)
	{
		IsOpen = value;
	}

	public void SetLoadingActive(bool value)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (CacheActiveState == value)
		{
			return;
		}
		CacheActiveState = value;
		if (value)
		{
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				ClearTimerHandle();
				RefreshLoadingActive();
			}), 300f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ClearTimerHandle();
			RefreshLoadingActive();
		}
	}

	public void SetIconPosition(FVector2D position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAnchorOffset(position);
		}
	}
}
