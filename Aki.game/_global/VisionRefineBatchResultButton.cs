using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class VisionRefineBatchResultButton : UiPanelBase
{
	public Action? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	public void SetText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	private void OnClick()
	{
		if (OnClickCallback != null)
		{
			OnClickCallback();
		}
	}
}
