using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiNavigation;

public class RouletteViewPanelHandle : SpecialPanelHandleBase
{
	private List<TsUiNavigationBehaviorListener>? ChangeListenerList;

	public RouletteViewPanelHandle(string type)
		: base(type)
	{
	}

	protected override List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		if (isDefault)
		{
			return DefaultNavigationListener;
		}
		if (!UiNavigationLogic.HasActiveListenerInGroup(GetNavigationGroup("Group2")))
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = DefaultNavigationListener[0];
			if (tsUiNavigationBehaviorListener.GetNavigationGroup()?.LastSelectListener != null)
			{
				TsUiNavigationBehaviorListener lastSelectListener = tsUiNavigationBehaviorListener.GetNavigationGroup().LastSelectListener;
				DefaultNavigationListener[0] = lastSelectListener;
			}
			return DefaultNavigationListener;
		}
		if (ChangeListenerList == null)
		{
			ChangeListenerList = new List<TsUiNavigationBehaviorListener>(DefaultNavigationListener);
			if (ChangeListenerList.Count >= 2)
			{
				List<TsUiNavigationBehaviorListener>? changeListenerList = ChangeListenerList;
				List<TsUiNavigationBehaviorListener> changeListenerList2 = ChangeListenerList;
				TsUiNavigationBehaviorListener value = ChangeListenerList[1];
				TsUiNavigationBehaviorListener value2 = ChangeListenerList[0];
				changeListenerList[0] = value;
				changeListenerList2[1] = value2;
			}
		}
		return ChangeListenerList;
	}
}
