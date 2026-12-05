using System;
using System.Collections.Generic;
using UnrealEngine;

public class PhantomInteractDropDownItem : DropDownItemBase<int>
{
	private enum EComponent
	{
		TogOption,
		TxtOption
	}

	public PhantomInteractDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(int data)
	{
		UUIText text = GetText(1);
		string textStringId = PhantomInteractDropDownItemOptionTextId.TextIds[data];
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}
}
