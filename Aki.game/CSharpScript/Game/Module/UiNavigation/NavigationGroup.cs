using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroup
{
	private readonly SNavigationGroup Config;

	private readonly HashSet<string> InsideGroupNameSetInternal = new HashSet<string>();

	private TsUiNavigationBehaviorListener? DefaultListenerInternal;

	private TsUiNavigationBehaviorListener? LastListenerInternal;

	private bool IsListenerListDirty;

	private readonly List<TsUiNavigationBehaviorListener> ListenerListInternal = new List<TsUiNavigationBehaviorListener>();

	public List<TsUiNavigationBehaviorListener> ListenerList
	{
		get
		{
			if (IsListenerListDirty)
			{
				IsListenerListDirty = false;
				SortListenerListByFlattenHierarchyIndex();
			}
			return ListenerListInternal;
		}
	}

	public List<TsUiNavigationBehaviorListener> LoopScrollSortListenerList
	{
		get
		{
			List<TsUiNavigationBehaviorListener> listenerList = ListenerList;
			Dictionary<TsUiNavigationBehaviorListener, int> hierarchyRankMap = BuildHierarchyRankMap(listenerList);
			List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>(listenerList);
			list.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) =>
			{
				int num = 0;
				int num2 = 0;
				if (aListener.HasLoopScrollView() && bListener.HasLoopScrollView())
				{
					if (((UnrealObject)aListener).IsValid())
					{
						num = ((UUINavigationBehaviour)aListener).LoopScrollViewGridIndex;
					}
					if (((UnrealObject)bListener).IsValid())
					{
						num2 = ((UUINavigationBehaviour)bListener).LoopScrollViewGridIndex;
					}
					if (num != num2)
					{
						return num - num2;
					}
				}
				return hierarchyRankMap[aListener] - hierarchyRankMap[bListener];
			});
			return list;
		}
	}

	public List<TsUiNavigationBehaviorListener> MultiTemplateScrollSortListenerList
	{
		get
		{
			List<TsUiNavigationBehaviorListener> listenerList = ListenerList;
			Dictionary<TsUiNavigationBehaviorListener, int> hierarchyRankMap = BuildHierarchyRankMap(listenerList);
			List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>(listenerList);
			list.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) =>
			{
				int num = 0;
				int num2 = 0;
				if (aListener.HasMultiTemplateScrollView() && bListener.HasMultiTemplateScrollView())
				{
					if (((UnrealObject)aListener).IsValid())
					{
						num = ((UUINavigationBehaviour)aListener).LoopScrollViewGridIndex;
					}
					if (((UnrealObject)bListener).IsValid())
					{
						num2 = ((UUINavigationBehaviour)bListener).LoopScrollViewGridIndex;
					}
					if (num != num2)
					{
						return num - num2;
					}
				}
				return hierarchyRankMap[aListener] - hierarchyRankMap[bListener];
			});
			return list;
		}
	}

	public List<TsUiNavigationBehaviorListener> ActiveListenerList
	{
		get
		{
			List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
			int i = 0;
			for (int count = ListenerList.Count; i < count; i++)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = ListenerList[i];
				if (tsUiNavigationBehaviorListener.IsListenerActive())
				{
					list.Add(tsUiNavigationBehaviorListener);
				}
			}
			return list;
		}
	}

	public bool AllowNavigationInSelfDynamic => Config.AllowNavigationInSelfDynamic;

	public TsUiNavigationBehaviorListener? DefaultListener
	{
		get
		{
			return DefaultListenerInternal;
		}
		set
		{
			DefaultListenerInternal = value;
		}
	}

	public string GroupName => Config.GroupName;

	public TMap<string, string> GroupNameMap => Config.GroupNameMap;

	public int GroupType => Config.GroupType;

	public UINavigationPriorityMode HorizontalPriorityMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Config.HorizontalPriorityMode;
		}
	}

	public UINavigationWrapMode HorizontalWrapMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Config.HorizontalWrapMode;
		}
	}

	public string InsideGroupName => Config.InsideGroupName;

	public HashSet<string> InsideGroupNameSet => InsideGroupNameSetInternal;

	public TsUiNavigationBehaviorListener? LastSelectListener
	{
		get
		{
			return LastListenerInternal;
		}
		set
		{
			LastListenerInternal = value;
		}
	}

	public string NextGroupName => Config.NextGroupName;

	public string PrevGroupName
	{
		get
		{
			return Config.PrevGroupName;
		}
		set
		{
			Config.PrevGroupName = value;
		}
	}

	public bool RefreshNavigation => Config.RefreshNavigation;

	public bool SelectableMemory => Config.SelectableMemory;

	public bool SuitableListenerByNoDynamic => Config.SuitableListenerByNoDynamic;

	public UINavigationPriorityMode VerticalPriorityMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Config.VerticalPriorityMode;
		}
	}

	public UINavigationWrapMode VerticalWrapMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Config.VerticalWrapMode;
		}
	}

	public bool SlideToLeftOrTop => Config.SlideToLeftOrTop;

	public bool SlideToRightOrDown => Config.SlideToRightOrDown;

	public bool WaitScrollAnimation => Config.WaitScrollAnimation;

	public void AddListener(TsUiNavigationBehaviorListener value)
	{
		ListenerListInternal.Add(value);
		IsListenerListDirty = true;
	}

	public void RemoveListenerByIndex(int index)
	{
		ListenerListInternal.RemoveAt(index);
	}

	private void SortListenerListByFlattenHierarchyIndex()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		TArray<UUIItem> val = new TArray<UUIItem>();
		Dictionary<UUIItem, TsUiNavigationBehaviorListener> dictionary = new Dictionary<UUIItem, TsUiNavigationBehaviorListener>();
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int count = ListenerListInternal.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = ListenerListInternal[i];
			if (!((UnrealObject)tsUiNavigationBehaviorListener).IsValid())
			{
				list.Add(tsUiNavigationBehaviorListener);
				continue;
			}
			TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp;
			val.Add(TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp));
			dictionary[TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp)] = tsUiNavigationBehaviorListener;
		}
		TArray<UUIItem> sortedItemsWithFlattenHierarchyIndex = ULGUIBPLibrary.GetSortedItemsWithFlattenHierarchyIndex(ref val, true);
		ListenerListInternal.Clear();
		int j = 0;
		for (int count2 = sortedItemsWithFlattenHierarchyIndex.Count; j < count2; j++)
		{
			if (dictionary.TryGetValue(sortedItemsWithFlattenHierarchyIndex[j], out var value))
			{
				ListenerListInternal.Add(value);
			}
		}
		int k = 0;
		for (int count3 = list.Count; k < count3; k++)
		{
			ListenerListInternal.Add(list[k]);
		}
	}

	private Dictionary<TsUiNavigationBehaviorListener, int> BuildHierarchyRankMap(IReadOnlyList<TsUiNavigationBehaviorListener> listenerList)
	{
		Dictionary<TsUiNavigationBehaviorListener, int> dictionary = new Dictionary<TsUiNavigationBehaviorListener, int>();
		int i = 0;
		for (int count = listenerList.Count; i < count; i++)
		{
			dictionary[listenerList[i]] = i;
		}
		return dictionary;
	}

	public List<TsUiNavigationBehaviorListener> GetOppositeListenerListByListener(AActor? srcScrollViewActor, AActor? layoutViewActor)
	{
		if (AllowNavigationInSelfDynamic)
		{
			return new List<TsUiNavigationBehaviorListener>(ListenerList);
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		int i = 0;
		for (int count = ListenerList.Count; i < count; i++)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = ListenerList[i];
			if ((srcScrollViewActor != null || tsUiNavigationBehaviorListener.ScrollViewActor != null || layoutViewActor != null || tsUiNavigationBehaviorListener.LayoutActor != null) && srcScrollViewActor == tsUiNavigationBehaviorListener.ScrollViewActor && layoutViewActor == tsUiNavigationBehaviorListener.LayoutActor)
			{
				list.Add(tsUiNavigationBehaviorListener);
			}
		}
		return list;
	}

	public NavigationGroup(SNavigationGroup config)
	{
		Config = config;
		if (!string.IsNullOrEmpty(Config.InsideGroupName))
		{
			InsideGroupNameSetInternal.Add(Config.InsideGroupName);
		}
		int i = 0;
		for (int num = Config.ExtraInsideGroupNameList.Num(); i < num; i++)
		{
			string text = Config.ExtraInsideGroupNameList.Get(i);
			if (!string.IsNullOrEmpty(text))
			{
				InsideGroupNameSetInternal.Add(text);
			}
		}
	}
}
