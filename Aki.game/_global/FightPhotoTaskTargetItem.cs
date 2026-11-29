using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoTaskTargetItem : GridProxyAbstract<string>
{
	private enum EComponents
	{
		SpriteUnFinished,
		SpriteFinished,
		TextGoal
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(string data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data);
	}

	public void SetIsFinished(bool isFinished)
	{
		((UUIItem)GetSprite(1)).SetUIActive(isFinished);
		((UUIItem)GetSprite(0)).SetUIActive(!isFinished);
	}
}
