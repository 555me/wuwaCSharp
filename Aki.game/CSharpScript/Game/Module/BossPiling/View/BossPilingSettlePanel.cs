using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingSettlePanel : UiPanelBase
{
	private enum EPanel
	{
		TxtTitle,
		TxtNum,
		PanelNew,
		PanelTarget,
		TargetItem
	}

	protected GenericLayout<BossPilingSettleScoreTabItem, BossPilingScoreTabInfo> Layout;

	protected BossPilingSettleNotify LevelInfo;

	public BossPilingSettlePanel(BossPilingSettleNotify levelInfo)
	{
		LevelInfo = levelInfo;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<BossPilingSettleScoreTabItem, BossPilingScoreTabInfo>((UUILayoutBase)(object)GetVerticalLayout(3), CreateItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		int challengeLevelId = LevelInfo.ChallengeLevelId;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(LevelInfo.IsUpdateBossHpNum);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew("BossPilingActivity_Dungeon14");
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{LevelInfo.BossHpNum}", true);
		}
		List<BossPilingScoreTabInfo> list = new List<BossPilingScoreTabInfo>();
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(challengeLevelId).Value;
		for (int i = 0; i < value.Achievement().Length; i++)
		{
			int num = value.Achievement()[i];
			BossPilingScoreTabInfo item2 = new BossPilingScoreTabInfo
			{
				BossHp = num,
				Quality = i + 1,
				IsAchieve = (LevelInfo.BossHpNum >= num)
			};
			list.Add(item2);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
	}

	private BossPilingSettleScoreTabItem CreateItem()
	{
		return new BossPilingSettleScoreTabItem();
	}
}
