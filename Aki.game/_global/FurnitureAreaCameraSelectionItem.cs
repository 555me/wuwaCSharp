using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureAreaCameraSelectionItem : UiPanelBase
{
	public Action? PreBtnClickDelegate;

	public Action? NextBtnClickDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickPreBtn)),
			(4, new Action(OnClickNextBtn))
		};
	}

	public void Refresh(string name)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
	}

	private void OnClickPreBtn()
	{
		PreBtnClickDelegate?.Invoke();
	}

	private void OnClickNextBtn()
	{
		NextBtnClickDelegate?.Invoke();
	}
}
