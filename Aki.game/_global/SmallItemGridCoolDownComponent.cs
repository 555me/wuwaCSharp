using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class SmallItemGridCoolDownComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		CoolDownPercentSprite,
		CoolDownText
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

	protected override void OnRefresh(object? tempData)
	{
		ISmallItemGridCoolDownComponentParams smallItemGridCoolDownComponentParams = (ISmallItemGridCoolDownComponentParams)tempData;
		float? coolDown = smallItemGridCoolDownComponentParams.CoolDown;
		float? totalCdTime = smallItemGridCoolDownComponentParams.TotalCdTime;
		if (!coolDown.HasValue || !totalCdTime.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		GetSprite(0).SetFillAmount(coolDown.Value / totalCdTime.Value);
		SetActive(visibility: true);
		UUIText text = GetText(1);
		if (coolDown.Value < (float)SmallItemGridModel.Instance.ItemGridCoolDownSecond)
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
		return "UiItem_ItemBCD";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
