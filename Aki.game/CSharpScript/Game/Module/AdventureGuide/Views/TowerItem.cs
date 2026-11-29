using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class TowerItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(data);
		if (towerInfo.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			TowerConfig value = towerInfo.Value;
			instance.SetLocalTextNew(text, value.AreaName);
			TowerModel instance2 = TowerModel.Instance;
			value = towerInfo.Value;
			int difficulty = value.Difficulty;
			value = towerInfo.Value;
			int areaAllStars = instance2.GetAreaAllStars(difficulty, value.AreaNum);
			TowerModel instance3 = TowerModel.Instance;
			value = towerInfo.Value;
			int difficulty2 = value.Difficulty;
			value = towerInfo.Value;
			int areaStars = instance3.GetAreaStars(difficulty2, value.AreaNum);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "PeriodicityChallenge_ScoreText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				areaStars.ToString(),
				areaAllStars.ToString()
			}));
			GetItem(0).SetUIActive(areaStars < areaAllStars);
			GetItem(1).SetUIActive(areaStars >= areaAllStars);
		}
	}
}
