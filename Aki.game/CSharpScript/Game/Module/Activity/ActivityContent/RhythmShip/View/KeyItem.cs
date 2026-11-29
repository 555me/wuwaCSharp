using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class KeyItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipActionById = RhythmShipConfig.Instance.GetRhythmShipActionById(data);
		if (rhythmShipActionById.HasValue)
		{
			RhythmShipAction value = rhythmShipActionById.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = rhythmShipActionById.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
	}
}
