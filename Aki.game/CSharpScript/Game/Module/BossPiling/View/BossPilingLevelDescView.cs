using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingLevelDescView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		CaptionItem,
		Toggle1,
		Toggle2,
		MonsterDesc,
		LevelDesc,
		Layout
	}

	protected List<BossPilingLevelDescInfo> LevelInfo = new List<BossPilingLevelDescInfo>();

	protected bool IsFirst = true;

	protected PopupCaptionItem CaptionItem;

	protected GenericLayout<ShipTowerMonsterInfoItem, ShipTowerMonsterInfoItemData> Layout;

	protected LevelSequencePlayer LevelSequence;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIGridLayout));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickedFirst));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickedSecond));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		LevelSequence = new LevelSequencePlayer(GetRootItem());
		BossPilingLevelDetailInfo bossPilingLevelDetailInfo = OpenParam as BossPilingLevelDetailInfo;
		IsFirst = bossPilingLevelDetailInfo.IsFirst;
		LevelInfo = bossPilingLevelDetailInfo.LevelList;
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetHelpBtnActive(state: false);
		Layout = new GenericLayout<ShipTowerMonsterInfoItem, ShipTowerMonsterInfoItemData>((UUILayoutBase)(object)GetGridLayout(5), CreateItem);
		if (IsFirst)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		RefreshPanel();
	}

	protected void RefreshPanel()
	{
		LevelSequence.PlayOrReplaySequenceByName("Switch");
		BossPilingLevelDescInfo bossPilingLevelDescInfo = (IsFirst ? LevelInfo[0] : LevelInfo[1]);
		string text = (StringUtils.IsBlank(bossPilingLevelDescInfo.MonsterDesc) ? "BossPilingActivity_DungeonDetail17" : bossPilingLevelDescInfo.MonsterDesc);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
		string text3 = (StringUtils.IsBlank(bossPilingLevelDescInfo.LevelDesc) ? "BossPilingActivity_DungeonDetail17" : bossPilingLevelDescInfo.LevelDesc);
		UUIText? text4 = GetText(4);
		if (text4 != null)
		{
			text4.ShowTextNew(text3);
		}
		RefreshLayout();
	}

	protected void RefreshLayout()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		BossPilingLevelDescInfo bossPilingLevelDescInfo = (IsFirst ? LevelInfo[0] : LevelInfo[1]);
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(bossPilingLevelDescInfo.LevelId);
		List<ShipTowerMonsterInfoItemData> list = new List<ShipTowerMonsterInfoItemData>();
		InstanceDungeon value = config.Value;
		foreach (int item2 in value.MonsterPreviewIter())
		{
			Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(item2);
			ShipTowerMonsterInfoItemData shipTowerMonsterInfoItemData = new ShipTowerMonsterInfoItemData();
			MonsterInfo val = monsterInfoConfig.Value;
			shipTowerMonsterInfoItemData.Title = val.Name ?? "";
			value = config.Value;
			shipTowerMonsterInfoItemData.Level = value.EntityLevel;
			val = monsterInfoConfig.Value;
			shipTowerMonsterInfoItemData.MonsterIcon = val.Icon;
			object obj;
			if (!monsterInfoConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = monsterInfoConfig.GetValueOrDefault();
				obj = val.ElementIdArray();
			}
			int[] array = (int[])obj;
			shipTowerMonsterInfoItemData.ElementList = ((array != null) ? new List<int>(array) : new List<int>());
			ShipTowerMonsterInfoItemData item = shipTowerMonsterInfoItemData;
			list.Add(item);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	private void OnClickedFirst(EToggleState state)
	{
		IsFirst = true;
		RefreshPanel();
	}

	private void OnClickedSecond(EToggleState state)
	{
		IsFirst = false;
		RefreshPanel();
	}

	private ShipTowerMonsterInfoItem CreateItem()
	{
		return new ShipTowerMonsterInfoItem();
	}
}
