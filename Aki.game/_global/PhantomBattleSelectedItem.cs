using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomBattleSelectedItem : UiPanelBase
{
	private enum ESelectedItemComponent
	{
		SelectedItem,
		SelectedNumText,
		DecomposeItem,
		DecomposeButton
	}

	public PhantomBattleSelectedItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		GetItem(0).SetUIActive(true);
		GetItem(2).SetUIActive(false);
	}

	public void UpdateSelectedItem(int current, int sum)
	{
		string text = "";
		text = ((current == sum) ? $"<color=#ffffff>{current}</color><color=#ffffff>/{sum}</color>" : $"<color=#9d2437>{current}</color><color=#ffffff>/{sum}</color>");
		GetText(1).SetText(text, true);
	}
}
