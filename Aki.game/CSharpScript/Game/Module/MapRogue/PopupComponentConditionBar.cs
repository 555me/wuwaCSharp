using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentConditionBar : UiPanelBase
{
	public Action? ButtonCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(ButtonCallBackInternal)) };
	}

	public void SetTextByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetTextByText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public UUISprite GetIconSprite()
	{
		return GetSprite(0);
	}

	public void SetSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(bVisible);
	}

	public void SetButtonVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(bVisible);
	}

	private void ButtonCallBackInternal()
	{
		ButtonCallBack?.Invoke();
	}
}
