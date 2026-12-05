using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationRoguelikeGridToggle : NavigationToggle
{
	public NavigationRoguelikeGridToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override bool OnHandlePointerSelect(ULGUIPointerEventData eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		ULGUIBehaviour? selectable = Selectable;
		UUIExtendToggle val = (UUIExtendToggle)(object)((selectable is UUIExtendToggle) ? selectable : null);
		if ((int)val.ToggleState == 0 && eventData != null && (int)eventData.inputType == 1 && val.bToggleOnSelect)
		{
			UiNavigationNewController.Instance.InteractClickByListener(Listener);
		}
		ScrollToSelectableComponent(val);
		if (!IsAllowNavigationByGroup())
		{
			return false;
		}
		return true;
	}

	protected override bool OnIsIgnoreScrollOrLayoutCheck()
	{
		return true;
	}
}
