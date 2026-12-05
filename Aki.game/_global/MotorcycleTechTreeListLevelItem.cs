using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleTechTreeListLevelItem : GridProxyAbstract<IMotorTechLevelPoint>
{
	private class EMotorTechLevelItemComponent
	{
		public const int TxtLevelTitle = 0;

		public const int TxtDesc = 1;

		public const int CurLevelItem = 2;

		public const int BgItem = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(IMotorTechLevelPoint data, bool isSelected, int gridIndex)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int targetLevel = data.TargetLevel;
		int curLevel = data.CurLevel;
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(2);
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		bool flag = gridIndex % 2 != 0;
		Nullable val = item.changeColor;
		item.SetChangeColor(flag, ref val);
		bool flag2 = curLevel > targetLevel;
		bool flag3 = curLevel == targetLevel;
		bool flag4 = curLevel < targetLevel;
		string text3 = "";
		if (flag2)
		{
			text3 = "ece5d8";
		}
		else if (flag3)
		{
			text3 = "fff7b4";
		}
		else if (flag4)
		{
			text3 = "adadad";
		}
		((UUIItem)text).SetColor(FColor.FromHex(text3));
		item2.SetUIActive(flag3);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(data.Title, (string)null);
		LguiUtil.Instance.SetLocalTextNew(text, "MotorBike_CurrentTechTree_TechLevelInfo", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { targetLevel, localTextNew }));
		LguiUtil.Instance.SetLocalTextNew(text2, data.Desc);
	}
}
