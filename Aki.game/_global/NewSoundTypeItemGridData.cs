using System;
using UnrealEngine;

public class NewSoundTypeItemGridData : MultiTemplateGridDataBase<INewSoundTypeItemData, NewSoundTypeItem>
{
	private Action<int, UUIExtendToggle> ToggleFunc;

	private Func<int, bool> CanToggleChange;

	public NewSoundTypeItemGridData(INewSoundTypeItemData data, Action<int, UUIExtendToggle> toggleFunc, Func<int, bool> canToggleChange)
	{
		Data = data;
		ToggleFunc = toggleFunc;
		CanToggleChange = canToggleChange;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override NewSoundTypeItem CreateProxy()
	{
		NewSoundTypeItem newSoundTypeItem = new NewSoundTypeItem();
		newSoundTypeItem.BindOnToggleFunc(ToggleFunc);
		newSoundTypeItem.BindCanToggleExecuteChange(CanToggleChange);
		return newSoundTypeItem;
	}
}
