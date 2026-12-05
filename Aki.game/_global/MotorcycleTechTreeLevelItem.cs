using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleTechTreeLevelItem : GridProxyAbstract<IMotorTechLevelPoint>
{
	private class EMotorTechLevelItemComponent
	{
		public const int SprLevel = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public override void Refresh(IMotorTechLevelPoint data, bool isSelected, int gridIndex)
	{
		int targetLevel = data.TargetLevel;
		bool uIActive = data.CurLevel >= targetLevel;
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
	}
}
