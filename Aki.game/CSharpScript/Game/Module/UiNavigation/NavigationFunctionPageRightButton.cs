using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationFunctionPageRightButton : NavigationButton
{
	public NavigationFunctionPageRightButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnButtonClick()
	{
		if (PanelHandle?.GetType() == ESpecialPanelHandleDefine.FunctionView)
		{
			(PanelHandle as FunctionViewPanelHandle)?.FindNextFocusListener();
		}
	}
}
