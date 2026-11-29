using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationReFindMultipleScrollGridToggle : NavigationToggle
{
	public NavigationReFindMultipleScrollGridToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override bool OnCanFocusInScrollOrLayout()
	{
		return false;
	}

	protected override void OnToggleClick(EToggleState state)
	{
		if (Listener != null && Listener.HasMultiTemplateScrollView() && Listener.PanelConfig != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollView = Listener.ScrollProxy.ScrollView;
			int gridIndexByChildComponent = ((UUIMultiTemplateScrollViewComponent)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null)).GetGridIndexByChildComponent(Listener.GetSelectableComponent());
			FindMultiTemplateNavigationListener findMultiTemplateNavigationListener = new FindMultiTemplateNavigationListener();
			findMultiTemplateNavigationListener.PanelConfig = Listener.PanelConfig;
			findMultiTemplateNavigationListener.AddParam(new object[2] { Listener, gridIndexByChildComponent });
			findMultiTemplateNavigationListener.AddParam(new object[1] { Listener });
			Listener.PanelConfig.SetFindNavigationAction(findMultiTemplateNavigationListener);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}
}
