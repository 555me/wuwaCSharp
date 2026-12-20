using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoSubViewButton : UiPanelBase
{
	private Action<EArchipelagoSubType>? ClickedFunc;

	protected EArchipelagoSubType Type;

	public ArchipelagoSubViewButton(EArchipelagoSubType type)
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
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickedButton)) };
	}

	public void SetProgressText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetFinishState(bool b)
	{
		((UUIItem)GetSprite(3)).SetUIActive(b);
		((UUIItem)GetSprite(4)).SetUIActive(!b);
	}

	public void RefreshRedDot(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void SetFunction(Action<EArchipelagoSubType> func)
	{
		ClickedFunc = func;
	}

	private void OnClickedButton()
	{
		ClickedFunc?.Invoke(Type);
	}
}
