using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class SpecialPanelHandleBase
{
	protected List<TsUiNavigationBehaviorListener> DefaultNavigationListener = new List<TsUiNavigationBehaviorListener>();

	private readonly HashSet<TsUiNavigationBehaviorListener> ListenerSet = new HashSet<TsUiNavigationBehaviorListener>();

	private Dictionary<string, NavigationGroup> GroupMap = new Dictionary<string, NavigationGroup>();

	private readonly ESpecialPanelHandleDefine Type = ESpecialPanelHandleDefine.Default;

	public SpecialPanelHandleBase(string type)
	{
		Type = ESpecialPanelHandleDefine.FromString(type);
	}

	protected void SetNavigationGroupDefaultListener(TsUiNavigationBehaviorListener listener, bool isForce = false)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		NavigationGroup navigationGroup = GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("导航组名字", listener.GroupName);
			buffer[1] = ("导航监听对象", ((ULGUIBehaviour)listener).RootUIComp.Get().displayName);
			instance.Error((ELogModule)152, (ELogAuthor)10, "找不到导航组信息", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if ((navigationGroup.DefaultListener == null) | isForce)
		{
			navigationGroup.DefaultListener = listener;
		}
	}

	public NavigationGroup? GetNavigationGroup(string groupName)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			return null;
		}
		GroupMap.TryGetValue(groupName, out NavigationGroup value);
		return value;
	}

	public void Init()
	{
		OnInit();
	}

	public void SetGroupMap(Dictionary<string, NavigationGroup> groupMap)
	{
		GroupMap = groupMap;
	}

	public void AddListener(TsUiNavigationBehaviorListener listener)
	{
		ListenerSet.Add(listener);
	}

	public void DeleteListener(TsUiNavigationBehaviorListener listener)
	{
		ListenerSet.Remove(listener);
	}

	public List<TsUiNavigationBehaviorListener> GetListenerListByTag(string tag)
	{
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener item in ListenerSet)
		{
			TArray<string> tagArray = item.TagArray;
			if (tagArray != null && tagArray.Contains(tag))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public HashSet<TsUiNavigationBehaviorListener> GetListenerSet()
	{
		return ListenerSet;
	}

	public void SetDefaultNavigationListenerList(TArray<AActor> actorArray)
	{
		OnDefaultNavigationListenerList(actorArray);
	}

	public void ReplaceDefaultNavigationListener(TsUiNavigationBehaviorListener listener, int index)
	{
		if (DefaultNavigationListener.Count <= index)
		{
			DefaultNavigationListener.Add(listener);
		}
		else
		{
			DefaultNavigationListener[index] = listener;
		}
		SetNavigationGroupDefaultListener(listener);
	}

	public void ForceReplaceDefaultNavigationListener(TsUiNavigationBehaviorListener listener, int index)
	{
		if (DefaultNavigationListener.Count <= index)
		{
			DefaultNavigationListener.Add(listener);
		}
		else
		{
			DefaultNavigationListener[index] = listener;
		}
		SetNavigationGroupDefaultListener(listener, isForce: true);
	}

	public int GetDefaultListenerIndex(TsUiNavigationBehaviorListener listener)
	{
		return DefaultNavigationListener.IndexOf(listener);
	}

	public List<TsUiNavigationBehaviorListener> GetSuitableNavigationListenerList(bool isDefault)
	{
		return OnGetSuitableNavigationListenerList(isDefault);
	}

	public void NotifyFindResult(FindNavigationResult result)
	{
		OnNotifyFindResult(result);
	}

	public TsUiNavigationBehaviorListener GetLoopOrLayoutListener(TsUiNavigationBehaviorListener listener)
	{
		return OnGetLoopOrLayoutListener(listener);
	}

	public TsUiNavigationBehaviorListener? GetSuitableListenerWithoutLayout(TsUiNavigationBehaviorListener listener)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			return null;
		}
		return UiNavigationNewController.Instance.FindSuitableListenerWithoutLayout(navigationGroup);
	}

	public void ResetGroupConfigMemory()
	{
		foreach (NavigationGroup value in GroupMap.Values)
		{
			if (value.SelectableMemory)
			{
				value.LastSelectListener = null;
			}
		}
	}

	public void TryRemoveListener(TsUiNavigationBehaviorListener listener)
	{
		DeleteListener(listener);
		NavigationGroup navigationGroup = GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			return;
		}
		int i = 0;
		for (int count = navigationGroup.ListenerList.Count; i < count; i++)
		{
			if (((UActorComponent)navigationGroup.ListenerList[i]).GetOwner() == ((UActorComponent)listener).GetOwner())
			{
				navigationGroup.RemoveListenerByIndex(i);
				break;
			}
		}
		if (navigationGroup.ListenerList.Count > 0)
		{
			int defaultListenerIndex = GetDefaultListenerIndex(listener);
			if (defaultListenerIndex != -1)
			{
				ReplaceDefaultNavigationListener(navigationGroup.ListenerList[0], defaultListenerIndex);
			}
			if (navigationGroup.DefaultListener != null && navigationGroup.DefaultListener == listener)
			{
				navigationGroup.DefaultListener = navigationGroup.ListenerList[0];
			}
		}
	}

	public bool IsFirstFindFromSubPanel()
	{
		return OnIsFirstFindFromSubPanel();
	}

	public bool CanOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return OnCanOverrideFindNavigation(direction, lastListener, targetListener);
	}

	public TsUiNavigationBehaviorListener? HandleOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return OnHandleOverrideFindNavigation(direction, lastListener, targetListener);
	}

	public TsUiNavigationBehaviorListener? HandleAfterFindOpposite(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener, bool isPositive)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return OnHandleAfterFindOpposite(direction, lastListener, targetListener, isPositive);
	}

	protected virtual List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		return DefaultNavigationListener;
	}

	protected virtual void OnDefaultNavigationListenerList(TArray<AActor> actorArray)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		for (int i = 0; i < actorArray.Num(); i++)
		{
			AActor val = actorArray.Get(i);
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) as TsUiNavigationBehaviorListener;
			list.Add(tsUiNavigationBehaviorListener);
			if (tsUiNavigationBehaviorListener != null)
			{
				SetNavigationGroupDefaultListener(tsUiNavigationBehaviorListener);
			}
		}
		DefaultNavigationListener = list;
	}

	protected virtual TsUiNavigationBehaviorListener? OnGetLoopOrLayoutListener(TsUiNavigationBehaviorListener listener)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(listener.GroupName);
		if (navigationGroup == null)
		{
			return null;
		}
		return UiNavigationNewController.Instance.FindLoopOrDynListener(navigationGroup);
	}

	protected virtual void OnNotifyFindResult(FindNavigationResult result)
	{
	}

	protected virtual bool OnIsFirstFindFromSubPanel()
	{
		return false;
	}

	protected virtual bool OnCanOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		return false;
	}

	protected virtual TsUiNavigationBehaviorListener? OnHandleOverrideFindNavigation(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener)
	{
		return null;
	}

	protected virtual TsUiNavigationBehaviorListener? OnHandleAfterFindOpposite(ELGUINavigationDirection direction, TsUiNavigationBehaviorListener lastListener, TsUiNavigationBehaviorListener? targetListener, bool isPositive)
	{
		return targetListener;
	}

	public void Clear()
	{
		OnClear();
		GroupMap.Clear();
		ListenerSet.Clear();
	}

	public new ESpecialPanelHandleDefine GetType()
	{
		return Type;
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnClear()
	{
	}
}
