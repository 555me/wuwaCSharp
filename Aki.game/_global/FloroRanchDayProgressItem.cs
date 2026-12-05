using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchDayProgressItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int DayText = 0;

		public const int ProgressSprite = 1;

		public const int PointLayout = 2;

		public const int PointItem = 3;
	}

	private GenericLayout<PointItem, IProgressItem> PointLayout;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<PointItem> gridProxyCreateFunction = CreatePointItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		PointLayout = new GenericLayout<PointItem, IProgressItem>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private PointItem CreatePointItem()
	{
		return new PointItem();
	}

	public void RefreshDay(int remindDay, long maxDay)
	{
		List<IProgressItem> list = new List<IProgressItem>();
		for (int i = 1; i <= maxDay; i++)
		{
			list.Add(new ProgressItem
			{
				DayIndex = i,
				IsPassed = (i < maxDay - remindDay + 1)
			});
		}
		PointLayout?.RefreshByData(list, () =>
		{
			float fillAmount = 100f / (float)(maxDay - 1) * (float)(remindDay - 1) / 100f;
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				sprite.SetFillAmount(fillAmount);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "Farm_DayLast", new _003C_003Ez__ReadOnlySingleElementList<object>(remindDay));
		});
	}
}
