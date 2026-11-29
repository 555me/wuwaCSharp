using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaSkillLevelItem : UiPanelBase
{
	private enum EComponents
	{
		LevelPointSprite
	}

	public MechaSkillLevelItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnBeforeShow()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
	}

	public void SetData(bool visible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(visible);
	}
}
