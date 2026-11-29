using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TutorialPageItem : UiPanelBase
{
	private enum EPagesDotComponents
	{
		SprDot
	}

	private readonly UUIItem? UUIItem;

	public TutorialPageItem(UUIItem UUIItem)
	{
		this.UUIItem = UUIItem;
	}

	public void Init()
	{
		CreateThenShowByActor(((UActorComponent)UUIItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void UpdateShow(bool isShow)
	{
		GetItem(0).SetUIActive(isShow);
	}
}
