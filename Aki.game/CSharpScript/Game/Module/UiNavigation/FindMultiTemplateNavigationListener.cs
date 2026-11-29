using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FindMultiTemplateNavigationListener : FindActionBase
{
	public override void FindNavigation(FindNavigationResult result)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!(Params[0] is TsUiNavigationBehaviorListener { ScrollProxy: not null } tsUiNavigationBehaviorListener) || tsUiNavigationBehaviorListener.ScrollProxy.ScrollView == null)
		{
			result.Listener = null;
			result.Result = EFindNavigationResult.CantFocus;
			return;
		}
		UUIScrollViewWithScrollbarComponent? scrollView = tsUiNavigationBehaviorListener.ScrollProxy.ScrollView;
		UUIMultiTemplateScrollViewComponent val = (UUIMultiTemplateScrollViewComponent)(object)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null);
		int num = (int)Params[1];
		UUISelectableComponent navigationComponentByGridIndex = val.GetNavigationComponentByGridIndex(num);
		if (navigationComponentByGridIndex != null)
		{
			AActor owner = ((UActorComponent)navigationComponentByGridIndex).GetOwner();
			result.Listener = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) as TsUiNavigationBehaviorListener;
			result.Result = EFindNavigationResult.CanFocus;
		}
		else if (val.IsInDisplayRange(num, true))
		{
			result.Listener = tsUiNavigationBehaviorListener;
			result.Result = EFindNavigationResult.CanFocus;
		}
		else
		{
			result.Listener = null;
			result.Result = EFindNavigationResult.MultiTemplateScrollViewNotReady;
		}
	}
}
