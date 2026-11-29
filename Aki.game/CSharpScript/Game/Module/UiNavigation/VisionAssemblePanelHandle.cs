using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class VisionAssemblePanelHandle : SpecialPanelHandleBase
{
	private List<TsUiNavigationBehaviorListener>? TempListenerList;

	public bool IsInCompare { get; set; }

	public VisionAssemblePanelHandle(string type)
		: base(type)
	{
	}

	protected override void OnInit()
	{
		EventSystem.Instance.Add(EEventName.OnVisionAssembleNavigationRefresh, (Delegate)new Action<bool>(RefreshNavigation));
	}

	protected override void OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionAssembleNavigationRefresh, (Delegate)new Action<bool>(RefreshNavigation));
	}

	protected override List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		if (isDefault)
		{
			return base.OnGetSuitableNavigationListenerList(isDefault);
		}
		if (TempListenerList == null)
		{
			TempListenerList = new List<TsUiNavigationBehaviorListener>();
			foreach (TsUiNavigationBehaviorListener item in DefaultNavigationListener)
			{
				if (item.IsScrollOrLayoutActor())
				{
					TempListenerList.Add(item);
				}
			}
		}
		return TempListenerList;
	}

	private void RefreshNavigation(bool isCompareTrigger)
	{
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		if (isCompareTrigger)
		{
			UiNavigationModel.Instance.MarkMoveInstantly();
		}
	}
}
