using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationViewManager : Singleton
{
	private UiNavigationViewHandle? CurrentHandle;

	private bool IsCurrentNavigationRefreshRequested;

	private readonly OrderedDictionary<int, UiNavigationViewHandle> NavigationViewMap = new OrderedDictionary<int, UiNavigationViewHandle>();

	private readonly Dictionary<int, UiNavigationViewHandle> PanelConfigMap = new Dictionary<int, UiNavigationViewHandle>();

	private readonly OrderedDictionary<int, TsUiNavigationPanelConfig> CacheInsertPanelConfigMap = new OrderedDictionary<int, TsUiNavigationPanelConfig>();

	private readonly OrderedDictionary<(int, TsUiNavigationPanelConfig), TsUiNavigationPanelConfig> CacheInsertPopPanelConfigMap = new OrderedDictionary<(int, TsUiNavigationPanelConfig), TsUiNavigationPanelConfig>();

	private int PrePhysicsTickId = -1;

	private int EndPhysicTickId = -1;

	protected UUIItem? CacheUiItem;

	protected bool CacheCheckDirty;

	protected bool CacheSuppressDefaultFind;

	private static UiNavigationViewManager? _instance;

	public static UiNavigationViewManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiNavigationViewManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		AddEventListener();
		AddTick();
	}

	public void Clear()
	{
		RemoveEventListener();
		RemoveTick();
		IsCurrentNavigationRefreshRequested = false;
	}

	private void PrePhysicTick(float deltaTime)
	{
		if (!NeedSkipFindNavigationByCache())
		{
			FindDefaultNavigation();
		}
	}

	private void EndPhysicTick(float deltaTime)
	{
		RefreshCurrentPanel();
		TickCurrentViewHandle(deltaTime);
		UpdateCurrentPanel();
		HandleCachePanelConfigToCurrentPanel();
		HandleCachePopPanelConfig();
		SetNavigationFocusForViewInternal(CacheUiItem, CacheCheckDirty);
		if (IsCurrentNavigationRefreshRequested && !UiNavigationGlobalData.IsBlockNavigation)
		{
			IsCurrentNavigationRefreshRequested = false;
			CurrentHandle?.MarkRefreshNavigationDirty();
			CurrentHandle?.RefreshNavigation();
		}
	}

	private void AddTick()
	{
		PrePhysicsTickId = TickSystem.Instance.Add((Action<float>)PrePhysicTick, "UiNavigationViewManager", (ETickingGroup)0, true, 0, false)?.Id ?? (-1);
		EndPhysicTickId = TickSystem.Instance.Add((Action<float>)EndPhysicTick, "UiNavigationViewManager", (ETickingGroup)3, true, 0, false)?.Id ?? (-1);
	}

	private void RemoveTick()
	{
		if (PrePhysicsTickId != -1)
		{
			TickSystem.Instance.Remove(PrePhysicsTickId);
			PrePhysicsTickId = -1;
		}
		if (EndPhysicTickId != -1)
		{
			TickSystem.Instance.Remove(EndPhysicTickId);
			EndPhysicTickId = -1;
		}
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.NavigationViewCreate, (Delegate)new Action<int, AActor>(NavigationViewCreate));
		EventSystem.Instance.Add(EEventName.NavigationViewDestroy, (Delegate)new Action<int, AActor>(NavigationViewDestroy));
		EventSystem.Instance.Add(EEventName.ResetNavigationListener, (Action)ResetNavigationListener);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.NavigationViewCreate, (Delegate)new Action<int, AActor>(NavigationViewCreate));
		EventSystem.Instance.Remove(EEventName.NavigationViewDestroy, (Delegate)new Action<int, AActor>(NavigationViewDestroy));
		EventSystem.Instance.Remove(EEventName.ResetNavigationListener, (Action)ResetNavigationListener);
	}

	private void NavigationViewCreate(int tagId, AActor? actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) is TsUiNavigationPanelConfig tsUiNavigationPanelConfig)
		{
			if (Info.Instance.IsInTouch())
			{
				Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "移动端出现PC配置", new ReadOnlySpan<(string, object)>(("ViewName", (object)tsUiNavigationPanelConfig.ViewName)));
			}
			else if (tsUiNavigationPanelConfig.Independent)
			{
				CreateNavigationViewHandle(tagId, tsUiNavigationPanelConfig);
				MarkCalculateCurrentPanelDirty();
			}
			else
			{
				CheckAndInsertPanelConfig(tagId, tsUiNavigationPanelConfig);
			}
		}
	}

	private void CheckAndInsertPanelConfig(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (panelConfig.ViewName != "弹窗通用")
		{
			InsertNavigationViewPanelConfig(tagId, panelConfig);
			return;
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(((UActorComponent)panelConfig).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass()), false);
		if (componentsInChildren.Num() <= 0)
		{
			if (CacheInsertPopPanelConfigMap.Count > 0)
			{
				TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationLogic.FindUiNavigationPanelConfig(((UActorComponent)panelConfig).GetOwner());
				if (tsUiNavigationPanelConfig != null)
				{
					CacheInsertPopPanelConfigMap[(tagId, panelConfig)] = tsUiNavigationPanelConfig;
				}
			}
			else if (!InsertNavigationViewPanelConfig(tagId, panelConfig))
			{
				TsUiNavigationPanelConfig tsUiNavigationPanelConfig2 = UiNavigationLogic.FindUiNavigationPanelConfig(((UActorComponent)panelConfig).GetOwner());
				if (tsUiNavigationPanelConfig2 != null)
				{
					CacheInsertPopPanelConfigMap[(tagId, panelConfig)] = tsUiNavigationPanelConfig2;
				}
			}
			return;
		}
		for (int num = componentsInChildren.Num() - 1; num >= 0; num--)
		{
			TsUiNavigationPanelConfig tsUiNavigationPanelConfig3 = componentsInChildren.Get(num) as TsUiNavigationPanelConfig;
			if (tsUiNavigationPanelConfig3.Independent && !(tsUiNavigationPanelConfig3.ViewName != "弹窗通用"))
			{
				if (IsExistInNavigationViewMap(tsUiNavigationPanelConfig3))
				{
					InsertNavigationViewPanelConfig(tagId, panelConfig);
				}
				else
				{
					CacheInsertPopPanelConfigMap[(tagId, panelConfig)] = tsUiNavigationPanelConfig3;
				}
				break;
			}
		}
	}

	private void NavigationViewDestroy(int tagId, AActor actor)
	{
		if (actor != null && DeleteNavigationViewPanelConfig(tagId))
		{
			DestroyNavigationViewHandle(tagId);
			ResetCurrentHandle(tagId);
			MarkCalculateCurrentPanelDirty();
		}
	}

	private void ResetNavigationListener()
	{
		if (CurrentHandle != null)
		{
			CurrentHandle.ResetNavigationListener();
			UiNavigationModel.Instance.MarkMoveInstantly();
		}
	}

	private void CreateNavigationViewHandle(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		UiNavigationViewHandle uiNavigationViewHandle = new UiNavigationViewHandle(tagId, panelConfig);
		uiNavigationViewHandle.AddPanelConfig(tagId, panelConfig);
		NavigationViewMap[tagId] = uiNavigationViewHandle;
		PanelConfigMap[tagId] = uiNavigationViewHandle;
	}

	private bool IsExistInNavigationViewMap(TsUiNavigationPanelConfig panelConfig)
	{
		foreach (UiNavigationViewHandle value in NavigationViewMap.Values)
		{
			TsUiNavigationPanelConfig? mainPanel = value.MainPanel;
			if (((mainPanel != null) ? new nint?(((UnrealObject)mainPanel).GetNativePtr_Unchecked()) : ((nint?)null)) == ((UnrealObject)panelConfig).GetNativePtr_Unchecked())
			{
				return true;
			}
		}
		return false;
	}

	private bool InsertPanelConfigToCurrentHandle(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		UiNavigationViewHandle uiNavigationViewHandle = null;
		foreach (UiNavigationViewHandle value in NavigationViewMap.Values)
		{
			if (value.ViewName == panelConfig.ViewName)
			{
				uiNavigationViewHandle = value;
			}
		}
		if (uiNavigationViewHandle == null)
		{
			return false;
		}
		uiNavigationViewHandle.AddPanelConfig(tagId, panelConfig);
		PanelConfigMap[tagId] = uiNavigationViewHandle;
		return true;
	}

	private bool InsertNavigationViewPanelConfig(int tagId, TsUiNavigationPanelConfig panelConfig)
	{
		if (UiNavigationGlobalData.NeedCalculateCurrentPanel)
		{
			CacheInsertPanelConfigMap[tagId] = panelConfig;
			return true;
		}
		return InsertPanelConfigToCurrentHandle(tagId, panelConfig);
	}

	private bool DeleteNavigationViewPanelConfig(int tagId)
	{
		if (PanelConfigMap.TryGetValue(tagId, out UiNavigationViewHandle value))
		{
			PanelConfigMap.Remove(tagId);
			value.DeletePanelConfig(tagId);
			return tagId == value.TagId;
		}
		return false;
	}

	private bool DestroyNavigationViewHandle(int tagId)
	{
		if (NavigationViewMap.TryGetValue(tagId, out UiNavigationViewHandle value))
		{
			NavigationViewMap.Remove(tagId);
			foreach (int key in value.GetPanelConfigMap().Keys)
			{
				PanelConfigMap.Remove(key);
			}
			value.ClearPanelConfig();
			return true;
		}
		return false;
	}

	private void ResetCurrentHandle(int tagId)
	{
		if (CurrentHandle == null)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "当前导航面板不存在,将导航对象置为空", default(ReadOnlySpan<(string, object)>));
			UiNavigationLogic.UpdateNavigationListener(null);
		}
		else if (CurrentHandle.TagId == tagId)
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "当前导航面板销毁,将导航对象置为空", default(ReadOnlySpan<(string, object)>));
			UiNavigationLogic.UpdateNavigationListener(null);
			CurrentHandle = null;
		}
	}

	public void MarkCalculateCurrentPanelDirty()
	{
		UiNavigationGlobalData.NeedCalculateCurrentPanel = true;
	}

	public void RequestRefreshCurrentNavigation()
	{
		MarkCalculateCurrentPanelDirty();
		IsCurrentNavigationRefreshRequested = true;
	}

	private void UpdateCurrentPanel()
	{
		if (UiNavigationGlobalData.NeedCalculateCurrentPanel)
		{
			UiNavigationGlobalData.NeedCalculateCurrentPanel = false;
			CalculateCurrentPanel();
		}
	}

	private bool CheckDepthValid(UiNavigationViewHandle newHandle, UiNavigationViewHandle oldHandle)
	{
		int depth = newHandle.GetDepth();
		int depth2 = oldHandle.GetDepth();
		if (depth != -1)
		{
			return depth2 != -1;
		}
		return false;
	}

	private void CalculateCurrentPanel()
	{
		if (NavigationViewMap.Count <= 0)
		{
			CurrentHandle = null;
			Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "当前没有导航面板,将导航对象置为空", default(ReadOnlySpan<(string, object)>));
			UiNavigationLogic.UpdateNavigationListener(null);
			return;
		}
		UiNavigationViewHandle uiNavigationViewHandle = null;
		bool flag = true;
		foreach (UiNavigationViewHandle value in NavigationViewMap.Values)
		{
			if (!value.GetIsActive() || !value.GetIsUsable())
			{
				continue;
			}
			if (uiNavigationViewHandle == null)
			{
				uiNavigationViewHandle = value;
				continue;
			}
			if (!CheckDepthValid(value, uiNavigationViewHandle))
			{
				flag = false;
				break;
			}
			if (value.GetDepth() > uiNavigationViewHandle.GetDepth())
			{
				uiNavigationViewHandle.SetIsInController(value: false);
				uiNavigationViewHandle = value;
			}
			else
			{
				value.SetIsInController(value: false);
			}
		}
		if (!flag)
		{
			MarkCalculateCurrentPanelDirty();
		}
		else if (CurrentHandle != uiNavigationViewHandle)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("名字", uiNavigationViewHandle?.ViewName);
			instance.Info((ELogModule)152, (ELogAuthor)10, "查找当前导航界面句柄", new ReadOnlySpan<(string, object)>(in reference));
			if (CurrentHandle != null)
			{
				CurrentHandle.SetIsInController(value: false);
				CurrentHandle.CanOverridePositionByGamepad(value: false);
			}
			if (uiNavigationViewHandle != null)
			{
				uiNavigationViewHandle.SetIsInController(value: true);
				uiNavigationViewHandle.CanOverridePositionByGamepad(value: true);
				uiNavigationViewHandle.ResetStateIfNullFocus();
			}
			CurrentHandle = uiNavigationViewHandle;
		}
	}

	private void FindDefaultNavigation()
	{
		if (CurrentHandle != null)
		{
			CurrentHandle.FindDefaultNavigation();
		}
	}

	private void RefreshCurrentPanel()
	{
		if (UiNavigationGlobalData.NeedRefreshPanelId == 0 || NeedSkipFindNavigationByCache())
		{
			return;
		}
		if (CurrentHandle == null || CurrentHandle.TagId != UiNavigationGlobalData.NeedRefreshPanelId)
		{
			UiNavigationGlobalData.NeedRefreshPanelId = 0;
			return;
		}
		UiNavigationGlobalData.NeedRefreshPanelId = 0;
		if (CurrentHandle != null)
		{
			if (!CurrentHandle.HasAnyPanelActive())
			{
				MarkCalculateCurrentPanelDirty();
			}
			else
			{
				CurrentHandle.FindAddPanelConfigNavigation();
			}
		}
	}

	private void HandleCachePanelConfigToCurrentPanel()
	{
		if (CacheInsertPanelConfigMap.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TsUiNavigationPanelConfig> item in CacheInsertPanelConfigMap)
		{
			InsertPanelConfigToCurrentHandle(item.Key, item.Value);
		}
		CacheInsertPanelConfigMap.Clear();
	}

	private void HandleCachePopPanelConfig()
	{
		if (CacheInsertPopPanelConfigMap.Count <= 0 || CurrentHandle == null)
		{
			return;
		}
		List<(int, TsUiNavigationPanelConfig)> list = new List<(int, TsUiNavigationPanelConfig)>();
		foreach (KeyValuePair<(int, TsUiNavigationPanelConfig), TsUiNavigationPanelConfig> item in CacheInsertPopPanelConfigMap)
		{
			nint nativePtr_Unchecked = ((UnrealObject)item.Value).GetNativePtr_Unchecked();
			TsUiNavigationPanelConfig? mainPanel = CurrentHandle.MainPanel;
			if (nativePtr_Unchecked == ((mainPanel != null) ? new nint?(((UnrealObject)mainPanel).GetNativePtr_Unchecked()) : ((nint?)null)))
			{
				list.Add(item.Key);
				InsertNavigationViewPanelConfig(item.Key.Item1, item.Key.Item2);
			}
		}
		foreach (var item2 in list)
		{
			CacheInsertPopPanelConfigMap.Remove(item2);
		}
	}

	private void TickCurrentViewHandle(float deltaTime)
	{
		if (CurrentHandle != null)
		{
			CurrentHandle.TickViewHandle(deltaTime);
		}
	}

	public UiNavigationViewHandle GetCurrentViewHandle()
	{
		return CurrentHandle;
	}

	public void RefreshCurrentHotKey()
	{
		if (CurrentHandle != null)
		{
			CurrentHandle.MarkRefreshHotKeyDirty();
		}
	}

	public void RefreshCurrentHotKeyTextId()
	{
		if (CurrentHandle != null)
		{
			CurrentHandle.MarkRefreshHotKeyTextIdDirty();
		}
	}

	public bool CanFocusViewHandle(UiNavigationViewHandle viewHandle)
	{
		UiNavigationViewHandle? currentHandle = CurrentHandle;
		if (currentHandle != null && currentHandle.HasGamepadControlMouse() && CurrentHandle != viewHandle)
		{
			return false;
		}
		return true;
	}

	public bool NeedSkipFindNavigationByCache()
	{
		if (CacheUiItem != null)
		{
			return CacheSuppressDefaultFind;
		}
		return false;
	}

	private void ClearNavigationFocusCache()
	{
		CacheUiItem = null;
		CacheCheckDirty = false;
		CacheSuppressDefaultFind = false;
	}

	private void SetNavigationFocusForViewInternal(UUIItem? uiItem, bool checkDirty = false)
	{
		if (Info.Instance.IsInTouch() || uiItem == null)
		{
			return;
		}
		if (!((UnrealObject)uiItem).IsValid())
		{
			Log.Instance.Info((ELogModule)152, (ELogAuthor)108, "缓存的导航对象已无效,放弃本次设置", default(ReadOnlySpan<(string, object)>));
			ClearNavigationFocusCache();
			CurrentHandle?.RestoreSwallowedRefreshNavigation();
			return;
		}
		bool flag = UiNavigationNewController.Instance.SetNavigationFocusForView(uiItem, checkDirty);
		ClearNavigationFocusCache();
		if (!flag)
		{
			CurrentHandle?.RestoreSwallowedRefreshNavigation();
		}
		else if (!checkDirty)
		{
			CurrentHandle?.DiscardSwallowedRefreshNavigation();
		}
	}

	public void SetNavigationFocusForView(UUIItem uiItem, bool checkDirty = false, bool suppressDefaultFind = false)
	{
		if (!Info.Instance.IsInTouch())
		{
			CacheUiItem = uiItem;
			CacheCheckDirty = checkDirty;
			CacheSuppressDefaultFind = suppressDefaultFind;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiNavigationViewManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiNavigationViewManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
