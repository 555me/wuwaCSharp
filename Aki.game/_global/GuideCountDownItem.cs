using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuideCountDownItem : UiPanelBase
{
	private enum EGuideCountDownItem
	{
		Circular,
		Needle2
	}

	private readonly float TotalCountDown;

	private readonly Rotator Rotator;

	private UUISprite? CircularItem;

	private UUIItem? NeedleItem;

	public GuideCountDownItem(float totalCountDown)
	{
		TotalCountDown = totalCountDown;
		Rotator = Rotator.Create(0f, 0f, 0f);
	}

	public void Init(UUIItem item)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CircularItem = GetSprite(0);
		NeedleItem = (UUIItem?)(object)GetSprite(1);
		CircularItem.SetFillAmount(1f);
		Rotator.Set(0f, 0f, 0f);
		UUIItem? needleItem = NeedleItem;
		FRotator val = Rotator.ToUeRotator();
		needleItem.SetUIRelativeRotation(ref val);
		RootItem.SetUIActive(true);
	}

	public void OnDurationChange(float remainDuration)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowOrShowing)
		{
			float num = remainDuration / TotalCountDown;
			CircularItem.SetFillAmount(num);
			Rotator.Set(0f, (num - 1f) * 360f, 0f);
			UUIItem? needleItem = NeedleItem;
			FRotator val = Rotator.ToUeRotator();
			needleItem.SetUIRelativeRotation(ref val);
		}
	}
}
