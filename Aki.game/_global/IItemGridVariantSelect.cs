using System;
using UnrealEngine;

public interface IItemGridVariantSelect
{
	bool IsItemGridVariantSelect { get; }

	void RefreshItemShowState(bool stateState);

	void RefreshReduceButtonShowState(bool stateState);

	UUIItem? GetFinishSelectItem();

	UUIItem? GetFinishMiddleItem();

	UUIItem? GetControlItem();

	UUIButtonComponent? GetReduceButton();

	UUIButtonComponent? GetAddButton();

	void SetAddButtonCallBack(Action call);

	void SetReduceClickEvent(Action call);
}
