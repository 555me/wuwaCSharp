using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class TipsListView
{
	private GenericLayoutAdd<InstanceDungeonCostTip>? InstanceCostTipView;

	public void Initialize(UUILayoutBase rootLayout)
	{
		InstanceCostTipView = new GenericLayoutAdd<InstanceDungeonCostTip>(rootLayout, OnInstanceRefresh);
	}

	private ILayoutItem<InstanceDungeonCostTip> OnInstanceRefresh(object data, UUIItem uiItem, int index, int originalItemIndex)
	{
		InstanceDungeonCostTip instanceDungeonCostTip = new InstanceDungeonCostTip();
		instanceDungeonCostTip.SetRootActor(((UActorComponent)uiItem).GetOwner());
		return new LayoutItem<InstanceDungeonCostTip>
		{
			Key = data,
			Value = instanceDungeonCostTip
		};
	}

	public InstanceDungeonCostTip AddItemByKey(string key)
	{
		if (InstanceCostTipView.GetLayoutItemByKey(key) is InstanceDungeonCostTip result)
		{
			return result;
		}
		InstanceCostTipView.AddItemToLayout(new object[1] { key });
		InstanceDungeonCostTip instanceDungeonCostTip = InstanceCostTipView.GetLayoutItemByKey(key) as InstanceDungeonCostTip;
		instanceDungeonCostTip.SetStarVisible(visible: false);
		instanceDungeonCostTip.SetIconVisible(visible: false);
		instanceDungeonCostTip.SetLeftIconActive(active: false);
		instanceDungeonCostTip.SetLeftText("");
		instanceDungeonCostTip.SetRightText("");
		return instanceDungeonCostTip;
	}

	public void Clear()
	{
		InstanceCostTipView?.ClearChildren();
	}
}
