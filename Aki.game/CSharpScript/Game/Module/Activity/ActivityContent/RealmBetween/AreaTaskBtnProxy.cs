using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class AreaTaskBtnProxy : UiPanelBase
{
	private Action? ClickFn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	private void OnClick()
	{
		ClickFn?.Invoke();
	}

	public void SetClickFunction(Action fn)
	{
		ClickFn = fn;
	}

	public void SetText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTextById(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetBtnUiActive(bool value)
	{
		SetUiActive(value);
	}
}
