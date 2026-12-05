using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerReviewItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		TowerNameText,
		StarNumberText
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

	public override void Refresh(int towerId, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(towerId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.AreaName);
		int areaStars = TowerModel.Instance.GetAreaStars(value.Difficulty, value.AreaNum, useHandle: true);
		GetText(1).SetText(areaStars.ToString(), true);
	}
}
