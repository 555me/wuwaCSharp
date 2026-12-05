namespace CSharpScript.Game.Module.UiNavigation;

public class FindNavigationByListener : FindActionBase
{
	public override void FindNavigation(FindNavigationResult result)
	{
		TsUiNavigationBehaviorListener listener = Params[0] as TsUiNavigationBehaviorListener;
		PanelConfig.CommonFindNavigationByListener(result, listener, needWaitRegister: true);
	}
}
