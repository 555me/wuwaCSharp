using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerResultScoreList : UiPanelBase
{
	private class ScoreInfoItem : GridProxyAbstract<WheelTowerResultScoreInfoItemData>
	{
		private WheelTowerScoreItem? ScoreItem;

		private LevelSequencePlayer? Player;

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			ScoreItem = new WheelTowerScoreItem(this, GetItem(1));
			Player = new LevelSequencePlayer(RootItem);
		}

		protected override void OnBeforeDestroy()
		{
			Player?.Clear();
		}

		public override void Refresh(WheelTowerResultScoreInfoItemData data, bool isSelected, int gridIndex)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(data.Desc);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(data.Score, true);
			}
			ScoreItem?.Refresh(data.ScoreLevel);
			Player?.PlaySequencePurely("Start");
		}
	}

	private GenericLayout<ScoreInfoItem, WheelTowerResultScoreInfoItemData>? ScoreList;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)RootItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
		UUIVerticalLayout val = (UUIVerticalLayout)(object)((componentByClass is UUIVerticalLayout) ? componentByClass : null);
		if (val != null)
		{
			ScoreList = new GenericLayout<ScoreInfoItem, WheelTowerResultScoreInfoItemData>((UUILayoutBase)(object)val, CreateScoreInfoItem);
		}
	}

	private ScoreInfoItem CreateScoreInfoItem()
	{
		return new ScoreInfoItem();
	}

	public void Refresh(int totalScore, int roundScore)
	{
		SetUiActive(visibility: true);
		WheelTowerModel instance = WheelTowerModel.Instance;
		ScoreList?.RefreshByData(new _003C_003Ez__ReadOnlyArray<WheelTowerResultScoreInfoItemData>(new WheelTowerResultScoreInfoItemData[2]
		{
			new WheelTowerResultScoreInfoItemData
			{
				Desc = "WheelBattleResult_CurTotalScore",
				Score = totalScore.ToString(),
				ScoreLevel = instance.GetTotalScoreLevel(totalScore)
			},
			new WheelTowerResultScoreInfoItemData
			{
				Desc = "WheelBattleResult_CurScore",
				Score = roundScore.ToString(),
				ScoreLevel = instance.GetRoundScoreLevel(roundScore)
			}
		}));
	}
}
