using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityTurntableDailyPanel : UiPanelBase
{
	private class EDailyComponents
	{
		public const int Layout = 0;

		public const int Item = 1;
	}

	private GenericLayout<ActivityTurntableDailyItem, ActivityTaskData>? DailyItemLayout;

	protected ActivityTurntableData ActivityBaseData;

	public ActivityTurntableDailyPanel(ActivityTurntableData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DailyItemLayout = new GenericLayout<ActivityTurntableDailyItem, ActivityTaskData>((UUILayoutBase)(object)GetVerticalLayout(0), CreateDailyItem);
	}

	public void Refresh()
	{
		DailyItemLayout.RefreshByData(ActivityBaseData.GetAllTurntableDailyQuestData());
	}

	private ActivityTurntableDailyItem CreateDailyItem()
	{
		return new ActivityTurntableDailyItem();
	}
}
