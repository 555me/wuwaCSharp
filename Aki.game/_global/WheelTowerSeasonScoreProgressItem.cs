using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerSeasonScoreProgressItem : UiPanelBase
{
	private GenericLayout<WheelTowerSeasonScoreItem, IWheelTowerSeasonScoreData>? ScoreRewardLayout;

	public Action? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<WheelTowerSeasonScoreItem> gridProxyCreateFunction = InitScoreItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		ScoreRewardLayout = new GenericLayout<WheelTowerSeasonScoreItem, IWheelTowerSeasonScoreData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private WheelTowerSeasonScoreItem InitScoreItem()
	{
		return new WheelTowerSeasonScoreItem
		{
			OnClickToGet = OnClickToGet
		};
	}

	public void Refresh(int curScore, List<IWheelTowerSeasonScoreData> rewardList)
	{
		if (rewardList.Count != 0)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(curScore.ToString(), true);
			}
			ScoreRewardLayout?.RefreshByData(rewardList);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_SeasonScore_TotalScore");
		}
	}
}
