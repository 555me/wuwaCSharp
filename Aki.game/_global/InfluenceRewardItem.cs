using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.ItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfluenceRewardItem : UiPanelBase
{
	private enum EInfluenceRewardItem
	{
		Title,
		Layout
	}

	private GenericLayoutNew<CommonItemSimpleGridExFinish>? Layout;

	private bool IsReceived;

	public InfluenceRewardItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<CommonItemSimpleGridExFinish>(GetLayoutBase(1), InitItem);
	}

	private ILayoutItem<CommonItemSimpleGridExFinish> InitItem(object data, UUIItem uiItem, int index)
	{
		CommonItemSimpleGridExFinish commonItemSimpleGridExFinish = new CommonItemSimpleGridExFinish(((UActorComponent)uiItem).GetOwner());
		var (itemConfigId, itemCount) = ((int, int))data;
		commonItemSimpleGridExFinish.RefreshItem(itemConfigId, itemCount);
		commonItemSimpleGridExFinish.SetReceived(IsReceived);
		return new LayoutItem<CommonItemSimpleGridExFinish>
		{
			Key = index,
			Value = commonItemSimpleGridExFinish
		};
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearChildren();
		Layout = null;
	}

	public void UpdateItem(IntPair rewardData, bool isReceived)
	{
		IsReceived = isReceived;
		SetRewardTitle(rewardData.Item1);
		List<(int, int)> rewardList = InfluenceReputationModel.Instance.GetRewardList(rewardData.Item2);
		Layout.RebuildLayoutByDataNew(rewardList);
	}

	private void SetRewardTitle(int reputationValue)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalText(text, "ReputationReceive", new _003C_003Ez__ReadOnlySingleElementList<object>(reputationValue));
	}

	public void SetAllReceivedTitle()
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalText(text, "ReputationAllReceived");
	}
}
