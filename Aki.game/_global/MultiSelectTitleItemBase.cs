using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class MultiSelectTitleItemBase<TData> : UiPanelBase
{
	public MultiSelectTitleItemBase(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	public abstract void ShowMultiSelectTitle(IReadOnlyList<TData> dataList);
}
