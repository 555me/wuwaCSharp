using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomManageConfigPanelHandle(string type) : SpecialPanelHandleBase(type)
{
	private readonly Dictionary<AActor, List<TsUiNavigationBehaviorListener>> LayoutListenerListMap = new Dictionary<AActor, List<TsUiNavigationBehaviorListener>>();

	public void AddNavigationListener(AActor layout, TsUiNavigationBehaviorListener listener, UUIItem item)
	{
		if (!LayoutListenerListMap.TryGetValue(layout, out List<TsUiNavigationBehaviorListener> value))
		{
			value = new List<TsUiNavigationBehaviorListener>();
			LayoutListenerListMap[layout] = value;
		}
		if (!value.Contains(listener))
		{
			value.Add(listener);
			value.Sort(ListenerListSortFunction);
		}
	}

	public void FindNextFocusListener(AActor layout, TsUiNavigationBehaviorListener listener)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!LayoutListenerListMap.TryGetValue(layout, out List<TsUiNavigationBehaviorListener> value) || listener.IsCanFocus() || value.Count == 0)
		{
			return;
		}
		int num = value.IndexOf(listener);
		if (num > 0)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = FindActiveListener(value, num - 1, -1, -1);
			if (tsUiNavigationBehaviorListener != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp), checkDirty: true);
			}
		}
	}

	private TsUiNavigationBehaviorListener? FindActiveListener(List<TsUiNavigationBehaviorListener> list, int start, int end, int step)
	{
		for (int i = start; i != end; i += step)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = list[i];
			if (tsUiNavigationBehaviorListener != null && tsUiNavigationBehaviorListener.IsCanFocus())
			{
				return tsUiNavigationBehaviorListener;
			}
		}
		return null;
	}

	private int ListenerListSortFunction(TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int num = (((UnrealObject)aListener).IsValid() ? ((ULGUIBehaviour)aListener).RootUIComp.Get().hierarchyIndex : 0);
		int num2 = (((UnrealObject)bListener).IsValid() ? ((ULGUIBehaviour)bListener).RootUIComp.Get().hierarchyIndex : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return -1;
	}
}
