using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookSubViewButton : UiPanelBase
{
	private Action<ERoadBookSubType>? ClickedFunc;

	protected ERoadBookSubType Type;

	public RoadBookSubViewButton(ERoadBookSubType type)
	{
		Type = type;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickedButton)) };
	}

	public void SetProgressText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void RefreshRedDot(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void SetFunction(Action<ERoadBookSubType> func)
	{
		ClickedFunc = func;
	}

	private void OnClickedButton()
	{
		ClickedFunc?.Invoke(Type);
	}
}
