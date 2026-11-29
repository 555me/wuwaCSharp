using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public static class HotKeyComponentUtil
{
	private static List<T> GetComponentsFromPanel<T>(TsUiNavigationPanelConfig? panelConfig, Type componentClass) where T : HotKeyComponent
	{
		List<T> list = new List<T>();
		if (panelConfig?.HotKeyItemSet == null)
		{
			return list;
		}
		foreach (HotKeyItem item2 in panelConfig.HotKeyItemSet)
		{
			foreach (HotKeyComponent item3 in item2.GetHotKeyComponentArray())
			{
				if ((item3?.GetType() == componentClass || (item3 != null && item3.GetType().IsSubclassOf(componentClass))) && item3 is T item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static TsUiNavigationPanelConfig? GetPanelConfigByRootItem(UUIItem? rootItem)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return null;
		}
		AActor owner = ((UActorComponent)rootItem).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return null;
		}
		return owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) as TsUiNavigationPanelConfig;
	}

	public static void SetupComponents<T>(UUIItem? rootItem, EHotKeyCacheKey cacheKey, Action<T> configure) where T : HotKeyComponent
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		TsUiNavigationPanelConfig panelConfigByRootItem = GetPanelConfigByRootItem(rootItem);
		if (panelConfigByRootItem == null || !HotKeyUtilConfig.CacheKey2CompMap.TryGetValue(cacheKey, out Type value))
		{
			return;
		}
		List<T> componentsFromPanel = GetComponentsFromPanel<T>(panelConfigByRootItem, value);
		if (componentsFromPanel.Count > 0)
		{
			foreach (T item in componentsFromPanel)
			{
				if (item != null)
				{
					T obj = item;
					configure(obj);
				}
			}
			return;
		}
		SetCacheCallback(panelConfigByRootItem, cacheKey, value, configure);
	}

	public static int ExecuteOnComponents<T>(UUIItem? rootItem, Type componentClass, Action<T> actionFn) where T : HotKeyComponent
	{
		if (Info.Instance.IsInTouch())
		{
			return 0;
		}
		return ExecuteOnPanelComponents(GetPanelConfigByRootItem(rootItem), componentClass, actionFn);
	}

	private static int ExecuteOnPanelComponents<T>(TsUiNavigationPanelConfig? panelConfig, Type componentClass, Action<T> actionFn) where T : HotKeyComponent
	{
		List<T> componentsFromPanel = GetComponentsFromPanel<T>(panelConfig, componentClass);
		foreach (T item in componentsFromPanel)
		{
			actionFn(item);
		}
		return componentsFromPanel.Count;
	}

	private static void SetCacheCallback<T>(TsUiNavigationPanelConfig panelConfig, EHotKeyCacheKey cacheKey, Type componentClass, Action<T> configure) where T : HotKeyComponent
	{
		if (panelConfig.CacheHotKeyComponentCallbackMap == null)
		{
			panelConfig.CacheHotKeyComponentCallbackMap = new Dictionary<EHotKeyCacheKey, Action<HotKeyItem>>();
		}
		panelConfig.CacheHotKeyComponentCallbackMap[cacheKey] = (HotKeyItem hotKeyItem) =>
		{
			foreach (HotKeyComponent item in hotKeyItem.GetHotKeyComponentArray())
			{
				if ((item?.GetType() == componentClass || (item != null && item.GetType().IsSubclassOf(componentClass))) && item is T obj)
				{
					configure(obj);
				}
			}
		};
	}

	public static Action<HotKeyItem>? GetCacheCallback(TsUiNavigationPanelConfig panelConfig, EHotKeyCacheKey cacheKey)
	{
		Dictionary<EHotKeyCacheKey, Action<HotKeyItem>>? cacheHotKeyComponentCallbackMap = panelConfig.CacheHotKeyComponentCallbackMap;
		if (cacheHotKeyComponentCallbackMap == null)
		{
			return null;
		}
		return cacheHotKeyComponentCallbackMap.GetValueOrDefault(cacheKey);
	}

	public static void ClearCacheCallback(TsUiNavigationPanelConfig panelConfig, EHotKeyCacheKey cacheKey)
	{
		panelConfig.CacheHotKeyComponentCallbackMap?.Remove(cacheKey);
	}

	public static void ClearAllCacheCallbacks(TsUiNavigationPanelConfig panelConfig)
	{
		panelConfig.CacheHotKeyComponentCallbackMap?.Clear();
	}
}
