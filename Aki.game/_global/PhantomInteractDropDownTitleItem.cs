using System;
using System.Collections.Generic;
using UnrealEngine;

public class PhantomInteractDropDownTitleItem : TitleItemBase<int>
{
	private enum EComponent
	{
		TxtOption
	}

	public PhantomInteractDropDownTitleItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void ShowTemp(int data, DropDownItemBase<int> selectedItemObj)
	{
		UUIText text = GetText(0);
		string textStringId = PhantomInteractDropDownItemOptionTextId.TextIds[data];
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}
}
