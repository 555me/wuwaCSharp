using System;
using System.Collections.Generic;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.UiNavigation;

[Model(0)]
public class UiNavigationModel : ModelBase
{
	private readonly Cursor Cursor = new Cursor();

	public bool IsOpenLog;

	private readonly Dictionary<string, HashSet<HotKeyComponent>> ActionNameHotKeyComponentMap = new Dictionary<string, HashSet<HotKeyComponent>>();

	private readonly Dictionary<string, HashSet<HotKeyComponent>> AxisNameHotKeyComponentMap = new Dictionary<string, HashSet<HotKeyComponent>>();

	private readonly HashSet<TsUiNavigationPlatformChangeListener> PlatformListenerSet = new HashSet<TsUiNavigationPlatformChangeListener>();

	private TsUiNavigationBehaviorListener? GuideFocusListenerInternal;

	private static UiNavigationModel? _Instance;

	public TsUiNavigationBehaviorListener? GuideFocusListener => GuideFocusListenerInternal;

	public static UiNavigationModel Instance => _Instance;

	public void InputControllerModeChange()
	{
		foreach (HashSet<HotKeyComponent> value in ActionNameHotKeyComponentMap.Values)
		{
			foreach (HotKeyComponent item in value)
			{
				item.RefreshMode();
			}
		}
		foreach (HashSet<HotKeyComponent> value2 in AxisNameHotKeyComponentMap.Values)
		{
			foreach (HotKeyComponent item2 in value2)
			{
				item2.RefreshMode();
			}
		}
		foreach (TsUiNavigationPlatformChangeListener item3 in PlatformListenerSet)
		{
			item3.ChangeState();
		}
	}

	public void CustomShieldHotKeyComponent(HashSet<int> excludeHotKeyIndexSet, bool bActive)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("excludeHotKeyIndexSet", excludeHotKeyIndexSet);
		buffer[1] = ("bActive", bActive);
		instance.Info((ELogModule)149, (ELogAuthor)10, "业务触发自定义屏蔽热键组件", (ReadOnlySpan<(string, object)>)buffer);
		foreach (HashSet<HotKeyComponent> value in ActionNameHotKeyComponentMap.Values)
		{
			foreach (HotKeyComponent item in value)
			{
				if (!excludeHotKeyIndexSet.Contains(item.GetHotKeyMapIndex()))
				{
					item.OnlySetVisibleMode(HotKeyViewDefine.ELogicMode.CustomShield, bActive);
				}
			}
		}
		foreach (HashSet<HotKeyComponent> value2 in AxisNameHotKeyComponentMap.Values)
		{
			foreach (HotKeyComponent item2 in value2)
			{
				if (!excludeHotKeyIndexSet.Contains(item2.GetHotKeyMapIndex()))
				{
					item2.OnlySetVisibleMode(HotKeyViewDefine.ELogicMode.CustomShield, bActive);
				}
			}
		}
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	protected override bool OnClear()
	{
		ClearCursor();
		UiNavigationGlobalData.ClearBlockListener();
		return true;
	}

	public void SetCursorFollowItem(TsUiNavigationBehaviorListener? listener)
	{
		Cursor.SetFollowItem(listener);
	}

	public void SetIsUseMouse(bool value)
	{
		Cursor.SetIsUseMouse(value);
	}

	public void MarkMoveInstantly()
	{
		Cursor.IsMoveInstantly = true;
	}

	public void SetCursorActiveDelayTime(float time)
	{
		Cursor.SetCursorActiveDelayTime(time);
	}

	public void TrySetCursorActive(bool value)
	{
		Cursor.TrySetUseItemUiActive(value);
	}

	public void RefreshCursorActive()
	{
		Cursor.RefreshCursorActive();
	}

	public void RepeatMove()
	{
		Cursor.RepeatMove();
	}

	public void ClearCursor()
	{
		Log.Instance.Info((ELogModule)149, (ELogAuthor)10, "清理光标", default(ReadOnlySpan<(string, object)>));
		Cursor.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearCursor();
		return true;
	}

	public void Tick(float delta)
	{
		Cursor.Tick(delta);
	}

	public void AddActionHotKeyComponent(string actionName, HashSet<HotKeyComponent> hotKeyComponentSet)
	{
		ActionNameHotKeyComponentMap[actionName] = hotKeyComponentSet;
	}

	public HashSet<HotKeyComponent> GetActionHotKeyComponentSet(string actionName)
	{
		return ActionNameHotKeyComponentMap[actionName];
	}

	public HashSet<HotKeyComponent> GetOrAddActionHotKeyComponentSet(string actionName)
	{
		if (!ActionNameHotKeyComponentMap.TryGetValue(actionName, out HashSet<HotKeyComponent> value))
		{
			value = new HashSet<HotKeyComponent>();
			AddActionHotKeyComponent(actionName, value);
		}
		return value;
	}

	private string[]? CheckActionNameInKeySet(string actionName, (IReadOnlyList<string>, bool) inKeyNameData)
	{
		HashSet<string> hashSet = new HashSet<string>(inKeyNameData.Item1);
		(IReadOnlyList<string>, bool)? platformKeyNameDataByActionName = GetPlatformKeyNameDataByActionName(actionName);
		if (!platformKeyNameDataByActionName.HasValue)
		{
			return null;
		}
		bool item = inKeyNameData.Item2;
		bool item2 = platformKeyNameDataByActionName.Value.Item2;
		if (item == item2)
		{
			if (item)
			{
				HashSet<string> hashSet2 = new HashSet<string>();
				foreach (string item3 in platformKeyNameDataByActionName.Value.Item1)
				{
					if (hashSet.Contains(item3))
					{
						hashSet2.Add(item3);
					}
				}
				if (hashSet2.Count == hashSet.Count)
				{
					string[] array = new string[hashSet2.Count];
					hashSet2.CopyTo(array, 0);
					return array;
				}
			}
			else
			{
				foreach (string item4 in platformKeyNameDataByActionName.Value.Item1)
				{
					if (hashSet.Contains(item4))
					{
						return new string[1] { item4 };
					}
				}
			}
		}
		return null;
	}

