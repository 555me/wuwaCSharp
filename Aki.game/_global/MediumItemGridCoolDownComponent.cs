using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridCoolDownComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int CoolDownPercentSprite = 0;

		public const int CoolDownText = 1;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is IMediumItemGridCoolDownComponentParams { CoolDown: var coolDown, TotalCdTime: var totalCdTime }))
		{
			return;
		}
		if (!coolDown.HasValue || coolDown.Value == 0f || !totalCdTime.HasValue || totalCdTime.Value == 0f)
		{
			SetActive(visibility: false);
			return;
		}
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(coolDown.Value / totalCdTime.Value);
		}
		SetActive(visibility: true);
		UUIText text = GetText(1);
		if (coolDown.Value < (float)MediumItemGridModel.Instance.ItemGridCoolDownSecond)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "ItemCdTime_Second", new _003C_003Ez__ReadOnlySingleElementList<object>(coolDown.Value.ToString("F1")));
			return;
		}
		int timeValue = TimeUtil.Instance.CalculateRemainingTime(coolDown.Value, (ETimeType)1).TimeValue;
		if ((double)coolDown.Value < TimeUtil.Instance.Hour)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "ItemCdTime_Minute", new _003C_003Ez__ReadOnlySingleElementList<object>(timeValue));
		}
		else if (coolDown.Value < (float)TimeUtil.Instance.OneDaySeconds)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "ItemCdTime_Hour", new _003C_003Ez__ReadOnlySingleElementList<object>(timeValue));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "ItemCdTime_Day", new _003C_003Ez__ReadOnlySingleElementList<object>(timeValue));
		}
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemCD";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
