namespace CSharpScript.Game.Module.UiNavigation;

public enum EFindNavigationResult
{
	None,
	CanFocus,
	CantFocus,
	LoopOrLayoutDataInit,
	LoopOrLayoutAnimation,
	WaitRegisterToPanelConfig,
	WaitDynamicListener,
	DynamicScrollViewNotReady,
	MultiTemplateScrollViewNotReady
}
