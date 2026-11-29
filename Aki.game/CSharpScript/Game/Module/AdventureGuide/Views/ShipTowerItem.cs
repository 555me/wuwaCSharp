using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class ShipTowerItem : GridProxyAbstract<int>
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		ShipTowerStageData stageDataById = ShipTowerModel.Instance.GetStageDataById(data);
		if (stageDataById != null)
		{
			if (stageDataById.IsEndLess)
			{
				GetText(0).SetText("∞", true);
			}
			else
			{
				int orderIndex = stageDataById.OrderIndex;
				string text = ((orderIndex < 10) ? ("0" + orderIndex) : orderIndex.ToString());
				GetText(0).SetText(text, true);
			}
			bool flag = stageDataById.IsUnLocked();
			GetItem(1).SetUIActive(!flag);
			bool flag2 = stageDataById.IsPassed();
			GetItem(2).SetUIActive((!flag2 & flag) && !stageDataById.IsEndLess);
			string stageGradeResIdByScore = stageDataById.GetStageGradeResIdByScore(stageDataById.CurrentScore);
			bool flag3 = stageGradeResIdByScore != null;
			UUITexture texture = GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag3);
			}
			if (flag3)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(stageGradeResIdByScore);
				SetTextureByPath(resourcePath, texture);
			}
		}
	}

	public void SetNextItemClose()
	{
		GetItem(4).SetUIActive(false);
	}
}
