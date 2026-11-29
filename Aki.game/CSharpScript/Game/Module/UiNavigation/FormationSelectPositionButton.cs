using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationSelectPositionButton : NavigationButton
{
	public FormationSelectPositionButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override void OnNotifyFocusListener(bool isSameListener)
	{
		FormationViewDragController.SetGamePadSelectPosition(int.Parse(ParamList[0]));
	}
}
