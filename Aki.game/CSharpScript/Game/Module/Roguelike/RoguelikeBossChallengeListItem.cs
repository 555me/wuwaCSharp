using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeListItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int PnlBossItemLayout = 1;

		public const int UiItemRougueBossItem = 2;
	}

	private GenericLayout<RoguelikeBossChallengeBossItem, RoguelikeBossChallengeBossData>? BossItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<RoguelikeBossChallengeBossItem> gridProxyCreateFunction = CreateBossItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		BossItemLayout = new GenericLayout<RoguelikeBossChallengeBossItem, RoguelikeBossChallengeBossData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void RefreshBossList(List<RoguelikeBossChallengeBossData> dataList, int currentBossId)
	{
		BossItemLayout?.RefreshByData(dataList, () =>
		{
			OnBossListRefreshed(currentBossId);
		});
	}

	private void OnBossListRefreshed(int currentBossId)
	{
		if (BossItemLayout != null)
		{
			List<RoguelikeBossChallengeBossItem> layoutItemList = BossItemLayout.GetLayoutItemList();
			int num = layoutItemList.Count - 1;
			for (int i = 0; i < layoutItemList.Count; i++)
			{
				layoutItemList[i].SetArrowVisible(i < num);
			}
			PlayCurrentBossSwitchSequence(layoutItemList, currentBossId);
		}
	}

	private void PlayCurrentBossSwitchSequence(List<RoguelikeBossChallengeBossItem> itemList, int currentBossId)
	{
		if (currentBossId == 0)
		{
			return;
		}
		foreach (RoguelikeBossChallengeBossItem item in itemList)
		{
			if (item.IsCurrentBoss(currentBossId))
			{
				item.PlaySwitchSequence();
				break;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		BossItemLayout = null;
	}

	private RoguelikeBossChallengeBossItem CreateBossItem()
	{
		return new RoguelikeBossChallengeBossItem
		{
			ShowCurrentArrow = true
		};
	}
}
