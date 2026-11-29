using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.Popup;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class BlackFlowerRewardPreviewListItem : UiPanelBase, IGridProxy<TLevelDropReward>
{
	private class EComponents
	{
		public const int TxtRewardTitle = 0;

		public const int PnlCurrent = 1;

		public const int PnlGridLayout = 2;

		public const int ItemGrid = 3;
	}

	private int DropId;

	public IScrollViewDelegate<IGridProxy<TLevelDropReward>, TLevelDropReward>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	private GenericLayout<CSharpScript.Game.Module.WorldMap.SubViews.Popup.RewardItem, TPreviewItem>? ItemsLayout { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		ItemsLayout = new GenericLayout<CSharpScript.Game.Module.WorldMap.SubViews.Popup.RewardItem, TPreviewItem>((UUILayoutBase)(object)GetGridLayout(2), CreateRewardItemFunc);
	}

	public void Refresh(TLevelDropReward data, bool isSelected, int gridIndex)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		DropId = data.DropId;
		Nullable config = ConfigDropPackageById.GetConfig(DropId, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "BlackFlower_Reward_Title");
		GetItem(1).SetUIActive(false);
		List<TPreviewItem> list = new List<TPreviewItem>();
		DropPackage value = config.Value;
		foreach (DicIntInt item2 in value.DropPreviewIter())
		{
			DicIntInt current = item2;
			TPreviewItem item = new TPreviewItem
			{
				ItemId = current.Key,
				Count = current.Value
			};
			list.Add(item);
		}
		ItemsLayout?.RefreshByData(list);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(TLevelDropReward data, int gridIndex)
	{
		return GridIndex;
	}

	private CSharpScript.Game.Module.WorldMap.SubViews.Popup.RewardItem CreateRewardItemFunc()
	{
		return new CSharpScript.Game.Module.WorldMap.SubViews.Popup.RewardItem();
	}
}
