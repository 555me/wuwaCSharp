using System;

namespace CSharpScript.Game.Module.UiNavigation;

public class CommonFilterResetComponent : LongTimeToTriggerComponent
{
	[StaticVariableRuleIgnore]
	private static readonly string[] ListenerGroupNameArray = new string[2] { "Group1", "Group2" };

	public CommonFilterResetComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void ClickButton(string tag)
	{
		UiNavigationNewController.Instance.ClickButton(tag);
		ResetToFindListener();
	}

	protected void ResetToFindListener()
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null && currentNavigationFocusListener.IsScrollOrLayoutActor() && Array.IndexOf(ListenerGroupNameArray, currentNavigationFocusListener.GroupName) >= 0 && currentNavigationFocusListener.PanelConfig != null)
		{
			FindNavigationByListener findNavigationByListener = new FindNavigationByListener();
			findNavigationByListener.PanelConfig = currentNavigationFocusListener.PanelConfig;
			findNavigationByListener.AddParam(new object[1] { currentNavigationFocusListener });
			currentNavigationFocusListener.PanelConfig.SetFindNavigationAction(findNavigationByListener);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
	}
}
