using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationDynamicScrollViewFindContext
{
	public Vector LastListenerPosition = Vector.Create();

	public UINavigationWrapMode WrapMode;

	public UINavigationPriorityMode PriorityMode = (UINavigationPriorityMode)1;

	public bool IsVertical;

	public double NavigateTolerance;

	public double NavigateToleranceReverse;

	public UUIScrollViewWithScrollbarComponent ScrollView;

	public NavigationGroup GroupConfig;

	public bool NegativeDirection;

	public bool Reversed;

	public TsUiNavigationBehaviorListener? LastListener;

	public EDynamicScrollViewFindNextType NextType;

	public bool NeedWaitScroll;

	public bool IsScrollToEdge;

	public float VerticalScrollValue;

	public float HorizontalScrollValue;

	public NavigationDynamicScrollViewFindContext()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
	}
}
