using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GrapplingHookTracked : UiPanelBase
{
	private enum EChildType
	{
		DirectionItem,
		TrackedButton
	}

	private bool IsTrackedActivated;

	private Vector? TargetLocation;

	public GrapplingHookTracked(UUIItem parentItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CreateThenShowByResourceIdAsync("UiItem_GsTracked", parentItem, usePool: true), (Action)(() =>
		{
			IsTrackedActivated = true;
		})));
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedTrackedButton));
		BtnBindInfo = list2;
	}

	public void Refresh(in FVector2D screenPosition, Vector targetLocation)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (IsTrackedActivated)
		{
			UUIItem? item = GetItem(0);
			FRotator val = new FRotator
			{
				Yaw = (float)(Math.Atan2(screenPosition.Y, screenPosition.X) * 57.2957763671875 - 90.0)
			};
			item.SetUIRelativeRotation(ref val);
			RootItem.SetAnchorOffset(screenPosition);
			TargetLocation = targetLocation;
		}
	}

	private void OnClickedTrackedButton()
	{
		if (TargetLocation != null)
		{
			BattleUiControl.Instance.FocusToTargetLocation(TargetLocation);
		}
	}

	public bool GetIsTrackedActivated()
	{
		return IsTrackedActivated;
	}

	protected override void OnBeforeDestroy()
	{
		IsTrackedActivated = false;
		TargetLocation = null;
	}
}
