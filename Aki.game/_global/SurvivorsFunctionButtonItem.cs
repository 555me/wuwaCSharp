using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsFunctionButtonItem : UiPanelBase
{
	protected Action? OnBtnClickedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClicked)) };
	}

	private void OnBtnClicked()
	{
		OnBtnClickedCallback?.Invoke();
	}

	protected override void OnStart()
	{
		SetNewItemVisible(bVisible: false);
		SetRedDotVisible(bVisible: false);
	}

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}

	public void SetNewItemVisible(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void SetDescText(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId, args);
	}

	public void SetFunction(Action callback)
	{
		OnBtnClickedCallback = callback;
	}
}
