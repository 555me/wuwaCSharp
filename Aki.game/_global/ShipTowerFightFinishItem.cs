using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTowerFightFinishItem : GridProxyAbstract<ShipTowerFightFinishItemData>
{
	private static class EChildType
	{
		public const int TextTotalScore = 0;

		public const int TextScoreA = 1;

		public const int TextScoreB = 2;

		public const int TextTotalTitle = 3;

		public const int TextTitleA = 4;

		public const int TextTitleB = 5;
	}

	private ShipTowerFightFinishItemData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText))
		};
	}

	public void Refresh(ShipTowerFightFinishItemData data)
	{
		ItemData = data;
		int num = data.ScoreA + data.ScoreB;
		GetText(0).SetText(num.ToString(), true);
		GetText(1).SetText(data.ScoreA.ToString(), true);
		GetText(2).SetText(data.ScoreB.ToString(), true);
		GetText(3).ShowTextNew(data.TotalTitle);
		GetText(4).ShowTextNew(data.TitleA);
		GetText(5).ShowTextNew(data.TitleB);
	}

	public override void Refresh(ShipTowerFightFinishItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}
}
