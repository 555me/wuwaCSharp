using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerCoverRecordResetScoreItem : UiPanelBase
{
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
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IWheelTowerCoverRecordData oldData, IWheelTowerCoverRecordData newData)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		int totalScore = oldData.TotalScore;
		int totalScore2 = newData.TotalScore;
		EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(totalScore);
		EScoreLevel totalScoreLevel2 = WheelTowerModel.Instance.GetTotalScoreLevel(totalScore2);
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel);
		Nullable scoreLevelConfigById2 = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel2);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(totalScore.ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(totalScore2.ToString(), true);
		}
		NewTowerScoreLevel value;
		if (scoreLevelConfigById.HasValue)
		{
			value = scoreLevelConfigById.Value;
			SetTextureByPath(value.IconSettlement, GetTexture(2));
		}
		if (scoreLevelConfigById2.HasValue)
		{
			value = scoreLevelConfigById2.Value;
			SetTextureByPath(value.IconSettlement, GetTexture(4));
		}
	}
}
