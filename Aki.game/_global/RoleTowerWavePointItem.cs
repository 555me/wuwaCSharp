using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerWavePointItem : GridProxyAbstract<RoleTowerFloorPointData>
{
	private static class EChildType
	{
		public const int SprPoint = 0;

		public const int SprPointFrame = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(RoleTowerFloorPointData data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		UUISprite sprite2 = GetSprite(1);
		if (sprite != null)
		{
			bool isPassed = data.IsPassed;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(isPassed, ref val);
		}
		if (sprite2 != null)
		{
			bool isPassed2 = data.IsPassed;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(isPassed2, ref val);
		}
	}
}
