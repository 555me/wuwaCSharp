using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationVisionAssembleToggle : NavigationToggle
{
	public NavigationVisionAssembleToggle(ULGUIBehaviour selectable, string type, List<string> paramList)
		: base(selectable, type, paramList)
	{
	}

	protected override UUISelectableComponent? OnFindLoopScrollViewNavigationComponent(FVector direction, UINavigationWrapMode wrapMode)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (Listener == null)
		{
			return null;
		}
		int loopScrollViewGridIndex = ((UUINavigationBehaviour)Listener).LoopScrollViewGridIndex;
		int filterDataLength = VisionEquipGroupModel.Instance.FilterDataLength;
		bool flag = direction.X > 0f;
		if (loopScrollViewGridIndex == -1)
		{
			if (filterDataLength == 0)
			{
				return null;
			}
			if (flag)
			{
				return GetLoopScrollViewFirstComponent();
			}
			return GetLoopScrollViewLastComponent();
		}
		if (!flag && loopScrollViewGridIndex == 0)
		{
			if (PanelHandle is VisionAssemblePanelHandle { IsInCompare: not false })
			{
				return GetLoopScrollViewLastComponent();
			}
			return GetGroupFirstComponent();
		}
		if (flag && loopScrollViewGridIndex == filterDataLength - 1)
		{
			if (PanelHandle is VisionAssemblePanelHandle { IsInCompare: not false })
			{
				return GetLoopScrollViewFirstComponent();
			}
			return GetGroupFirstComponent();
		}
		return base.OnFindLoopScrollViewNavigationComponent(direction, wrapMode);
	}

	private UUISelectableComponent? GetGroupFirstComponent()
	{
		return (Listener?.GetNavigationGroup())?.ActiveListenerList[0].GetSelectableComponent();
	}

	private UUISelectableComponent? GetLoopScrollViewFirstComponent()
	{
		List<TsUiNavigationBehaviorListener> list = Listener?.GetNavigationGroup()?.ActiveListenerList;
		if (list != null)
		{
			foreach (TsUiNavigationBehaviorListener item in list)
			{
				if (item.HasLoopScrollView())
				{
					UUIScrollViewWithScrollbarComponent? obj = item.ScrollProxy?.ScrollView;
					UUIScrollViewWithScrollbarComponent? obj2 = ((obj is UUILoopScrollViewComponent) ? obj : null);
					if (obj2 != null)
					{
						((UUILoopScrollViewComponent)obj2).ScrollToGridIndex(0, false);
					}
					break;
				}
			}
		}
		List<TsUiNavigationBehaviorListener> list2 = Listener?.GetNavigationGroup()?.ActiveListenerList;
		if (list2 != null)
		{
			foreach (TsUiNavigationBehaviorListener item2 in list2)
			{
				if (((UUINavigationBehaviour)item2).LoopScrollViewGridIndex == 0)
				{
					return item2.GetSelectableComponent();
				}
			}
		}
		return null;
	}

	private UUISelectableComponent? GetLoopScrollViewLastComponent()
	{
		int filterDataLength = VisionEquipGroupModel.Instance.FilterDataLength;
		List<TsUiNavigationBehaviorListener> list = Listener?.GetNavigationGroup()?.ActiveListenerList;
		if (list != null)
		{
			foreach (TsUiNavigationBehaviorListener item in list)
			{
				if (item.HasLoopScrollView())
				{
					UUIScrollViewWithScrollbarComponent? obj = item.ScrollProxy?.ScrollView;
					UUIScrollViewWithScrollbarComponent? obj2 = ((obj is UUILoopScrollViewComponent) ? obj : null);
					if (obj2 != null)
					{
						((UUILoopScrollViewComponent)obj2).ScrollToGridIndex(filterDataLength - 1, false);
					}
					break;
				}
			}
		}
		List<TsUiNavigationBehaviorListener> list2 = Listener?.GetNavigationGroup()?.ActiveListenerList;
		if (list2 != null)
		{
			foreach (TsUiNavigationBehaviorListener item2 in list2)
			{
				if (((UUINavigationBehaviour)item2).LoopScrollViewGridIndex == filterDataLength - 1)
				{
					return item2.GetSelectableComponent();
				}
			}
		}
		return null;
	}
}