	private string? CheckAxisNameInKeySet(string axisName, HashSet<string> keyNameSet)
	{
		IReadOnlyList<string> platformKeyNameListByAxisName = GetPlatformKeyNameListByAxisName(axisName);
		if (platformKeyNameListByAxisName == null)
		{
			return null;
		}
		foreach (string item in platformKeyNameListByAxisName)
		{
			if (keyNameSet.Contains(item))
			{
				return item;
			}
		}
		return null;
	}

	public (IReadOnlyList<string>, bool)? GetPlatformKeyNameDataByActionName(string actionName)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			List<string> list = new List<string>();
			combinationActionBindingByActionName.GetCurrentPlatformKeyNameList(list);
			if (list.Count > 0)
			{
				return (list, true);
			}
		}
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(actionName);
		if (actionBinding != null)
		{
			IReadOnlyList<string> currentPlatformKeyNameList = actionBinding.GetCurrentPlatformKeyNameList();
			if (currentPlatformKeyNameList.Count > 0)
			{
				return (currentPlatformKeyNameList, false);
			}
		}
		return null;
	}

	public IReadOnlyList<string>? GetPlatformKeyNameListByAxisName(string axisName)
	{
		InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
		if (axisBinding != null)
		{
			IReadOnlyList<string> currentPlatformKeyNameList = axisBinding.GetCurrentPlatformKeyNameList();
			if (currentPlatformKeyNameList.Count > 0)
			{
				return currentPlatformKeyNameList;
			}
		}
		return null;
	}

	public IReadOnlyList<string> GetGamepadKeyNameListByActionName(string actionName)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			List<string> list = new List<string>();
			combinationActionBindingByActionName.GetCurrentGamepadKeyNameList(list);
			if (list.Count > 0)
			{
				return list;
			}
		}
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(actionName);
		if (actionBinding != null)
		{
			IReadOnlyList<string> currentGamepadKeyNameList = actionBinding.GetCurrentGamepadKeyNameList();
			if (currentGamepadKeyNameList.Count > 0)
			{
				return currentGamepadKeyNameList;
			}
		}
		return Array.Empty<string>();
	}

	public bool CheckActionNameListInNavigation(string refActionName)
	{
		(IReadOnlyList<string>, bool)? platformKeyNameDataByActionName = GetPlatformKeyNameDataByActionName(refActionName);
		if (!platformKeyNameDataByActionName.HasValue)
		{
			return false;
		}
		foreach (var (text2, hashSet2) in ActionNameHotKeyComponentMap)
		{
			if (refActionName == text2 || CheckActionNameInKeySet(text2, platformKeyNameDataByActionName.Value) == null)
			{
				continue;
			}
			foreach (HotKeyComponent item in hashSet2)
			{
				if (item.IsHotKeyActive() && item.IsOccupancyFightInput())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckAxisNameListInNavigation(string refAxisName)
	{
		IReadOnlyList<string> platformKeyNameListByAxisName = GetPlatformKeyNameListByAxisName(refAxisName);
		if (platformKeyNameListByAxisName == null)
		{
			return false;
		}
		HashSet<string> keyNameSet = new HashSet<string>(platformKeyNameListByAxisName);
		foreach (var (text2, hashSet2) in AxisNameHotKeyComponentMap)
		{
			if (refAxisName == text2 || CheckAxisNameInKeySet(text2, keyNameSet) == null)
			{
				continue;
			}
			foreach (HotKeyComponent item in hashSet2)
			{
				if (item.IsHotKeyActive() && item.GetHotKeyFunctionType() != "ShowOnly")
				{
					return true;
				}
			}
		}
		return false;
	}

	public void AddAxisHotKeyComponent(string axisName, HashSet<HotKeyComponent> hotKeyComponentSet)
	{
		AxisNameHotKeyComponentMap[axisName] = hotKeyComponentSet;
	}

	public HashSet<HotKeyComponent> GetAxisHotKeyComponentSet(string axisName)
	{
		return AxisNameHotKeyComponentMap[axisName];
	}

	public HashSet<HotKeyComponent> GetOrAddAxisHotKeyComponentsSet(string axisName)
	{
		if (!AxisNameHotKeyComponentMap.TryGetValue(axisName, out HashSet<HotKeyComponent> value))
		{
			value = new HashSet<HotKeyComponent>();
			AddAxisHotKeyComponent(axisName, value);
		}
		return value;
	}

	public void AddPlatformListener(TsUiNavigationPlatformChangeListener listener)
	{
		PlatformListenerSet.Add(listener);
	}

	public void RemovePlatformListener(TsUiNavigationPlatformChangeListener listener)
	{
		PlatformListenerSet.Remove(listener);
	}

	public void SetGuideFocusListener(TsUiNavigationBehaviorListener listener)
	{
		GuideFocusListenerInternal = listener;
	}

	public void ResetGuideFocusListener()
	{
		GuideFocusListenerInternal = null;
	}

	public static UiNavigationModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new UiNavigationModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiNavigationModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
