using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillLine : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite))
		};
	}

	public void Refresh(bool isUnlock, int offset, int pos)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (isUnlock)
		{
			((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("AA9B6AFF"));
		}
		else
		{
			((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("43434380"));
		}
		GetItem(0).SetUIActive(offset == 0);
		GetItem(3).SetUIActive(pos == 1 && offset == 1);
		GetItem(2).SetUIActive(pos == 1 && offset == -1);
	}
}
