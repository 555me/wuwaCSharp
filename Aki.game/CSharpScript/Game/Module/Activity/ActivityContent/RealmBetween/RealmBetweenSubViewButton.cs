using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenSubViewButton : UiPanelBase
{
	private Action<ERealmBetweenSubType>? ClickedFunc;

	protected ERealmBetweenSubType Type;

	public RealmBetweenSubViewButton(ERealmBetweenSubType type)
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
			(3, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickedButton)) };
	}

	public void SetProgressText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SeFinishIconState(bool b)
	{
		((UUIItem)GetSprite(3)).SetUIActive(b);
	}

	public void RefreshRedDot(bool bVisible)
	{
		GetItem(2).SetUIActive(bVisible);
	}

	public void SetFunction(Action<ERealmBetweenSubType> func)
	{
		ClickedFunc = func;
	}

	private void OnClickedButton()
	{
		ClickedFunc?.Invoke(Type);
	}
}
