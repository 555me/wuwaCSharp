using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationScrollbarData
{
	private List<TsUiNavigationBehaviorListener> ScrollbarList = new List<TsUiNavigationBehaviorListener>();

	private TsUiNavigationBehaviorListener? CurrentListener;

	private UUIScrollViewComponent? CurrentScrollbar;

	private TsUiNavigationBehaviorListener? LastListener;

	private void FindSuitableScrollbar()
	{
		TsUiNavigationBehaviorListener? currentListener = CurrentListener;
		if (currentListener != null && currentListener.IsListenerActive())
		{
			return;
		}
		TsUiNavigationBehaviorListener currentScrollbar = null;
		foreach (TsUiNavigationBehaviorListener scrollbar in ScrollbarList)
		{
			if (scrollbar.IsListenerActive())
			{
				currentScrollbar = scrollbar;
				break;
			}
		}
		SetCurrentScrollbar(currentScrollbar);
	}

	private void SetCurrentScrollbar(TsUiNavigationBehaviorListener? listener)
	{
		if (CurrentListener != null)
		{
			CurrentListener.IsFocusScrollbar = false;
		}
		if (listener != null)
		{
			listener.IsFocusScrollbar = true;
		}
		LastListener = CurrentListener;
		CurrentListener = listener;
		ULGUIBehaviour obj = listener?.GetBehaviorComponent();
		CurrentScrollbar = (UUIScrollViewComponent?)(object)((obj is UUIScrollViewComponent) ? obj : null);
	}

	public void AddScrollbar(List<NavigationGroup> groupArray)
	{
		ScrollbarList.Clear();
		foreach (NavigationGroup item in groupArray)
		{
			foreach (TsUiNavigationBehaviorListener listener in item.ListenerList)
			{
				ScrollbarList.Add(listener);
			}
		}
		ScrollbarList.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) => (int)(aListener.ScrollbarIndex - bListener.ScrollbarIndex));
		FindSuitableScrollbar();
	}

	public void DeleteScrollbar(NavigationGroup? group)
	{
		List<TsUiNavigationBehaviorListener> list = group?.ListenerList;
		if (list == null)
		{
			return;
		}
		foreach (TsUiNavigationBehaviorListener item in list)
		{
			int num = ScrollbarList.IndexOf(item);
			if (num >= 0)
			{
				ScrollbarList.RemoveAt(num);
			}
			if (CurrentListener == item)
			{
				SetCurrentScrollbar(null);
			}
		}
		FindSuitableScrollbar();
	}

	public void ResumeLastListener()
	{
		TsUiNavigationBehaviorListener? lastListener = LastListener;
		if (lastListener != null && ((UnrealObject)lastListener).IsValid() && LastListener.IsListenerActive())
		{
			SetCurrentScrollbar(LastListener);
		}
		else
		{
			FindSuitableScrollbar();
		}
	}

	public TsUiNavigationBehaviorListener GetCurrentListener()
	{
		return CurrentListener;
	}

	public UUIScrollViewComponent GetCurrentScrollbar()
	{
		return CurrentScrollbar;
	}

	public bool HasActiveScrollbarList()
	{
		return ScrollbarList.FindAll((TsUiNavigationBehaviorListener listener) => listener.IsListenerActive()).Count > 1;
	}

	public void FindNextScrollbar()
	{
		if (CurrentListener == null)
		{
			FindSuitableScrollbar();
		}
		else
		{
			int count = ScrollbarList.Count;
			if (count == 1)
			{
				SetCurrentScrollbar(null);
				return;
			}
			int num = ScrollbarList.IndexOf(CurrentListener);
			int num2 = ((num + 1 < count) ? (num + 1) : 0);
			while (num != num2)
			{
				if (!ScrollbarList[num2].IsListenerActive())
				{
					num2 = ((num2 + 1 < count) ? (num2 + 1) : 0);
					continue;
				}
				SetCurrentScrollbar(ScrollbarList[num2]);
				break;
			}
		}
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	public void FindPrevScrollbar()
	{
		if (CurrentListener == null)
		{
			FindSuitableScrollbar();
		}
		else
		{
			int count = ScrollbarList.Count;
			if (count == 1)
			{
				return;
			}
			int num = ScrollbarList.IndexOf(CurrentListener);
			int num2 = ((num - 1 >= 0) ? (num - 1) : (count - 1));
			while (num != num2)
			{
				if (!ScrollbarList[num2].IsListenerActive())
				{
					num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (count - 1));
					continue;
				}
				SetCurrentScrollbar(ScrollbarList[num2]);
				break;
			}
		}
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	public void TryFindScrollbar()
	{
		FindSuitableScrollbar();
	}
}
