using CSharpScript.Game.Ui;
using UnrealEngine;

internal class StarItem : UiPanelBase
{
	public StarItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}
}
