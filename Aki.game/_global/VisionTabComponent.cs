using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionTabComponent : UiPanelBase
{
	private enum EComponent
	{
		ToggleOne,
		ToggleTwo
	}

	private Action? OnClickToggleOne;

	private Action? OnClickToggleTwo;

	public VisionTabComponent(UUIItem actor)
	{
		CreateThenShowByActor(((UActorComponent)actor).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnToggleOne)),
			(1, new Action<EToggleState>(OnToggleTwo))
		};
	}

	private void OnToggleOne(EToggleState toggleState)
	{
		OnClickToggleOne?.Invoke();
	}

	private void OnToggleTwo(EToggleState toggleState)
	{
		OnClickToggleTwo?.Invoke();
	}

	public void SetToggleOneButtonClick(Action call)
	{
		OnClickToggleOne = call;
	}

	public void SetToggleTwoButtonClick(Action call)
	{
		OnClickToggleTwo = call;
	}
}
