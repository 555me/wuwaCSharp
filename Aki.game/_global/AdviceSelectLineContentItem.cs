using CSharpScript.Game.Ui;
using UnrealEngine;

internal class AdviceSelectLineContentItem : UiPanelBase
{
	public AdviceSelectLineContentItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}
}
