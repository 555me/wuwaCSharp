using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FunctionViewPanelHandle(string type) : SpecialPanelHandleBase(type)
{
	private readonly HashSet<AActor> PageLayoutActorSet = new HashSet<AActor>();

	private readonly Dictionary<int, TsUiNavigationBehaviorListener> PageFirstListenerMap = new Dictionary<int, TsUiNavigationBehaviorListener>();

	private readonly HashSet<TsUiNavigationBehaviorListener> PageListenerSet = new HashSet<TsUiNavigationBehaviorListener>();

	private int CurrentPageIndex = 1;

	protected override void OnDefaultNavigationListenerList(TArray<AActor> actorArray)
	{
	}

	protected override TsUiNavigationBehaviorListener OnGetLoopOrLayoutListener(TsUiNavigationBehaviorListener listener)
	{
		return listener;
	}

	public void AddNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		PageListenerSet.Add(listener);
		if (!PageLayoutActorSet.Contains(listener.LayoutActor))
		{
			AActor? layoutActor = listener.LayoutActor;
			UUIItem parentAsUIItem = ((AUIBaseActor)((layoutActor is AUIBaseActor) ? layoutActor : null)).GetUIItem().GetParentAsUIItem();
			int num = parentAsUIItem.GetParentAsUIItem().UIChildren.FindIndex(ref parentAsUIItem);
			PageLayoutActorSet.Add(listener.LayoutActor);
			PageFirstListenerMap[num] = listener;
			if (num == 1)
			{
				SetDefaultListener(num, listener);
			}
		}
	}

	private void SetDefaultListener(int index, TsUiNavigationBehaviorListener listener)
	{
		CurrentPageIndex = index;
		SetNavigationGroupDefaultListener(listener);
		DefaultNavigationListener.Clear();
		DefaultNavigationListener.Add(listener);
	}

	private void FindFocusListener(int index)
	{
		if (PageFirstListenerMap.TryGetValue(index, out TsUiNavigationBehaviorListener value))
		{
			TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
			if (currentNavigationFocusListener == null || !PageListenerSet.Contains(currentNavigationFocusListener))
			{
				SetDefaultListener(index, value);
				return;
			}
			SetDefaultListener(index, value);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
			UiNavigationModel.Instance.SetCursorActiveDelayTime(350f);
		}
	}

	public void FindNextFocusListener()
	{
		FindFocusListener(CurrentPageIndex + 1);
	}

	public void FindPrevFocusListener()
	{
		FindFocusListener(CurrentPageIndex - 1);
	}
}
