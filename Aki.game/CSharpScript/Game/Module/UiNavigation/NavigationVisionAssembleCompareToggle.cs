using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationVisionAssembleCompareToggle : NavigationToggle
{
	public NavigationVisionAssembleCompareToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override void OnToggleClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		(PanelHandle as VisionAssemblePanelHandle).IsInCompare = (int)state == 1;
	}
}
