using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View;

public class SettlementTargetItem(ITargetDescribeAndScore config) : UiPanelBase
{
	private enum EViewComponent
	{
		AchieveBg,
		TargetText,
		AchieveItem
	}

	public readonly ITargetDescribeAndScore Config = config;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(Config.DescribeTextKey);
		}
		double score = SlidingBlocksModel.Instance.GameData.Score;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(score >= (double)Config.Score);
		}
	}
}
