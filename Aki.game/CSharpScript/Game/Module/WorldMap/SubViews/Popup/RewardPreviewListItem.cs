using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Popup;

public class RewardPreviewListItem : UiPanelBase, IGridProxy<TLevelDropReward>
{
	public static class EComponents
	{
		public const int TxtRewardTitle = 0;

		public const int PnlCurrent = 1;

		public const int PnlGridLayout = 2;

		public const int ItemGrid = 3;
	}

	private TLevelDropReward? DropRewardData;

	private GenericLayout<RewardItem, TPreviewItem>? ItemsLayout;

	public IScrollViewDelegate<IGridProxy<TLevelDropReward>, TLevelDropReward>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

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
		ItemsLayout = new GenericLayout<RewardItem, TPreviewItem>((UUILayoutBase)(object)GetGridLayout(2), CreateRewardItemFunc);
	}

	public void Refresh(TLevelDropReward data, bool isSelected, int gridIndex)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		DropRewardData = data;
		int worldLevel = data.WorldLevel;
		Nullable config = ConfigDropPackageById.GetConfig(data.DropId, true);
		int num = WorldLevelModel.Instance?.CurWorldLevel ?? 0;
		bool uIActive = worldLevel == num;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "World_Level_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(worldLevel));
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		List<TPreviewItem> list = new List<TPreviewItem>();
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(calabashLevel);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			DropPackage value = config.Value;
			if (num3 >= value.DropPreviewLength)
			{
				break;
			}
			value = config.Value;
			Nullable val = value.DropPreview(num2);
			InventoryConfig instance = InventoryConfig.Instance;
			DicIntInt value2 = val.Value;
			ItemConfig itemConfigData = instance.GetItemConfigData(value2.Key);
			CalabashLevel value3 = calabashConfigByLevel.Value;
			int valueOrDefault = value3.GetQualityDropWeight(itemConfigData.QualityId).GetValueOrDefault();
			if (itemConfigData == null || Array.IndexOf(itemConfigData.ShowTypes, 41) < 0 || valueOrDefault > 0)
			{
				TPreviewItem item2 = default;
				value2 = val.Value;
				item2.ItemId = value2.Key;
				value2 = val.Value;
				item2.Count = value2.Value;
				list.Add(item2);
			}
			num2++;
		}
		list.Sort((TPreviewItem a, TPreviewItem b) => a.ItemId - b.ItemId);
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

	private RewardItem CreateRewardItemFunc()
	{
		return new RewardItem();
	}
}
