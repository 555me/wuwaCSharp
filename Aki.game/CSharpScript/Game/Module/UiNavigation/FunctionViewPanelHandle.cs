using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class FunctionViewPanelHandle(string type) : SpecialPanelHandleBase(type)
{
	private sealed class PageSlot
	{
		public int FirstItemIndex;

		public TsUiNavigationBehaviorListener FirstListener;
	}

	private readonly Dictionary<int, PageSlot> PageSlotMap = new Dictionary<int, PageSlot>();

	private readonly HashSet<TsUiNavigationBehaviorListener> PageListenerSet = new HashSet<TsUiNavigationBehaviorListener>();

	private int CurrentPageIndex;

	protected override void OnDefaultNavigationListenerList(TArray<AActor> actorArray)
	{
	}

	protected override TsUiNavigationBehaviorListener OnGetLoopOrLayoutListener(TsUiNavigationBehaviorListener listener)
	{
		return listener;
	}

	protected override void OnInit()
	{
		EventSystem.Instance.Add<int>(EEventName.FunctionGridSelected, OnFunctionGridSelected);
	}

	protected override void OnClear()
	{
		EventSystem.Instance.Remove(EEventName.FunctionGridSelected, (Delegate)new Action<int>(OnFunctionGridSelected));
	}

	public void AddNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AActor? layoutActor = listener.LayoutActor;
		UUIItem uIItem = ((AUIBaseActor)((layoutActor is AUIBaseActor) ? layoutActor : null)).GetUIItem();
		UUIItem parentAsUIItem = ((ULGUIBehaviour)listener).RootUIComp.Get().GetParentAsUIItem();
		int num = uIItem.UIChildren.FindIndex(ref parentAsUIItem);
		if (num < 0)
		{
			return;
		}
		UUIItem parentAsUIItem2 = uIItem.GetParentAsUIItem();
		int num2 = parentAsUIItem2.GetParentAsUIItem().UIChildren.FindIndex(ref parentAsUIItem2) - 1;
		if (num2 < 0)
		{
			return;
		}
		PageListenerSet.Add(listener);
		if (PageSlotMap.TryGetValue(num2, out PageSlot value))
		{
			if (num < value.FirstItemIndex)
			{
				value.FirstItemIndex = num;
				value.FirstListener = listener;
				RefreshCurrentPageDefaultListener();
			}
		}
		else
		{
			PageSlotMap[num2] = new PageSlot
			{
				FirstItemIndex = num,
				FirstListener = listener
			};
			RefreshCurrentPageDefaultListener();
		}
	}

	private void RefreshCurrentPageDefaultListener()
	{
		if (TryGetPageFirstListener(CurrentPageIndex, out TsUiNavigationBehaviorListener listener) && listener != null)
		{
			SetDefaultListener(CurrentPageIndex, listener);
		}
	}

	private void SetDefaultListener(int pageIndex, TsUiNavigationBehaviorListener listener)
	{
		CurrentPageIndex = pageIndex;
		SetNavigationGroupDefaultListener(listener, isForce: true);
		DefaultNavigationListener.Clear();
		DefaultNavigationListener.Add(listener);
	}

	private bool TryGetPageFirstListener(int pageIndex, out TsUiNavigationBehaviorListener? listener)
	{
		listener = null;
		if (pageIndex < 0 || PageSlotMap.Count == 0)
		{
			return false;
		}
		int key = pageIndex % PageSlotMap.Count;
		if (!PageSlotMap.TryGetValue(key, out PageSlot value))
		{
			return false;
		}
		listener = value.FirstListener;
		return listener != null;
	}

	private void OnFunctionGridSelected(int pageIndex)
	{
		if (pageIndex != CurrentPageIndex || DefaultNavigationListener.Count <= 0)
		{
			FindFocusListener(pageIndex, delayCursor: false);
		}
	}

	private void FindFocusListener(int pageIndex, bool delayCursor)
	{
		if (pageIndex < 0)
		{
			return;
		}
		CurrentPageIndex = pageIndex;
		if (!TryGetPageFirstListener(pageIndex, out TsUiNavigationBehaviorListener listener) || listener == null)
		{
			return;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null || !PageListenerSet.Contains(currentNavigationFocusListener))
		{
			SetDefaultListener(pageIndex, listener);
			return;
		}
		SetDefaultListener(pageIndex, listener);
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		if (delayCursor)
		{
			UiNavigationModel.Instance.SetCursorActiveDelayTime(350f);
		}
	}

	public void FindNextFocusListener()
	{
		FindFocusListener(CurrentPageIndex + 1, delayCursor: true);
	}

	public void FindPrevFocusListener()
	{
		FindFocusListener(CurrentPageIndex - 1, delayCursor: true);
	}
}
