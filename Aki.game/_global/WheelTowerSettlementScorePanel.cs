using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerSettlementScorePanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshRoundWave(bool isEndless, int curBossRound, int curBossWave, int maxBossWave)
	{
		string textStringId = (isEndless ? "WheelTower_Settlement_RoundScore" : "WheelTower_Settlement_RoundScore_Normal");
		if (isEndless)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[3] { curBossRound, curBossWave, maxBossWave }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curBossWave, maxBossWave }));
		}
	}

	public void RefreshTotalScore(int score)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(score.ToString(), true);
		}
	}

	public void RefreshScoreLevel(int scoreLevel)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById(scoreLevel);
		if (scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(5));
			UUITexture? texture = GetTexture(6);
			if (texture != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value.GridColor));
			}
			UUITexture? texture2 = GetTexture(7);
			if (texture2 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture2).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture3 = GetTexture(8);
			if (texture3 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture3).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture4 = GetTexture(9);
			if (texture4 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture4).SetColor(FColor.FromHex(value.BgColor));
			}
			UUITexture? texture5 = GetTexture(10);
			if (texture5 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture5).SetColor(FColor.FromHex(value.BgLightColor));
			}
			bool flag = scoreLevel == 7;
			UUITexture? texture6 = GetTexture(10);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(!flag);
			}
			UUITexture? texture7 = GetTexture(11);
			if (texture7 != null)
			{
				((UUIItem)texture7).SetUIActive(flag);
			}
			UUIText? text = GetText(3);
			if (text != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)text).SetColor(FColor.FromHex(value.TextColor));
			}
		}
	}
}
