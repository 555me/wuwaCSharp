using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerScoreLevelTargetItem : GridProxyAbstract<WheelTowerScoreLevelTargetData>
{
	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(WheelTowerScoreLevelTargetData data, bool isSelected, int gridIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById(data.LevelId);
		if (scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_ScoreReach", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Score));
			bool flag = WheelTowerModel.Instance.GetRoundTotalScore(WheelTowerModel.Instance.SelectedRound) >= data.Score;
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
			UUIText? text = GetText(3);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(!flag);
			}
		}
	}
}
