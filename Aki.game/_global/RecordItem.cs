using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class RecordItem : UiPanelBase
{
	private WheelTowerScoreItem? ScoreItem;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ScoreItem = new WheelTowerScoreItem(this, GetItem(3));
	}

	public void Refresh(bool isRoundTotal)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		int selectedRound = instance.SelectedRound;
		bool flag = (isRoundTotal ? instance.HasChallengeAnyRound() : instance.IsRoundChallenged(selectedRound));
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (flag)
		{
			int score = (isRoundTotal ? instance.GetRoundTotalScore(selectedRound) : instance.GetRoundScore(selectedRound));
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(score.ToString(), true);
			}
			EScoreLevel scoreLevel = (isRoundTotal ? instance.GetTotalScoreLevel(score) : instance.GetRoundScoreLevel(score));
			ScoreItem?.Refresh(scoreLevel);
		}
	}
}
