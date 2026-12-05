using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class TitleItemBase<TData> : UiPanelBase
{
	public TitleItemBase(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public abstract void ShowTemp(TData data, DropDownItemBase<TData> selectedItemObj);
}
