using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ReputationRewardsView : UiViewBase
{
	private enum EReputationRewardsView
	{
		ScrollView
	}

	private GenericScrollView<InfluenceRewardItem>? ScrollView;

	private InfluenceInstance? Influence;

	public ReputationRewardsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		int id = (int)OpenParam;
		Influence = InfluenceReputationModel.Instance.GetInfluenceInstance(id);
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollView<InfluenceRewardItem>(GetScrollViewWithScrollbar(0), InitItem);
	}

	private ILayoutItem<InfluenceRewardItem> InitItem(object data, UUIItem uiItem, int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		InfluenceRewardItem influenceRewardItem = new InfluenceRewardItem(uiItem);
		bool isReceived = Influence.RewardIndex >= index;
		influenceRewardItem.UpdateItem((IntPair)data, isReceived);
		return new LayoutItem<InfluenceRewardItem>
		{
			Key = index,
			Value = influenceRewardItem
		};
	}

	protected override void OnAfterShow()
	{
		ScrollView.RefreshByData(Influence.GetReward());
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView.ClearChildren();
		ScrollView = null;
	}
}
