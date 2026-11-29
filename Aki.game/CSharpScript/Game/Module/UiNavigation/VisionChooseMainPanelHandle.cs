using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiNavigation;

public class VisionChooseMainPanelHandle : SpecialPanelHandleBase
{
	private List<TsUiNavigationBehaviorListener>? ChangeListenerListInternal;

	public bool IsFindChangeListenerList;

	public List<TsUiNavigationBehaviorListener> ChangeListenerList
	{
		get
		{
			if (ChangeListenerListInternal == null)
			{
				ChangeListenerListInternal = new List<TsUiNavigationBehaviorListener>(DefaultNavigationListener);
				if (ChangeListenerListInternal.Count >= 2)
				{
					List<TsUiNavigationBehaviorListener>? changeListenerListInternal = ChangeListenerListInternal;
					List<TsUiNavigationBehaviorListener> changeListenerListInternal2 = ChangeListenerListInternal;
					TsUiNavigationBehaviorListener value = ChangeListenerListInternal[1];
					TsUiNavigationBehaviorListener value2 = ChangeListenerListInternal[0];
					changeListenerListInternal[0] = value;
					changeListenerListInternal2[1] = value2;
				}
			}
			return ChangeListenerListInternal;
		}
	}

	public VisionChooseMainPanelHandle(string type)
		: base(type)
	{
	}

	protected override List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		if (IsFindChangeListenerList)
		{
			return ChangeListenerList;
		}
		if (!isDefault)
		{
			return DefaultNavigationListener;
		}
		if (UiNavigationGlobalData.VisionReplaceViewFindDefault)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindVisionTabItemListener(DefaultNavigationListener[0]);
			if (tsUiNavigationBehaviorListener != null)
			{
				return new List<TsUiNavigationBehaviorListener> { tsUiNavigationBehaviorListener };
			}
			return DefaultNavigationListener;
		}
		return ChangeListenerList;
	}

	protected override void OnNotifyFindResult(FindNavigationResult result)
	{
		if (!result.IsInLoopingProcess())
		{
			UiNavigationGlobalData.VisionReplaceViewFindDefault = true;
			IsFindChangeListenerList = false;
		}
	}

	private TsUiNavigationBehaviorListener? FindVisionTabItemListener(TsUiNavigationBehaviorListener listener)
	{
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		NavigationGroup navigationGroup = GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			return null;
		}
		foreach (TsUiNavigationBehaviorListener listener2 in navigationGroup.ListenerList)
		{
			if (tsUiNavigationBehaviorListener == null && listener2.IsCanFocus())
			{
				tsUiNavigationBehaviorListener = listener2;
			}
			if (listener2.IsInScrollOrLayoutCanFocus())
			{
				return listener2;
			}
		}
		return tsUiNavigationBehaviorListener;
	}
}
