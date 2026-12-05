using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeActivityTabView : UiTabViewBase
{
	private class ERoguelikeActivityTabViewDefine
	{
		public const int DungeonScrollView = 0;

		public const int DungeonScrollViewItem = 1;

		public const int TxtItemCount = 2;

		public const int TxtTime = 3;

		public const int TabContent = 4;

		public const int TabContentItem = 5;
	}

	public List<RoguelikeActivityTabItem> TabList = new List<RoguelikeActivityTabItem>();

	public int SelectIndex;

	public GenericScrollView<RoguelikeActivityTabInstanceItem>? ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = new GenericScrollView<RoguelikeActivityTabInstanceItem>(GetScrollViewWithScrollbar(0), CreateItem);
		IReadOnlyList<RogueSeason> rogueSeasonConfigList = RoguelikeConfig.Instance.GetRogueSeasonConfigList();
		for (int i = 0; i < rogueSeasonConfigList.Count; i++)
		{
			RogueSeason val = rogueSeasonConfigList[i];
			RoguelikeActivityTabItem roguelikeActivityTabItem = new RoguelikeActivityTabItem(val.Id, i);
			UUIItem val2 = LguiUtil.Instance.CopyItem(GetItem(5), (USceneComponent?)(object)GetItem(4));
			roguelikeActivityTabItem.SetRootActor(((UActorComponent)val2).GetOwner());
			TabList.Add(roguelikeActivityTabItem);
			if (i == 0)
			{
				roguelikeActivityTabItem.SetToggleState((EToggleState)1);
				RogueSeason val3 = rogueSeasonConfigList[i];
				OnSelectSeason(val3.Id, i);
			}
		}
		GetItem(5).SetUIActive(false);
	}

	private ILayoutItem<RoguelikeActivityTabInstanceItem> CreateItem(object data, UUIItem uiItem, int index)
	{
		RoguelikeActivityTabInstanceItem roguelikeActivityTabInstanceItem = new RoguelikeActivityTabInstanceItem((int)data);
		roguelikeActivityTabInstanceItem.SetRootActor(((UActorComponent)uiItem).GetOwner());
		return new LayoutItem<RoguelikeActivityTabInstanceItem>
		{
			Key = index,
			Value = roguelikeActivityTabInstanceItem
		};
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.RoguelikeSelectSeason, OnSelectSeason);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.RoguelikeSelectSeason, OnSelectSeason);
	}

	protected void OnSelectSeason(int seasonId, int selectIndex)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		TabList[SelectIndex]?.SetToggleState((EToggleState)0);
		SelectIndex = selectIndex;
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(seasonId);
		InventoryModel instance = InventoryModel.Instance;
		RogueSeason value = rogueSeasonConfigById.Value;
		int itemCountByConfigId = instance.GetItemCountByConfigId(value.PointItem);
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId(seasonId);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(2);
		object[] array = new object[2] { itemCountByConfigId, null };
		RogueParam value2 = paramConfigBySeasonId.Value;
		array[1] = value2.PointItemMaxCount;
		instance2.SetLocalTextNew(text, "Roguelike_ActivityTab_Currency", new _003C_003Ez__ReadOnlyArray<object>(array));
		InstanceDungeonEntranceConfig instance3 = InstanceDungeonEntranceConfig.Instance;
		value = rogueSeasonConfigById.Value;
		Nullable config = instance3.GetConfig(value.InstanceDungeonEntrance);
		GenericScrollView<RoguelikeActivityTabInstanceItem>? scrollView = ScrollView;
		InstanceDungeonEntrance value3 = config.Value;
		int[] data = value3.InstanceDungeonList();
		value3 = config.Value;
		scrollView.RefreshByData(data, value3.InstanceDungeonListLength);
	}

	protected override void OnBeforeShow()
	{
		OnSelectSeason(TabList[SelectIndex].SeasonId, SelectIndex);
	}
}
