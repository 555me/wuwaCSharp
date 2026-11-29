using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsOddsItem : UiPanelBase
{
	private class EComponent
	{
		public const int OddsText = 0;

		public const int RankText = 1;

		public const int RankItem = 2;

		public const int BetsInfo = 3;
	}

	private int OddsNumber;

	private int Rank;

	private bool IsBet;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShow()
	{
		RefreshUi(OddsNumber, Rank, IsBet);
	}

	public void RefreshUi(int odds, int rank, bool isBet)
	{
		OddsNumber = odds;
		Rank = rank;
		IsBet = isBet;
		if (IsShowOrShowing)
		{
			GetArtText(0).SetText(odds.ToString());
			GetArtText(1).SetText(rank.ToString());
			GetItem(2).SetUIActive(rank > 0);
			GetItem(3).SetUIActive(isBet);
		}
	}

	public void SetItemOffset(FVector2D position)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(position);
		}
	}

	public void SetVisible(bool visible)
	{
		SetActive(visible);
	}
}
