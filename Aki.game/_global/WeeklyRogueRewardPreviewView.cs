using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueRewardPreviewView : UiViewBase
{
	private enum EComponents
	{
		TxtDesc,
		GridLayout,
		GridItem
	}

	protected GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	public WeeklyRogueRewardPreviewView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetGridLayout(1), InitCommonGridItem);
		WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
		if (activityDataNew != null)
		{
			GenericLayout<CommonItemSmallItemGrid, TItem>? itemLayout = ItemLayout;
			ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
			RogueWeeklyCycle value = activityDataNew.GetCycleConfig().Value;
			itemLayout.RefreshByData(instance.GetExchangeRewardPreviewRewardList(value.BlackFlowerAward, activityDataNew.WorldLevel));
		}
	}

	private CommonItemSmallItemGrid InitCommonGridItem()
	{
		return new CommonItemSmallItemGrid();
	}
}
