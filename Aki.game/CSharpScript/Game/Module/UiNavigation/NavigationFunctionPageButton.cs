using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationFunctionPageButton : NavigationButton
{
	public NavigationFunctionPageButton(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnStart()
	{
		if (PanelHandle?.GetType() == ESpecialPanelHandleDefine.FunctionView)
		{
			(PanelHandle as FunctionViewPanelHandle)?.AddNavigationListener(Listener);
		}
	}

	protected override bool OnCheckFindOpposite()
	{
		ULGUIBehaviour? selectable = Selectable;
		UUIItem val = ((selectable != null) ? selectable.GetRootComponent() : null);
		ULGUICanvas val2 = ((val != null) ? val.GetRenderCanvas() : null);
		if (val2 == null || !val2.IsUIVisible(val))
		{
			return false;
		}
		return true;
	}
}
