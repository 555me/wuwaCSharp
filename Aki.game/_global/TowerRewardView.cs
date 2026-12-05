using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerRewardView : UiViewBase
{
	private enum EChildType
	{
		ScrollView,
		ReceivedStarText
	}

	private GenericScrollViewNew<TowerRewardItem, TowerReward>? RewardScroll;

	public TowerRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<TowerRewardItem, TowerReward>(GetScrollViewWithScrollbar(0), RefreshItem);
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		RewardScroll = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)OnTowerRewardReceived);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)OnTowerRewardReceived);
	}

	private void RefreshView()
	{
		int difficulty = (int)(OpenParam ?? ((object)TowerModel.Instance.CurrentSelectDifficulties));
		List<TowerReward> difficultyReward = TowerModel.Instance.GetDifficultyReward(difficulty);
		if (difficultyReward != null)
		{
			difficultyReward.Sort((TowerReward a, TowerReward b) =>
			{
				int valueOrDefault = ((a.IsReceived == true) ? 1 : 0);
				int valueOrDefault2 = ((b.IsReceived == true) ? 1 : 0);
				return (valueOrDefault != valueOrDefault2) ? (valueOrDefault - valueOrDefault2) : (a.Index - b.Index);
			});
			RewardScroll.RefreshByData(difficultyReward);
			GetText(1).SetText(TowerModel.Instance.GetDifficultyMaxStars(difficulty) + "/" + TowerModel.Instance.GetDifficultyAllStars(difficulty), true);
		}
	}

	private TowerRewardItem RefreshItem()
	{
		return new TowerRewardItem();
	}

	private void OnTowerRewardReceived()
	{
		RefreshView();
	}
}
