using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreScoreSubTitleItem : UiPanelBase
{
	private class EChildType
	{
		public const int DesText = 0;

		public const int NumText = 1;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshText(IRewardExploreScoreBelongHalfAreaItem data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.DescriptionTextId);
		GetText(1).SetText(data.Target, true);
	}
}
