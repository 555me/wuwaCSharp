using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputSettingsManager : Singleton
{
	private const int CHECK_COMBINATIONACTIONKEYMAP_SAVE_INTERVAL = 10000;

	private InputActionMapping? ActionMapping;

	private InputAxisMapping? AxisMapping;

	private InputCombinationActionMapping? CombinationActionMapping;

	private InputCombinationAxisMapping? CombinationAxisMapping;

	private Dictionary<string, IList<IList<string>>> CombinationActionKeyMap = new Dictionary<string, IList<IList<string>>>();

	private bool? CombinationActionKeyMapDirty;

	private TimerHandle? CheckCombinationActionKeyMapSaveTimerId;

	private readonly Dictionary<EInputControllerType, HashSet<string>> OriginalCombinationActionNameMap = new Dictionary<EInputControllerType, HashSet<string>>();

	private readonly Dictionary<string, string> NormalToFrenchPcKeysMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> FrenchToNormalPcKeysMap = new Dictionary<string, string>();

	private readonly Dictionary<EKeySettingExclusiveType, EInputBindingType> ExclusiveTypeToBindingTypeMap = new Dictionary<EKeySettingExclusiveType, EInputBindingType>
	{
		[EKeySettingExclusiveType.None] = EInputBindingType.Original,
		[EKeySettingExclusiveType.Motor] = EInputBindingType.Motor,
		[EKeySettingExclusiveType.MeleeMecha] = EInputBindingType.MeleeMecha,
		[EKeySettingExclusiveType.RemoteMecha] = EInputBindingType.RemoteMecha
	};

	private string DeviceLangInternal = "";

	public EKeyboardPrimaryLangId CurrentDeviceLang = EKeyboardPrimaryLangId.Default;

	public EInputBindingType CurrentBindingType;

	private readonly Stat ActionSwitchKeysStat = Stat.Create("InputSettingsManager.ActionSwitchKeys", "", "");

	private readonly Stat AxisSwitchKeysStat = Stat.Create("InputSettingsManager.AxisSwitchKeys", "", "");

	private readonly Stat CombinationActionSwitchKeysStat = Stat.Create("InputSettingsManager.CombinationActionSwitchKeys", "", "");

	private readonly Stat CombinationAxisSwitchKeysStat = Stat.Create("InputSettingsManager.CombinationAxisSwitchKeys", "", "");

	private readonly HashSet<string> OriginalActionNameSet = new HashSet<string>();

	private readonly HashSet<string> OriginalCombinationActionNameSet = new HashSet<string>();

	private readonly Dictionary<EKeySettingExclusiveType, Dictionary<EInputControllerType, HashSet<string>>> InSettingActionNameMap = new Dictionary<EKeySettingExclusiveType, Dictionary<EInputControllerType, HashSet<string>>>();

	private readonly Dictionary<int, HashSet<int>> LinkedTargets = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardActionOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardAxisOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardCombinationActionOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardCombinationAxisOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private static InputSettingsManager? _instance;

	public string DeviceLang
	{
		get
		{
			return DeviceLangInternal;
		}
		set
		{
			if (StringUtils.IsBlank(value))
			{
				DeviceLangInternal = EKeyboardPrimaryLangId.Default;
			}
			else
			{
				DeviceLangInternal = value;
			}
		}
	}

	public bool CheckUseFrenchKeyboard => InputSettings.Instance.GetKeyboardPrimaryLangId() == EKeyboardPrimaryLangId.French;

	public static InputSettingsManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputSettingsManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		ActionMapping = new InputActionMapping();
		ActionMapping.Initialize();
		AxisMapping = new InputAxisMapping();
		AxisMapping.Initialize();
		CombinationActionMapping = new InputCombinationActionMapping();
		CombinationAxisMapping = new InputCombinationAxisMapping();
		RefreshAllActionKeys();
		RefreshAllAxisKeys();
		InitDeviceLangChangeDelegate();
		RefreshCombinationActionKeys();
		RefreshCombinationAxisKeys();
		InitKeySettingKeys();
		InitLinkedTargets();
		RebuildCurrentCombinationRuntimeMappings();
		ConvertInputActionSort();
		ConvertPhantomInput();
		TryFirstSaveKeyMappings();
	}

	public void Clear()
	{
		LinkedTargets.Clear();
		StopCheckCombinationActionKeyMapSave();
		SaveCombinationActionKeyMapIfDirty();
		ClearDeviceLangChangeDelegate();
		ActionMapping.Clear();
		ActionMapping = null;
		AxisMapping.Clear();
		AxisMapping = null;
		CombinationActionMapping.Clear();
		CombinationActionMapping = null;
		CombinationAxisMapping.Clear();
		CombinationAxisMapping = null;
	}

	private void InitLinkedTargets()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		LinkedTargets.Clear();
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		HashSet<int> validIds = new HashSet<int>();
		foreach (KeySetting item3 in configList)
		{
			KeySetting current = item3;
			validIds.Add(current.Id);
		}
		foreach (KeySetting item4 in configList)
		{
			KeySetting current2 = item4;
			for (int i = 0; i < current2.ConnectedKeySettingIdListLength; i++)
			{
				AddTarget(current2.Id, current2.ConnectedKeySettingIdList(i));
			}
			if (current2.FollowConnectedKeySettingId != 0)
			{
				AddTarget(current2.FollowConnectedKeySettingId, current2.Id);
			}
		}
		List<(int, int)> list = new List<(int, int)>();
		foreach (var (num2, hashSet2) in LinkedTargets)
		{
			foreach (int item5 in hashSet2)
			{
				if (num2 < item5 && LinkedTargets.TryGetValue(item5, out HashSet<int> value) && value.Contains(num2))
				{
					list.Add((num2, item5));
				}
			}
		}
		foreach (var item6 in list)
		{
			int item = item6.Item1;
			int item2 = item6.Item2;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("源ID", item);
			buffer[1] = ("目标ID", item2);
			instance.Error((ELogModule)32, (ELogAuthor)96, "键位互相引用，忽略双方关联", (ReadOnlySpan<(string, object)>)buffer);
			LinkedTargets[item].Remove(item2);
			LinkedTargets[item2].Remove(item);
		}
		void AddTarget(int sourceId, int targetId)
		{
			if (!validIds.Contains(sourceId) || !validIds.Contains(targetId) || sourceId == targetId)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("源ID", sourceId);
				buffer2[1] = ("目标ID", targetId);
				instance2.Error((ELogModule)32, (ELogAuthor)96, "键位关联ID不存在或引用自身，忽略关联", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				if (!LinkedTargets.TryGetValue(sourceId, out HashSet<int> value2))
				{
					value2 = new HashSet<int>();
					LinkedTargets.Add(sourceId, value2);
				}
				value2.Add(targetId);
			}
		}
	}

	public IEnumerable<int> GetLinkedTargets(int sourceId)
	{
		if (!LinkedTargets.TryGetValue(sourceId, out HashSet<int> value))
		{
			return Array.Empty<int>();
		}
		return value;
	}

	public bool CheckUseFrenchKeyboardLang(string deviceLang)
	{
		return deviceLang == EKeyboardPrimaryLangId.French;
	}

	private void InitPcKeysMap()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		NormalToFrenchPcKeysMap.Clear();
		FrenchToNormalPcKeysMap.Clear();
		IReadOnlyList<PcKey> pcKeyConfigList = InputSettingsConfig.Instance.GetPcKeyConfigList();
		if (pcKeyConfigList == null)
		{
			return;
		}
		foreach (PcKey item in pcKeyConfigList)
		{
			PcKey current = item;
			if (!StringUtils.IsBlank(current.FrenchKeyName))
			{
				NormalToFrenchPcKeysMap[current.KeyName] = current.FrenchKeyName;
				FrenchToNormalPcKeysMap[current.FrenchKeyName] = current.KeyName;
			}
		}
	}

	private void InitDeviceLangChangeDelegate()
	{
		if (Platform.Instance.IsPcPlatform())
		{
			CurrentDeviceLang = InputSettings.Instance.GetKeyboardPrimaryLangId();
			DeviceLangInternal = CurrentDeviceLang;
			InitPcKeysMap();
			FDeviceLangChange val = DelegateUtils.ToManualReleaseDelegate<FDeviceLangChange>((Delegate)new Action(OnDeviceLangChangeDelegate));
			UKuroStaticLibrary.BindDeviceLangChangeDelegate(ref val);
		}
		else
		{
			CurrentDeviceLang = EKeyboardPrimaryLangId.Default;
			DeviceLangInternal = EKeyboardPrimaryLangId.Default;
		}
	}

	private void ClearDeviceLangChangeDelegate()
	{
		if (Platform.Instance.IsPcPlatform())
		{
			UKuroStaticLibrary.UnBindDeviceLangChangeDelegate();
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnDeviceLangChangeDelegate));
		}
	}

	private void OnDeviceLangChangeDelegate()
	{
		ChangeActionAndAxisPcKeys(CurrentDeviceLang = InputSettings.Instance.GetKeyboardPrimaryLangId());
	}

	private string GetKeyNameByKeyboardLang(string lastDeviceLang, string deviceLang, string originalKeyName)
	{
		if (lastDeviceLang == EKeyboardPrimaryLangId.Default && deviceLang == EKeyboardPrimaryLangId.French)
		{
			if (NormalToFrenchPcKeysMap.TryGetValue(originalKeyName, out string value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
			return originalKeyName;
		}
		if (lastDeviceLang == EKeyboardPrimaryLangId.French && deviceLang == EKeyboardPrimaryLangId.Default)
		{
			if (FrenchToNormalPcKeysMap.TryGetValue(originalKeyName, out string value2) && !string.IsNullOrEmpty(value2))
			{
				return value2;
			}
			return originalKeyName;
		}
		string text = originalKeyName;
		if (lastDeviceLang != EKeyboardPrimaryLangId.Default)
		{
			LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans((EKeyboardPrimaryLangId)lastDeviceLang);
			if (keyTrans != null)
			{
				text = keyTrans.GetOtherToNormalPcKeysMap(originalKeyName);
			}
		}
		if (deviceLang != EKeyboardPrimaryLangId.Default)
		{
			LanguageKeyTransBase keyTrans2 = LanguageKeyTransUtils.GetKeyTrans((EKeyboardPrimaryLangId)deviceLang);
			if (keyTrans2 != null)
			{
				text = keyTrans2.GetNormalToOtherPcKeysMap(text);
			}
		}
		return text;
	}

	private void ChangeActionPcKeys(string lastDeviceLang, string deviceLang)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.Instance.GetAllActionMappingConfig();
		if (allActionMappingConfig == null)
		{
			return;
		}
		foreach (ActionMapping item in allActionMappingConfig)
		{
			ActionMapping current = item;
			string actionName = current.ActionName;
			InputActionBinding actionBinding = GetActionBinding(actionName);
			if (actionBinding == null)
			{
				continue;
			}
			foreach (var (bindingType, list2) in actionBinding.GetCopyKeyNameListToBindingTypeMap())
			{
				List<string> list3 = new List<string>(list2.Count);
				bool flag = false;
				foreach (string item2 in list2)
				{
					InputKey key = InputSettings.Instance.GetKey(item2);
					if (key != null && key.IsKeyboardKey)
					{
						flag = true;
						list3.Add(GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, item2));
					}
					else
					{
						list3.Add(item2);
					}
				}
				if (flag)
				{
					SetActionKeysByBindingType(actionName, list3, bindingType);
				}
			}
		}
	}

	private void ChangeAxisPcKeys(string lastDeviceLang, string deviceLang)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AxisMapping> allAxisMappingConfig = InputSettingsConfig.Instance.GetAllAxisMappingConfig();
		if (allAxisMappingConfig == null)
		{
			return;
		}
		foreach (AxisMapping item in allAxisMappingConfig)
		{
			AxisMapping current = item;
			string axisName = current.AxisName;
			InputAxisBinding axisBinding = GetAxisBinding(axisName);
			if (axisBinding == null)
			{
				continue;
			}
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, float>> item2 in axisBinding.GetCopyKeyNameListToBindingTypeMap())
			{
				EInputBindingType key = item2.Key;
				Dictionary<string, float> value = item2.Value;
				Dictionary<string, float> dictionary = new Dictionary<string, float>();
				bool flag = false;
				foreach (KeyValuePair<string, float> item3 in value)
				{
					string key2 = item3.Key;
					float value2 = item3.Value;
					InputKey key3 = InputSettings.Instance.GetKey(key2);
					if (key3 != null && key3.IsKeyboardKey)
					{
						flag = true;
						dictionary[GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, key2)] = value2;
					}
					else
					{
						dictionary[key2] = value2;
					}
				}
				if (flag)
				{
					SetAxisKeys(axisName, dictionary, key);
				}
			}
		}
	}

	private void ChangeCombinationActionPcKeys(string lastDeviceLang, string deviceLang)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CombinationAction> allCombinationActionConfig = InputSettingsConfig.Instance.GetAllCombinationActionConfig();
		if (allCombinationActionConfig == null)
		{
			return;
		}
		foreach (CombinationAction item in allCombinationActionConfig)
		{
			CombinationAction current = item;
			string actionName = current.ActionName;
			InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item2 in combinationActionBindingByActionName.GetCopyKeyMapToBindingTypeMap())
			{
				EInputBindingType key = item2.Key;
				foreach (KeyValuePair<string, string> item3 in item2.Value)
				{
					string key2 = item3.Key;
					string value = item3.Value;
					InputKey key3 = InputSettings.Instance.GetKey(key2);
					InputKey key4 = InputSettings.Instance.GetKey(value);
					if ((key3 != null && key3.IsKeyboardKey) || (key4 != null && key4.IsKeyboardKey))
					{
						string keyNameByKeyboardLang = GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, key2);
						string keyNameByKeyboardLang2 = GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, value);
						if (!(keyNameByKeyboardLang == key2) || !(keyNameByKeyboardLang2 == value))
						{
							RemoveCombinationActionKeyMap(actionName, key2, value, key);
							AddCombinationActionKeyMap(actionName, keyNameByKeyboardLang, keyNameByKeyboardLang2, key);
						}
					}
				}
			}
		}
	}

	public void ChangeActionAndAxisPcKeys(string deviceLang)
	{
		if (!(DeviceLangInternal == deviceLang))
		{
			string deviceLangInternal = DeviceLangInternal;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("上次键盘设备语种", deviceLangInternal);
			buffer[1] = ("当前键盘设备语种", deviceLang);
			instance.Info((ELogModule)32, (ELogAuthor)10, "识别到键盘设备切换", (ReadOnlySpan<(string, object)>)buffer);
			SkillButtonUiModel.Instance.GamepadData?.AddAllowChangeKeyReason("OnDeviceLangChange");
			DeviceLangInternal = deviceLang;
			ChangeActionPcKeys(deviceLangInternal, deviceLang);
			ChangeAxisPcKeys(deviceLangInternal, deviceLang);
			ChangeCombinationActionPcKeys(deviceLangInternal, deviceLang);
			EventSystem.Instance.Emit(EEventName.OnDeviceLangChange);
			SkillButtonUiModel.Instance.GamepadData?.RemoveAllowChangeKeyReason("OnDeviceLangChange");
			if (Net.Instance.IsServerConnected())
			{
				InputSettingsController.Instance.InputSettingUpdateRequest();
			}
		}
	}

	public bool ConvertAppliedServerKeyboardOverrides(string serverDeviceLang, string localDeviceLang)
	{
		if (!Platform.Instance.IsPcPlatform() || serverDeviceLang == localDeviceLang)
		{
			DeviceLang = localDeviceLang;
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("服务端存储布局", serverDeviceLang);
		buffer[1] = ("本地布局", localDeviceLang);
		instance.Info((ELogModule)32, (ELogAuthor)96, "服务端存储的键盘布局与本地布局不一致，转换服务端键盘覆盖项", (ReadOnlySpan<(string, object)>)buffer);
		SkillButtonUiModel.Instance.GamepadData?.AddAllowChangeKeyReason("OnDeviceLangChange");
		try
		{
			ConvertAppliedActionKeyboardOverrides(serverDeviceLang, localDeviceLang);
			ConvertAppliedAxisKeyboardOverrides(serverDeviceLang, localDeviceLang);
			ConvertAppliedCombinationActionKeyboardOverrides(serverDeviceLang, localDeviceLang);
			ConvertAppliedCombinationAxisKeyboardOverrides(serverDeviceLang, localDeviceLang);
		}
		finally
		{
			DeviceLang = localDeviceLang;
			SkillButtonUiModel.Instance.GamepadData?.RemoveAllowChangeKeyReason("OnDeviceLangChange");
		}
		EventSystem.Instance.Emit(EEventName.OnDeviceLangChange);
		return true;
	}

	private string ConvertKeyboardKeyName(string lastDeviceLang, string deviceLang, string keyName)
	{
		InputKey key = InputSettings.Instance.GetKey(keyName);
		if (key == null || !key.IsKeyboardKey)
		{
			return keyName;
		}
		return GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, keyName);
	}

	private void ConvertAppliedActionKeyboardOverrides(string lastDeviceLang, string deviceLang)
	{
		foreach (var (actionName, hashSet2) in AppliedKeyboardActionOverrides)
		{
			InputActionBinding actionBinding = GetActionBinding(actionName);
			if (actionBinding == null)
			{
				continue;
			}
			foreach (EInputBindingType item in hashSet2)
			{
				List<string> list = new List<string>();
				actionBinding.GetPcKeyNameListByBindingType(list, item);
				List<string> list2 = new List<string>(list.Count);
				bool flag = false;
				foreach (string item2 in list)
				{
					string text2 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, item2);
					if (text2 != item2)
					{
						flag = true;
					}
					list2.Add(text2);
				}
				if (flag)
				{
					actionBinding.SetKeyboardKeys(list2, item);
				}
			}
		}
	}

	private void ConvertAppliedAxisKeyboardOverrides(string lastDeviceLang, string deviceLang)
	{
		foreach (KeyValuePair<string, HashSet<EInputBindingType>> appliedKeyboardAxisOverride in AppliedKeyboardAxisOverrides)
		{
			appliedKeyboardAxisOverride.Deconstruct(out var key, out var value);
			string axisName = key;
			HashSet<EInputBindingType> hashSet = value;
			InputAxisBinding axisBinding = GetAxisBinding(axisName);
			if (axisBinding == null)
			{
				continue;
			}
			foreach (EInputBindingType item in hashSet)
			{
				Dictionary<string, float> dictionary = new Dictionary<string, float>();
				axisBinding.GetPcKeyScaleMap(dictionary, item);
				Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
				bool flag = false;
				foreach (KeyValuePair<string, float> item2 in dictionary)
				{
					item2.Deconstruct(out key, out var value2);
					string text = key;
					float value3 = value2;
					string text2 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, text);
					if (text2 != text)
					{
						flag = true;
					}
					dictionary2[text2] = value3;
				}
				if (flag)
				{
					axisBinding.SetKeyboardKeys(dictionary2, item);
				}
			}
		}
	}

	private void ConvertAppliedCombinationActionKeyboardOverrides(string lastDeviceLang, string deviceLang)
	{
		foreach (KeyValuePair<string, HashSet<EInputBindingType>> appliedKeyboardCombinationActionOverride in AppliedKeyboardCombinationActionOverrides)
		{
			appliedKeyboardCombinationActionOverride.Deconstruct(out var key, out var value);
			string actionName = key;
			HashSet<EInputBindingType> hashSet = value;
			InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			foreach (EInputBindingType item in hashSet)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				combinationActionBindingByActionName.GetPcKeyNameMap(dictionary, item);
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				bool flag = false;
				foreach (KeyValuePair<string, string> item2 in dictionary)
				{
					item2.Deconstruct(out key, out var value2);
					string text = key;
					string text2 = value2;
					string text3 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, text);
					string text4 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, text2);
					if (text3 != text || text4 != text2)
					{
						flag = true;
					}
					dictionary2[text3] = text4;
				}
				if (flag)
				{
					combinationActionBindingByActionName.ReplaceKeyboardKeyMap(item, dictionary2);
				}
			}
		}
	}

	private void ConvertAppliedCombinationAxisKeyboardOverrides(string lastDeviceLang, string deviceLang)
	{
		foreach (KeyValuePair<string, HashSet<EInputBindingType>> appliedKeyboardCombinationAxisOverride in AppliedKeyboardCombinationAxisOverrides)
		{
			appliedKeyboardCombinationAxisOverride.Deconstruct(out var key, out var value);
			string axisName = key;
			HashSet<EInputBindingType> hashSet = value;
			InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(axisName);
			if (combinationAxisBindingByAxisName == null)
			{
				continue;
			}
			foreach (EInputBindingType item in hashSet)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				combinationAxisBindingByAxisName.GetPcKeyNameMap(dictionary, item);
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				bool flag = false;
				foreach (KeyValuePair<string, string> item2 in dictionary)
				{
					item2.Deconstruct(out key, out var value2);
					string text = key;
					string text2 = value2;
					string text3 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, text2);
					string text4 = ConvertKeyboardKeyName(lastDeviceLang, deviceLang, text);
					if (text3 != text2 || text4 != text)
					{
						flag = true;
					}
					dictionary2[text4] = text3;
				}
				if (flag)
				{
					combinationAxisBindingByAxisName.ReplaceKeyboardKeyMap(item, dictionary2);
				}
			}
		}
	}

	public void RebuildDefaultInputSnapshot()
	{
		ResetAllActionAndAxisBindingStates();
		InputSettings.Instance.ClearCombinationActionMappings();
		InputSettings.Instance.ClearCombinationAxisMappings();
		RefreshAllActionKeys();
		RefreshAllAxisKeys();
		RefreshCombinationActionKeys();
		RefreshCombinationAxisKeys();
		InitKeySettingKeys();
		SwitchKeysByBindingType(CurrentBindingType);
	}

	private void ResetAllActionAndAxisBindingStates()
	{
		ActionMapping?.ResetAllActionBindingStates();
		AxisMapping?.ResetAllAxisBindingStates();
	}

	public void ResetDefaultInputKey()
	{
		RebuildDefaultInputSnapshot();
		InputSettings.Instance.SaveKeyMappings();
	}

	public void ClearAllKeys()
	{
		ActionMapping?.ClearAllActionKeys();
		AxisMapping?.ClearAllAxisKeys();
		ClearCombinationActionKeyMap();
		ClearCombinationAxisKeyMap();
	}

	public void RefreshAllActionKeys()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.Instance.GetAllActionMappingConfig();
		if (allActionMappingConfig == null)
		{
			return;
		}
		foreach (ActionMapping item in allActionMappingConfig)
		{
			ActionMapping current = item;
			string actionName = current.ActionName;
			OriginalActionNameSet.Add(actionName);
			for (int i = 0; i < current.ExclusiveTypeListLength; i++)
			{
				SetDefaultConfigActionKeys(actionName, current, (EInputBindingType)current.ExclusiveTypeList(i));
			}
		}
	}

	private void SetDefaultConfigActionKeys(string actionName, ActionMapping actionMappingConfig, EInputBindingType bindingType)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		if (CheckUseFrenchKeyboard)
		{
			for (int i = 0; i < actionMappingConfig.FrancePcKeysLength; i++)
			{
				list.Add(actionMappingConfig.FrancePcKeys(i));
			}
		}
		else
		{
			LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang);
			if (keyTrans != null)
			{
				string[] actionPcKeys = keyTrans.GetActionPcKeys(actionMappingConfig);
				list.AddRange(actionPcKeys);
			}
		}
		List<string> list2 = new List<string>();
		for (int j = 0; j < actionMappingConfig.GamepadKeysLength; j++)
		{
			string text = actionMappingConfig.GamepadKeys(j);
			if (!string.IsNullOrEmpty(text))
			{
				list2.Add(text);
			}
		}
		List<string> list3 = new List<string>(list);
		list3.AddRange(list2);
		SetActionKeysByBindingType(actionName, list3, bindingType);
	}

	public void RefreshAllAxisKeys()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AxisMapping> allAxisMappingConfig = InputSettingsConfig.Instance.GetAllAxisMappingConfig();
		if (allAxisMappingConfig == null)
		{
			return;
		}
		foreach (AxisMapping item in allAxisMappingConfig)
		{
			AxisMapping current = item;
			string axisName = current.AxisName;
			for (int i = 0; i < current.ExclusiveTypeListLength; i++)
			{
				SetDefaultConfigAxisKeys(axisName, current, (EInputBindingType)current.ExclusiveTypeList(i));
			}
		}
	}

	private void SetDefaultConfigAxisKeys(string axisName, AxisMapping axisMappingConfig, EInputBindingType bindingType)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		DicStringFloat value;
		if (CheckUseFrenchKeyboard)
		{
			for (int i = 0; i < axisMappingConfig.FrancePcKeysLength; i++)
			{
				Nullable val = axisMappingConfig.FrancePcKeys(i);
				Dictionary<string, float> dictionary2 = dictionary;
				value = val.Value;
				string key = value.Key;
				value = val.Value;
				dictionary2[key] = value.Value;
			}
		}
		else
		{
			LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang);
			if (keyTrans != null)
			{
				dictionary = keyTrans.GetAxisPcKeys(axisMappingConfig);
			}
		}
		Dictionary<string, float> dictionary3 = new Dictionary<string, float>();
		for (int j = 0; j < axisMappingConfig.GamepadKeysLength; j++)
		{
			Nullable val2 = axisMappingConfig.GamepadKeys(j);
			value = val2.Value;
			string key2 = value.Key;
			value = val2.Value;
			dictionary3[key2] = value.Value;
		}
		Dictionary<string, float> dictionary4 = new Dictionary<string, float>();
		DictionaryExtension.AddRange<string, float>((IDictionary<string, float>)dictionary4, (IEnumerable<KeyValuePair<string, float>>)dictionary);
		DictionaryExtension.AddRange<string, float>((IDictionary<string, float>)dictionary4, (IEnumerable<KeyValuePair<string, float>>)dictionary3);
		SetAxisKeys(axisName, dictionary4, bindingType);
	}

	public void ResetActionKeyByName(string actionName, EInputBindingType bindingType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(actionName);
		if (!actionMappingConfigByActionName.HasValue)
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)75, "Action按键配置不存在", new ReadOnlySpan<(string, object)>(("ActionName", (object)actionName)));
		}
		else
		{
			SetDefaultConfigActionKeys(actionName, actionMappingConfigByActionName.Value, bindingType);
		}
	}

	public void ResetAxisKeyByName(string axisName, EInputBindingType bindingType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable axisMappingConfigByAxisName = InputSettingsConfig.Instance.GetAxisMappingConfigByAxisName(axisName);
		if (!axisMappingConfigByAxisName.HasValue)
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)75, "Axis按键配置不存在", new ReadOnlySpan<(string, object)>(("AxisName", (object)axisName)));
		}
		else
		{
			SetDefaultConfigAxisKeys(axisName, axisMappingConfigByAxisName.Value, bindingType);
		}
	}

	public void ResetCombinationActionKeyByName(string actionName, EInputControllerType inputControllerType, EInputBindingType bindingType)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		List<List<string>> list = new List<List<string>>();
		if (CombinationActionKeyMap.TryGetValue(actionName, out IList<IList<string>> value) && value != null)
		{
			foreach (IList<string> item in value)
			{
				int num = 2;
				List<string> list2 = new List<string>(num);
				CollectionsMarshal.SetCount(list2, num);
				Span<string> span = CollectionsMarshal.AsSpan(list2);
				int num2 = 0;
				span[num2] = item[0];
				num2++;
				span[num2] = item[1];
				list.AddRange((List<string>)list2);
			}
		}
		foreach (List<string> item2 in list)
		{
			string mainKeyName = item2[0];
			string secondaryKeyName = item2[1];
			RemoveCombinationActionKeyMap(actionName, mainKeyName, secondaryKeyName, bindingType);
		}
		if (IsOriginalCombinationActionName(actionName, inputControllerType))
		{
			Nullable combinationActionConfigByActionName = InputSettingsConfig.Instance.GetCombinationActionConfigByActionName(actionName);
			if (!combinationActionConfigByActionName.HasValue)
			{
				Log.Instance.Error((ELogModule)32, (ELogAuthor)75, "组合Action按键配置不存在", new ReadOnlySpan<(string, object)>(("ActionName", (object)actionName)));
				return;
			}
			OriginalCombinationActionNameMap.TryGetValue(EInputControllerType.Keyboard, out HashSet<string> value2);
			OriginalCombinationActionNameMap.TryGetValue(EInputControllerType.Gamepad, out HashSet<string> value3);
			SetDefaultConfigCombinationActionKeys(combinationActionConfigByActionName.Value, value2, value3, bindingType);
		}
	}

	public EInputBindingType GetBindTypeByExclusiveType(EKeySettingExclusiveType exclusiveType)
	{
		if (!ExclusiveTypeToBindingTypeMap.TryGetValue(exclusiveType, out var value))
		{
			return EInputBindingType.Original;
		}
		return value;
	}

	public EKeySettingExclusiveType GetExclusiveTypeByBindingType(EInputBindingType bindingType)
	{
		foreach (KeyValuePair<EKeySettingExclusiveType, EInputBindingType> item in ExclusiveTypeToBindingTypeMap)
		{
			if (item.Value == bindingType)
			{
				return item.Key;
			}
		}
		return EKeySettingExclusiveType.None;
	}

	public InputActionBinding? GetActionBinding(string actionName)
	{
		return ActionMapping.GetActionBinding(actionName);
	}

	public IReadOnlyDictionary<string, InputActionBinding> GetActionBindingMap()
	{
		return ActionMapping.GetActionBindingMap();
	}

	public InputActionBinding? GetActionBindingByConfigId(int configId)
	{
		return ActionMapping.GetActionBindingByConfigId(configId);
	}

	public string? CheckGetActionKeyIconPath(InputActionBinding actionBinding)
	{
		InputKey currentPlatformKey = actionBinding.GetCurrentPlatformKey();
		if (currentPlatformKey == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActionName", actionBinding.GetActionName());
			buffer[1] = ("KeyName", null);
			instance.Error((ELogModule)32, (ELogAuthor)10, "Action找不到对应按键", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		string keyIconPath = currentPlatformKey.GetKeyIconPath();
		if (string.IsNullOrEmpty(keyIconPath))
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "此按键配置了空的图标路径", new ReadOnlySpan<(string, object)>(("KeyName", (object)currentPlatformKey.GetKeyName())));
			return null;
		}
		return keyIconPath;
	}

	public IReadOnlySet<InputActionBinding>? GetActionBindingByActionMappingType(EActionMappingType actionMappingType)
	{
		return ActionMapping.GetActionBindingByActionMappingType(actionMappingType);
	}

	public void SetActionKeysByBindingType(string actionName, List<string> keys, EInputBindingType bindingType)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "设置Action按键", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		ActionMapping.SetKeys(actionName, keys, bindingType);
	}

	public void SetActionKeys(string actionName, List<string> keys)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "设置Action按键", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		InputActionBinding actionBinding = ActionMapping.GetActionBinding(actionName);
		if (actionBinding == null)
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "设置Action按键时，找不到对应Action", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			ActionMapping.SetKeys(actionName, keys, actionBinding.CurrentBindingType);
		}
	}

	public void RefreshActionKeys(string actionName, TArray<FInputActionKeyMapping> actionMappings, EInputBindingType bindingType)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "刷新Action按键", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		ActionMapping.RefreshKeysByActionMappings(actionName, actionMappings, bindingType);
	}

	public InputAxisBinding? GetAxisBinding(string axisName)
	{
		return AxisMapping.GetAxisBinding(axisName);
	}

	public IReadOnlyDictionary<string, InputAxisBinding> GetAxisBindingMap()
	{
		return AxisMapping.GetAxisBindingMap();
	}

	public IReadOnlySet<InputAxisBinding>? GetAxisBindingByAxisMappingType(EAxisMappingType axisMappingType)
	{
		return AxisMapping.GetAxisBindingByAxisMappingType(axisMappingType);
	}

	public string? CheckGetAxisKeyIconPath(InputAxisBinding axisBinding)
	{
		InputAxisKey currentPlatformKey = axisBinding.GetCurrentPlatformKey();
		if (currentPlatformKey == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AxisName", axisBinding.GetAxisName());
			buffer[1] = ("KeyName", null);
			instance.Error((ELogModule)32, (ELogAuthor)10, "Axis找不到对应按键", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		string keyIconPath = currentPlatformKey.GetKeyIconPath();
		if (string.IsNullOrEmpty(keyIconPath))
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "此按键配置了空的图标路径", new ReadOnlySpan<(string, object)>(("KeyName", (object)currentPlatformKey.KeyName)));
			return null;
		}
		return keyIconPath;
	}

	public (bool IsContain, InputAxisBinding? ContainAxisBinding) ContainAxisKeyByType(EAxisMappingType axisMappingType, string keyName)
	{
		IReadOnlySet<InputAxisBinding> axisBindingByAxisMappingType = AxisMapping.GetAxisBindingByAxisMappingType(axisMappingType);
		if (axisBindingByAxisMappingType != null)
		{
			foreach (InputAxisBinding item in axisBindingByAxisMappingType)
			{
				if (item.HasKey(keyName))
				{
					return (IsContain: true, ContainAxisBinding: item);
				}
			}
		}
		return (IsContain: false, ContainAxisBinding: null);
	}

	public void SetAxisKeys(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "设置Axis按键", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		AxisMapping.SetKeys(axisName, keyScaleMap, bindingType);
	}

	public void RefreshAxisKeys(string axisName, TArray<FInputAxisKeyMapping> axisMappings, EInputBindingType bindingType)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "刷新Axis按键", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		AxisMapping.RefreshKeys(axisName, axisMappings, bindingType);
	}

	public void RefreshCombinationActionKeys()
	{
		ClearCombinationActionKeyMap();
		CombinationActionKeyMap.Clear();
		SetCombinationActionKeyMapDirty();
		RefreshCombinationActionFromConfig();
	}

	private void RefreshCombinationActionFromConfig()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		OriginalCombinationActionNameMap.Clear();
		IReadOnlyList<CombinationAction> allCombinationActionConfig = InputSettingsConfig.Instance.GetAllCombinationActionConfig();
		if (allCombinationActionConfig == null)
		{
			return;
		}
		OriginalCombinationActionNameSet.Clear();
		foreach (CombinationAction item in allCombinationActionConfig)
		{
			CombinationAction current = item;
			OriginalCombinationActionNameSet.Add(current.ActionName);
		}
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (CombinationAction item2 in allCombinationActionConfig)
		{
			CombinationAction current2 = item2;
			for (int i = 0; i < current2.ExclusiveTypeListLength; i++)
			{
				SetDefaultConfigCombinationActionKeys(current2, hashSet, hashSet2, (EInputBindingType)current2.ExclusiveTypeList(i));
			}
		}
		OriginalCombinationActionNameMap[EInputControllerType.Keyboard] = hashSet;
		OriginalCombinationActionNameMap[EInputControllerType.Gamepad] = hashSet2;
	}

	private void SetDefaultConfigCombinationActionKeys(CombinationAction combinationActionConfig, HashSet<string> keyboardOriginalCombinationActionNameSet, HashSet<string> gamepadOriginalCombinationActionNameSet, EInputBindingType bindingType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		string actionName = combinationActionConfig.ActionName;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (CheckUseFrenchKeyboard)
		{
			dictionary = combinationActionConfig.FrancePcKeys();
		}
		else
		{
			LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang);
			if (keyTrans != null)
			{
				dictionary = keyTrans.GetCombinationActionPcKeys(combinationActionConfig);
			}
		}
		DicIntInt value;
		foreach (var (mainKeyName, secondaryKeyName) in dictionary)
		{
			InputCombinationActionBinding inputCombinationActionBinding = AddCombinationActionKeyMap(actionName, mainKeyName, secondaryKeyName, bindingType);
			Dictionary<EKeySettingExclusiveType, int> dictionary2 = new Dictionary<EKeySettingExclusiveType, int>();
			for (int i = 0; i < combinationActionConfig.KeyboardVersionMapLength; i++)
			{
				Nullable val = combinationActionConfig.KeyboardVersionMap(i);
				value = val.Value;
				EKeySettingExclusiveType key = (EKeySettingExclusiveType)value.Key;
				value = val.Value;
				dictionary2.Add(key, value.Value);
			}
			inputCombinationActionBinding?.SetKeyboardVersionMap(dictionary2);
			keyboardOriginalCombinationActionNameSet.Add(actionName);
		}
		if (combinationActionConfig.GamepadKeysLength <= 0)
		{
			return;
		}
		for (int j = 0; j < combinationActionConfig.GamepadKeysLength; j++)
		{
			Nullable val2 = combinationActionConfig.GamepadKeys(j);
			DicStringString value2 = val2.Value;
			string key2 = value2.Key;
			value2 = val2.Value;
			string value3 = value2.Value;
			InputCombinationActionBinding inputCombinationActionBinding2 = AddCombinationActionKeyMap(actionName, key2, value3, bindingType);
			Dictionary<EKeySettingExclusiveType, int> dictionary3 = new Dictionary<EKeySettingExclusiveType, int>();
			for (int k = 0; k < combinationActionConfig.GamepadVersionMapLength; k++)
			{
				Nullable val3 = combinationActionConfig.GamepadVersionMap(k);
				value = val3.Value;
				EKeySettingExclusiveType key3 = (EKeySettingExclusiveType)value.Key;
				value = val3.Value;
				dictionary3.Add(key3, value.Value);
			}
			inputCombinationActionBinding2?.SetGamepadVersionMap(dictionary3);
			gamepadOriginalCombinationActionNameSet.Add(actionName);
		}
	}

	public InputCombinationActionBinding? SetCombinationActionKeyboardKeys(string actionName, Dictionary<string, string> keyNameMap, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		combinationActionBindingByActionName.GetPcKeyNameMap(dictionary, bindingType);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string key = item.Key;
			string value = item.Value;
			RemoveCombinationActionKeyMap(actionName, key, value, bindingType);
		}
		foreach (KeyValuePair<string, string> item2 in keyNameMap)
		{
			string key2 = item2.Key;
			string value2 = item2.Value;
			AddCombinationActionKeyMap(actionName, key2, value2, bindingType);
		}
		return combinationActionBindingByActionName;
	}

	public InputCombinationActionBinding? SetOrAddCombinationActionKeyboardKeys(string actionName, IReadOnlyDictionary<string, string>? keyNameMap, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			IReadOnlyDictionary<string, string> pcKeyNameMap = combinationActionBindingByActionName.GetPcKeyNameMap(bindingType);
			if (pcKeyNameMap != null)
			{
				foreach (var (mainKeyName, secondaryKeyName) in pcKeyNameMap)
				{
					RemoveCombinationActionKeyMap(actionName, mainKeyName, secondaryKeyName, bindingType);
				}
			}
		}
		if (keyNameMap != null)
		{
			foreach (KeyValuePair<string, string> item in keyNameMap)
			{
				string key = item.Key;
				string value = item.Value;
				AddCombinationActionKeyMap(actionName, key, value, bindingType);
			}
		}
		return combinationActionBindingByActionName;
	}

	public InputCombinationActionBinding? SetCombinationActionGamepadKeys(string actionName, Dictionary<string, string> keyNameMap, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		combinationActionBindingByActionName.GetGamepadKeyNameMapByBindingType(dictionary, bindingType);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string key = item.Key;
			string value = item.Value;
			RemoveCombinationActionKeyMap(actionName, key, value, bindingType);
		}
		if (keyNameMap.Count > 0)
		{
			foreach (KeyValuePair<string, string> item2 in keyNameMap)
			{
				string key2 = item2.Key;
				string value2 = item2.Value;
				AddCombinationActionKeyMap(actionName, key2, value2, bindingType);
			}
		}
		else
		{
			AddCombinationActionKeyMapEmptyData(actionName, bindingType);
		}
		return combinationActionBindingByActionName;
	}

	public InputCombinationActionBinding? SetOrAddCombinationActionGamepadKeys(string actionName, IReadOnlyDictionary<string, string>? keyNameMap, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		string value;
		string key;
		if (combinationActionBindingByActionName != null)
		{
			IReadOnlyDictionary<string, string> gamepadKeyNameMapByBindingType = combinationActionBindingByActionName.GetGamepadKeyNameMapByBindingType(bindingType);
			if (gamepadKeyNameMapByBindingType != null)
			{
				foreach (KeyValuePair<string, string> item in gamepadKeyNameMapByBindingType)
				{
					item.Deconstruct(out value, out key);
					string mainKeyName = value;
					string secondaryKeyName = key;
					RemoveCombinationActionKeyMap(actionName, mainKeyName, secondaryKeyName, bindingType);
				}
			}
		}
		if (keyNameMap != null)
		{
			foreach (KeyValuePair<string, string> item2 in keyNameMap)
			{
				item2.Deconstruct(out key, out value);
				string mainKeyName2 = key;
				string secondaryKeyName2 = value;
				AddCombinationActionKeyMap(actionName, mainKeyName2, secondaryKeyName2, bindingType);
			}
		}
		return combinationActionBindingByActionName;
	}

	public void ConvertInputActionSort()
	{
		if (new bool?(LocalStorage.GetGlobal(ELocalStorageGlobalKey.IsConvertInputActionSort, defaultValue: false)) == true || ActionMapping == null)
		{
			return;
		}
		foreach (InputActionBinding value in ((IReadOnlyDictionary<string, InputActionBinding>)ActionMapping.GetActionBindingMap()).Values)
		{
			value.ConvertSort();
		}
		InputSettings.Instance.SaveKeyMappings();
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsConvertInputActionSort, value: true);
	}

	private void ConvertPhantomInput()
	{
		if (new bool?(LocalStorage.GetGlobal(ELocalStorageGlobalKey.IsConvertInput, defaultValue: false)) != true)
		{
			ConvertPhantomInputInternal();
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsConvertInput, value: true);
		}
	}

	private void TryFirstSaveKeyMappings()
	{
		if (new bool?(LocalStorage.GetGlobal(ELocalStorageGlobalKey.IsSavedKeyMappings, defaultValue: false)) != true)
		{
			InputSettings.Instance.SaveKeyMappings();
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsSavedKeyMappings, value: true);
		}
	}

	private void ConvertPhantomInputInternal()
	{
		InputActionBinding actionBinding = GetActionBinding("幻象2");
		if (actionBinding == null || !actionBinding.HasKey(EKey.Gamepad_LeftTrigger))
		{
			return;
		}
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName("幻象2");
		if (combinationActionBindingByActionName == null || !combinationActionBindingByActionName.HasKey(EKey.Gamepad_LeftShoulder, EKey.Gamepad_FaceButton_Left, EInputBindingType.Original))
		{
			return;
		}
		string reference = EKey.Gamepad_LeftTrigger;
		actionBinding.RemoveKeys(new Span<string>(ref reference), EInputBindingType.Original);
		InputActionBinding actionBinding2 = GetActionBinding("瞄准");
		if (actionBinding2 != null && !actionBinding2.HasKey(EKey.Gamepad_LeftTrigger))
		{
			string reference2 = EKey.Gamepad_LeftTrigger;
			actionBinding2.AddKeys(new Span<string>(ref reference2), EInputBindingType.Original);
		}
		InputCombinationActionBinding combinationActionBindingByActionName2 = GetCombinationActionBindingByActionName("瞄准");
		if (combinationActionBindingByActionName2 != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName2.GetGamepadKeyNameMapByBindingType(dictionary, EInputBindingType.Original);
			if (dictionary.TryGetValue(EKey.Gamepad_LeftShoulder, out var value) && value == EKey.Gamepad_FaceButton_Left)
			{
				combinationActionBindingByActionName2.RemoveKey(EKey.Gamepad_LeftShoulder, EInputBindingType.Original);
			}
		}
	}

	public void ClearCombinationActionKeyMap()
	{
		CombinationActionMapping?.Clear();
		CombinationActionKeyMap.Clear();
		InputSettings.Instance.ClearCombinationActionMappings();
		SetCombinationActionKeyMapDirty();
	}

	public void ReplaceCombinationActionDeviceKeyMap(string actionName, EInputControllerType inputControllerType, EInputBindingType bindingType, IReadOnlyDictionary<string, string> keyMap)
	{
		InputCombinationActionBinding inputCombinationActionBinding = TryGetCombinationActionBinding(actionName);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionName", actionName);
		buffer[1] = ("InputControllerType", inputControllerType);
		buffer[2] = ("bindingType", bindingType);
		buffer[3] = ("keyMap", keyMap);
		instance.Info((ELogModule)32, (ELogAuthor)96, "整体替换组合Action按键", (ReadOnlySpan<(string, object)>)buffer);
		if (inputControllerType == EInputControllerType.Gamepad)
		{
			inputCombinationActionBinding.ReplaceGamepadKeyMap(bindingType, keyMap);
		}
		else
		{
			inputCombinationActionBinding.ReplaceKeyboardKeyMap(bindingType, keyMap);
		}
		SetCombinationActionKeyMapDirty();
	}

	public void ReplaceCombinationAxisDeviceKeyMap(string axisName, EInputControllerType inputControllerType, EInputBindingType bindingType, IReadOnlyDictionary<string, string> keyMap)
	{
		InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(axisName);
		if (combinationAxisBindingByAxisName != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("AxisName", axisName);
			buffer[1] = ("InputControllerType", inputControllerType);
			buffer[2] = ("bindingType", bindingType);
			buffer[3] = ("keyMap", keyMap);
			instance.Info((ELogModule)32, (ELogAuthor)96, "整体替换组合Axis按键", (ReadOnlySpan<(string, object)>)buffer);
			if (inputControllerType == EInputControllerType.Gamepad)
			{
				combinationAxisBindingByAxisName.ReplaceGamepadKeyMap(bindingType, keyMap);
			}
			else
			{
				combinationAxisBindingByAxisName.ReplaceKeyboardKeyMap(bindingType, keyMap);
			}
		}
	}

	public void RebuildCurrentCombinationRuntimeMappings()
	{
		int num = RebuildCurrentCombinationActionRuntimeMappings();
		int num2 = RebuildCurrentCombinationAxisRuntimeMappings();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("BindingType", CurrentBindingType);
		buffer[1] = ("CombinationActionKeyPairCount", num);
		buffer[2] = ("CombinationAxisKeyPairCount", num2);
		instance.Info((ELogModule)32, (ELogAuthor)96, "组合键运行时按键映射重建完成", (ReadOnlySpan<(string, object)>)buffer);
	}

	private int RebuildCurrentCombinationActionRuntimeMappings()
	{
		InputSettings.Instance.ClearCombinationActionMappings();
		CombinationActionMapping.ClearKeyNameIndex();
		CombinationActionKeyMap.Clear();
		int num = 0;
		foreach (InputCombinationActionBinding value in CombinationActionMapping.GetCombinationActionBindingMap().Values)
		{
			string actionName = value.GetActionName();
			if (string.IsNullOrEmpty(actionName))
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			value.GetKeyMapByBindingType(dictionary, CurrentBindingType);
			List<IList<string>> list = new List<IList<string>>();
			foreach (var (text3, text4) in dictionary)
			{
				CombinationActionMapping.AddKeyNameIndex(value, text3, text4);
				InputSettings.Instance.NewInputCombinationActionKey(actionName, text3, text4);
				list.Add(new List<string> { text3, text4 });
			}
			if (list.Count > 0)
			{
				CombinationActionKeyMap[actionName] = list;
			}
			num += list.Count;
		}
		SetCombinationActionKeyMapDirty();
		return num;
	}

	private int RebuildCurrentCombinationAxisRuntimeMappings()
	{
		InputSettings.Instance.ClearCombinationAxisMappings();
		CombinationAxisMapping.ClearKeyNameIndex();
		int num = 0;
		foreach (InputCombinationAxisBinding value in CombinationAxisMapping.GetCombinationAxisBindingMap().Values)
		{
			string axisName = value.GetAxisName();
			if (string.IsNullOrEmpty(axisName))
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			value.GetKeyMap(dictionary, CurrentBindingType);
			foreach (var (text3, mainKeyName) in dictionary)
			{
				if (!value.TryGetSourceAxisValueByBindingType(text3, CurrentBindingType, out var scale))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("AxisName", axisName);
					buffer[1] = ("secondaryKeyName", text3);
					buffer[2] = ("bindingType", CurrentBindingType);
					instance.Warn((ELogModule)32, (ELogAuthor)96, "重建组合Axis运行时映射时，副键找不到有效的轴输入值", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					CombinationAxisMapping.AddKeyNameIndex(value, text3, mainKeyName);
					InputSettings.Instance.NewInputCombinationAxisKey(axisName, mainKeyName, text3, scale);
					num++;
				}
			}
		}
		return num;
	}

	public InputCombinationActionBinding? AddCombinationActionKeyMap(string actionName, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding result = AddCombinationActionKeyMapInternal(actionName, mainKeyName, secondaryKeyName, bindingType);
		if (CombinationActionKeyMap.TryGetValue(actionName, out IList<IList<string>> value) && value != null)
		{
			string[] item = new string[2] { mainKeyName, secondaryKeyName };
			bool flag = false;
			foreach (IList<string> item3 in value)
			{
				if (item3[0] == mainKeyName && item3[1] == secondaryKeyName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				value.Add(item);
			}
		}
		else
		{
			string[] item2 = new string[2] { mainKeyName, secondaryKeyName };
			CombinationActionKeyMap[actionName] = new List<IList<string>> { item2 };
		}
		SetCombinationActionKeyMapDirty();
		return result;
	}

	public void AddCombinationActionKeyMapEmptyData(string actionName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding inputCombinationActionBinding = TryGetCombinationActionBinding(actionName);
		if (inputCombinationActionBinding != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActionName", actionName);
			buffer[1] = ("bindingType", bindingType);
			instance.Info((ELogModule)32, (ELogAuthor)10, "添加组合键按键空数据", (ReadOnlySpan<(string, object)>)buffer);
			inputCombinationActionBinding.AddKeyEmptyData(bindingType);
			SetCombinationActionKeyMapDirty();
		}
	}

	private InputCombinationActionBinding? ReplaceCombinationActionKeyMapInternal(string actionName, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding inputCombinationActionBinding = TryGetCombinationActionBinding(actionName);
		if (inputCombinationActionBinding == null)
		{
			return null;
		}
		string secondaryKeyNameByMainKey = inputCombinationActionBinding.GetSecondaryKeyNameByMainKey(mainKeyName, bindingType);
		if (!string.IsNullOrEmpty(secondaryKeyNameByMainKey) && secondaryKeyNameByMainKey != secondaryKeyName)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ActionName", inputCombinationActionBinding.GetActionName());
			buffer[1] = ("mainKeyName", mainKeyName);
			buffer[2] = ("secondaryKeyName", secondaryKeyNameByMainKey);
			instance.Info((ELogModule)32, (ELogAuthor)10, "组合键主键已存在,更换旧的组合键数据", (ReadOnlySpan<(string, object)>)buffer);
			RemoveCombinationActionKeyMap(actionName, mainKeyName, secondaryKeyNameByMainKey, bindingType);
		}
		return AddCombinationActionKeyMapInternal(actionName, mainKeyName, secondaryKeyName, bindingType);
	}

	private InputCombinationActionBinding? AddCombinationActionKeyMapInternal(string actionName, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding inputCombinationActionBinding = TryGetCombinationActionBinding(actionName);
		if (inputCombinationActionBinding == null)
		{
			return null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActionName", inputCombinationActionBinding.GetActionName());
		buffer[1] = ("mainKeyName", mainKeyName);
		buffer[2] = ("secondaryKeyName", secondaryKeyName);
		instance.Info((ELogModule)32, (ELogAuthor)10, "添加组合键按键", (ReadOnlySpan<(string, object)>)buffer);
		CombinationActionMapping?.AddKey(inputCombinationActionBinding, mainKeyName, secondaryKeyName, bindingType);
		InputSettings.Instance.NewInputCombinationActionKey(inputCombinationActionBinding.GetActionName(), mainKeyName, secondaryKeyName);
		return inputCombinationActionBinding;
	}

	public InputCombinationActionBinding TryGetCombinationActionBinding(string actionName)
	{
		InputCombinationActionBinding inputCombinationActionBinding = GetCombinationActionBindingByActionName(actionName);
		if (inputCombinationActionBinding == null)
		{
			bool flag = OriginalCombinationActionNameSet.Contains(actionName);
			bool flag2 = OriginalActionNameSet.Contains(actionName);
			inputCombinationActionBinding = CombinationActionMapping.NewCombinationActionBinding(actionName, 0, flag || !flag2);
			inputCombinationActionBinding.InitializeBindingType(CurrentBindingType);
		}
		return inputCombinationActionBinding;
	}

	public void RemoveCombinationActionKeyMap(string actionName, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		RemoveCombinationActionKeyInternal(actionName, mainKeyName, secondaryKeyName, bindingType);
		if (CombinationActionKeyMap.TryGetValue(actionName, out IList<IList<string>> value) && value != null)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < value.Count; i++)
			{
				IList<string> list2 = value[i];
				if (list2[0] == mainKeyName && list2[1] == secondaryKeyName)
				{
					list.Add(i);
				}
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				int index = list[num];
				value.RemoveAt(index);
			}
			if (value.Count <= 0)
			{
				CombinationActionKeyMap.Remove(actionName);
			}
		}
		else
		{
			CombinationActionKeyMap.Remove(actionName);
		}
		SetCombinationActionKeyMapDirty();
	}

	private void RemoveCombinationActionKeyInternal(string actionName, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("ActionName", combinationActionBindingByActionName.GetActionName());
			buffer[1] = ("RemoveMainKey", mainKeyName);
			buffer[2] = ("RemoveSecondaryKeyName", secondaryKeyName);
			buffer[3] = ("bindingType", bindingType);
			instance.Info((ELogModule)32, (ELogAuthor)10, "删除组合键按键", (ReadOnlySpan<(string, object)>)buffer);
			CombinationActionMapping?.RemoveKey(combinationActionBindingByActionName, mainKeyName, secondaryKeyName, bindingType);
			InputSettings.Instance.RemoveCombinationActionMapping(combinationActionBindingByActionName.GetActionName(), mainKeyName, secondaryKeyName);
		}
	}

	public InputCombinationAxisBinding? AddCombinationAxisKeyMap(string axisName, string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		return AddCombinationAxisKeyMapInternal(axisName, secondaryKeyName, mainKeyName, bindingType);
	}

	private InputCombinationAxisBinding? AddCombinationAxisKeyMapInternal(string axisName, string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(axisName);
		if (combinationAxisBindingByAxisName == null)
		{
			return null;
		}
		if (!combinationAxisBindingByAxisName.TryGetSourceAxisValueByBindingType(secondaryKeyName, bindingType, out var scale))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("AxisName", axisName);
			buffer[1] = ("secondaryKeyName", secondaryKeyName);
			buffer[2] = ("bindingType", bindingType);
			instance.Warn((ELogModule)32, (ELogAuthor)96, "添加组合Axis按键时，副键找不到有效的轴输入值", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("AxisName", axisName);
		buffer2[1] = ("mainKeyName", mainKeyName);
		buffer2[2] = ("secondaryKeyName", secondaryKeyName);
		instance2.Info((ELogModule)32, (ELogAuthor)10, "添加组合键按键", (ReadOnlySpan<(string, object)>)buffer2);
		CombinationAxisMapping?.AddKeyMap(combinationAxisBindingByAxisName, secondaryKeyName, mainKeyName, bindingType);
		InputSettings.Instance.NewInputCombinationAxisKey(axisName, mainKeyName, secondaryKeyName, scale);
		return combinationAxisBindingByAxisName;
	}

	public void RemoveCombinationAxisKeyMap(string axisName, string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		RemoveCombinationAxisKeyInternal(axisName, secondaryKeyName, mainKeyName, bindingType);
	}

	private void RemoveCombinationAxisKeyInternal(string axisName, string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(axisName);
		if (combinationAxisBindingByAxisName != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("AxisName", axisName);
			buffer[1] = ("RemoveMainKey", mainKeyName);
			buffer[2] = ("RemoveSecondaryKeyName", secondaryKeyName);
			instance.Info((ELogModule)32, (ELogAuthor)10, "删除组合键按键", (ReadOnlySpan<(string, object)>)buffer);
			CombinationAxisMapping?.RemoveKeyMap(combinationAxisBindingByAxisName, secondaryKeyName, mainKeyName, bindingType);
			InputSettings.Instance.RemoveCombinationAxisMapping(axisName, mainKeyName, secondaryKeyName);
		}
	}

	private void InitKeySettingActionKey(InputActionBinding actionBinding, KeySetting config)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		string actionName = actionBinding.GetActionName();
		Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(actionName);
		if (!actionMappingConfigByActionName.HasValue)
		{
			return;
		}
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		if (inputControllerType == EInputControllerType.Keyboard || inputControllerType == EInputControllerType.None)
		{
			string[] actionPcKeys = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang).GetActionPcKeys(actionMappingConfigByActionName.Value);
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				actionBinding.SetKeyboardKeysWithoutOriginal(actionPcKeys);
			}
			else
			{
				actionBinding.SetKeyboardKeys(actionPcKeys, bindTypeByExclusiveType);
			}
		}
		if (inputControllerType != EInputControllerType.Gamepad && inputControllerType != EInputControllerType.None)
		{
			return;
		}
		List<string> list = new List<string>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			ActionMapping value = actionMappingConfigByActionName.Value;
			if (num2 >= value.GamepadKeysLength)
			{
				break;
			}
			value = actionMappingConfigByActionName.Value;
			string text = value.GamepadKeys(num);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			num++;
		}
		if (list.Count > 0)
		{
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				actionBinding.SetGamepadKeysWithoutOriginal(list);
			}
			else
			{
				actionBinding.SetGamepadKeys(list, bindTypeByExclusiveType);
			}
		}
	}

	private void InitKeySettingAxisKey(InputAxisBinding axisBinding, KeySetting config)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		string axisName = axisBinding.GetAxisName();
		Nullable axisMappingConfigByAxisName = InputSettingsConfig.Instance.GetAxisMappingConfigByAxisName(axisName);
		if (!axisMappingConfigByAxisName.HasValue)
		{
			return;
		}
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		if (inputControllerType == EInputControllerType.Keyboard || inputControllerType == EInputControllerType.None)
		{
			Dictionary<string, float> axisPcKeys = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang).GetAxisPcKeys(axisMappingConfigByAxisName.Value);
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				axisBinding.SetKeyboardKeysWithoutOriginal(axisPcKeys);
			}
			else
			{
				axisBinding.SetKeyboardKeys(axisPcKeys, bindTypeByExclusiveType);
			}
		}
		if (inputControllerType != EInputControllerType.Gamepad && inputControllerType != EInputControllerType.None)
		{
			return;
		}
		AxisMapping value = axisMappingConfigByAxisName.Value;
		Dictionary<string, float> dictionary = value.GamepadKeys();
		if (dictionary != null)
		{
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				axisBinding.SetGamepadKeysWithoutOriginal(dictionary);
			}
			else
			{
				axisBinding.SetGamepadKeys(dictionary, bindTypeByExclusiveType);
			}
		}
	}

	private void InitCombinationActionKeysWithBindingType(InputCombinationActionBinding combinationActionBinding, EInputBindingType bindingType, Dictionary<string, string> keyNameMap, bool isGamepad)
	{
		if (isGamepad)
		{
			combinationActionBinding.ReplaceGamepadKeyMap(bindingType, keyNameMap);
		}
		else
		{
			combinationActionBinding.ReplaceKeyboardKeyMap(bindingType, keyNameMap);
		}
		SetCombinationActionKeyMapDirty();
	}

	private void InitKeySettingCombinationActionKey(InputCombinationActionBinding combinationActionBinding, KeySetting config)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		string actionName = combinationActionBinding.GetActionName();
		Nullable combinationActionConfigByActionName = InputSettingsConfig.Instance.GetCombinationActionConfigByActionName(actionName);
		if (!combinationActionConfigByActionName.HasValue)
		{
			return;
		}
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		if (inputControllerType == EInputControllerType.Keyboard || inputControllerType == EInputControllerType.None)
		{
			Dictionary<string, string> combinationActionPcKeys = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang).GetCombinationActionPcKeys(combinationActionConfigByActionName.Value);
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
				foreach (EInputBindingType eInputBindingType in inputBindingTypesArray)
				{
					if (eInputBindingType != EInputBindingType.Original)
					{
						InitCombinationActionKeysWithBindingType(combinationActionBinding, eInputBindingType, combinationActionPcKeys, isGamepad: false);
					}
				}
			}
			else
			{
				InitCombinationActionKeysWithBindingType(combinationActionBinding, bindTypeByExclusiveType, combinationActionPcKeys, isGamepad: false);
			}
		}
		if (inputControllerType != EInputControllerType.Gamepad && inputControllerType != EInputControllerType.None)
		{
			return;
		}
		Nullable combinationActionConfigByActionName2 = InputSettingsConfig.Instance.GetCombinationActionConfigByActionName(actionName);
		if (!combinationActionConfigByActionName2.HasValue)
		{
			return;
		}
		CombinationAction value = combinationActionConfigByActionName2.Value;
		Dictionary<string, string> dictionary = value.GamepadKeys();
		if (dictionary == null)
		{
			return;
		}
		if (bindTypeByExclusiveType == EInputBindingType.Original)
		{
			EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
			foreach (EInputBindingType eInputBindingType2 in inputBindingTypesArray)
			{
				if (eInputBindingType2 != EInputBindingType.Original)
				{
					InitCombinationActionKeysWithBindingType(combinationActionBinding, eInputBindingType2, dictionary, isGamepad: true);
				}
			}
		}
		else
		{
			InitCombinationActionKeysWithBindingType(combinationActionBinding, bindTypeByExclusiveType, dictionary, isGamepad: true);
		}
	}

	private void InitCombinationAxisKeysWithBindingType(InputCombinationAxisBinding combinationAxisBinding, EInputBindingType bindingType, Dictionary<string, string> keyNameMap, bool isGamepad)
	{
		if (isGamepad)
		{
			combinationAxisBinding.ReplaceGamepadKeyMap(bindingType, keyNameMap);
		}
		else
		{
			combinationAxisBinding.ReplaceKeyboardKeyMap(bindingType, keyNameMap);
		}
	}

	private void InitKeySettingCombinationAxisKey(InputCombinationAxisBinding combinationAxisBinding, KeySetting config)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		string axisName = combinationAxisBinding.GetAxisName();
		Nullable combinationAxisConfigByAxisName = InputSettingsConfig.Instance.GetCombinationAxisConfigByAxisName(axisName);
		if (!combinationAxisConfigByAxisName.HasValue)
		{
			return;
		}
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		CombinationAxis value;
		if (inputControllerType == EInputControllerType.Keyboard || inputControllerType == EInputControllerType.None)
		{
			value = combinationAxisConfigByAxisName.Value;
			Dictionary<string, string> dictionary = value.PcKeyMap();
			if (dictionary != null)
			{
				if (bindTypeByExclusiveType == EInputBindingType.Original)
				{
					EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
					foreach (EInputBindingType eInputBindingType in inputBindingTypesArray)
					{
						if (eInputBindingType != EInputBindingType.Original)
						{
							InitCombinationAxisKeysWithBindingType(combinationAxisBinding, eInputBindingType, dictionary, isGamepad: false);
						}
					}
				}
				else
				{
					InitCombinationAxisKeysWithBindingType(combinationAxisBinding, bindTypeByExclusiveType, dictionary, isGamepad: false);
				}
			}
		}
		if (inputControllerType != EInputControllerType.Gamepad && inputControllerType != EInputControllerType.None)
		{
			return;
		}
		Nullable combinationAxisConfigByAxisName2 = InputSettingsConfig.Instance.GetCombinationAxisConfigByAxisName(axisName);
		if (!combinationAxisConfigByAxisName2.HasValue)
		{
			return;
		}
		value = combinationAxisConfigByAxisName2.Value;
		Dictionary<string, string> dictionary2 = value.GamepadKeyMap();
		if (dictionary2 == null)
		{
			return;
		}
		if (bindTypeByExclusiveType == EInputBindingType.Original)
		{
			EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
			foreach (EInputBindingType eInputBindingType2 in inputBindingTypesArray)
			{
				if (eInputBindingType2 != EInputBindingType.Original)
				{
					InitCombinationAxisKeysWithBindingType(combinationAxisBinding, eInputBindingType2, dictionary2, isGamepad: true);
				}
			}
		}
		else
		{
			InitCombinationAxisKeysWithBindingType(combinationAxisBinding, bindTypeByExclusiveType, dictionary2, isGamepad: true);
		}
	}

	private void AddActionNameToInputControllerMap(Dictionary<EInputControllerType, HashSet<string>> inputControllerMap, EInputControllerType inputControllerType, string actionName)
	{
		inputControllerMap.TryGetValue(inputControllerType, out HashSet<string> value);
		if (value == null)
		{
			value = new HashSet<string>();
			inputControllerMap.Add(inputControllerType, value);
		}
		value.Add(actionName);
	}

	private void AddInSettingActionName(KeySetting inSettingConfig)
	{
		InSettingActionNameMap.TryGetValue((EKeySettingExclusiveType)inSettingConfig.ExclusiveType, out Dictionary<EInputControllerType, HashSet<string>> value);
		if (value == null)
		{
			value = new Dictionary<EInputControllerType, HashSet<string>>();
			InSettingActionNameMap.Add((EKeySettingExclusiveType)inSettingConfig.ExclusiveType, value);
		}
		if (inSettingConfig.InputControllerType != 0)
		{
			AddActionNameToInputControllerMap(value, (EInputControllerType)inSettingConfig.InputControllerType, inSettingConfig.ActionOrAxisName);
			return;
		}
		AddActionNameToInputControllerMap(value, EInputControllerType.Keyboard, inSettingConfig.ActionOrAxisName);
		AddActionNameToInputControllerMap(value, EInputControllerType.Gamepad, inSettingConfig.ActionOrAxisName);
	}

	private void InitKeySettingKeys()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		InSettingActionNameMap.Clear();
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			string actionOrAxisName = current.ActionOrAxisName;
			if (StringUtils.IsBlank(actionOrAxisName))
			{
				continue;
			}
			if (current.ActionOrAxis == 1)
			{
				InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionOrAxisName);
				if (combinationActionBindingByActionName != null)
				{
					InitKeySettingCombinationActionKey(combinationActionBindingByActionName, current);
				}
				InputActionBinding actionBinding = GetActionBinding(actionOrAxisName);
				if (actionBinding != null)
				{
					InitKeySettingActionKey(actionBinding, current);
				}
				AddInSettingActionName(current);
			}
			else
			{
				InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(actionOrAxisName);
				if (combinationAxisBindingByAxisName != null)
				{
					InitKeySettingCombinationAxisKey(combinationAxisBindingByAxisName, current);
				}
				InputAxisBinding axisBinding = GetAxisBinding(actionOrAxisName);
				if (axisBinding != null)
				{
					InitKeySettingAxisKey(axisBinding, current);
				}
			}
		}
	}

	public IReadOnlyDictionary<string, InputCombinationActionBinding>? GetCombinationActionBindingByKeyName(string mainKeyName, string secondaryKeyName)
	{
		return CombinationActionMapping.GetCombinationActionBindingByKeyName(mainKeyName, secondaryKeyName);
	}

	public InputCombinationActionBinding? GetCombinationActionBindingByActionName(string actionName)
	{
		return CombinationActionMapping.GetCombinationActionBindingByActionName(actionName);
	}

	public IReadOnlyDictionary<string, InputCombinationActionBinding> GetCombinationActionBindingMap()
	{
		return CombinationActionMapping.GetCombinationActionBindingMap();
	}

	public bool IsCombinationActionMainKey(string keyName)
	{
		return CombinationActionMapping.IsMainKey(keyName);
	}

	public bool IsCombinationAction(string mainKeyName, string secondaryKeyName)
	{
		IReadOnlyDictionary<string, InputCombinationActionBinding> combinationActionBindingByKeyName = GetCombinationActionBindingByKeyName(mainKeyName, secondaryKeyName);
		EInputBindingType bindingType = (InputModel.Instance?.GetCurrentInputData())?.KeyBindingType ?? EInputBindingType.Original;
		if (combinationActionBindingByKeyName == null || combinationActionBindingByKeyName.Count <= 0)
		{
			return false;
		}
		foreach (InputCombinationActionBinding value in combinationActionBindingByKeyName.Values)
		{
			if (value.HasKey(mainKeyName, secondaryKeyName, bindingType))
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshCombinationAxisKeys()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ClearCombinationAxisKeyMap();
		IReadOnlyList<CombinationAxis> allCombinationAxisConfig = InputSettingsConfig.Instance.GetAllCombinationAxisConfig();
		if (allCombinationAxisConfig == null)
		{
			return;
		}
		foreach (CombinationAxis item in allCombinationAxisConfig)
		{
			CombinationAxisMapping?.NewCombinationAxisBinding(item);
		}
	}

	private void ClearCombinationAxisKeyMap()
	{
		CombinationAxisMapping?.Clear();
		InputSettings.Instance.ClearCombinationAxisMappings();
	}

	public IReadOnlyList<InputCombinationAxisBinding>? GetCombinationAxisBindingByKeyName(string mainKeyName, string secondaryKeyName)
	{
		return CombinationAxisMapping.GetCombinationAxisBindingByKeyName(mainKeyName, secondaryKeyName);
	}

	public IReadOnlyDictionary<string, List<InputCombinationAxisBinding>>? GetCombinationAxisBindingMapByMainKeyName(string mainKeyName)
	{
		return CombinationAxisMapping.GetCombinationAxisBindingMapByMainKeyName(mainKeyName);
	}

	public InputCombinationAxisBinding? GetCombinationAxisBindingByAxisName(string axisName)
	{
		return CombinationAxisMapping.GetCombinationAxisBindingByAxisName(axisName);
	}

	public IReadOnlyDictionary<string, InputCombinationAxisBinding> GetCombinationAxisBindingMap()
	{
		return CombinationAxisMapping.GetCombinationAxisBindingMap();
	}

	public bool IsCombinationAxisMainKey(string keyName)
	{
		return CombinationAxisMapping.IsMainKey(keyName);
	}

	public bool IsCombinationAxis(string mainKeyName, string secondaryKeyName)
	{
		IReadOnlyList<InputCombinationAxisBinding> combinationAxisBindingByKeyName = GetCombinationAxisBindingByKeyName(mainKeyName, secondaryKeyName);
		if (combinationAxisBindingByKeyName == null || combinationAxisBindingByKeyName.Count <= 0)
		{
			return false;
		}
		return true;
	}

	public bool GetActionKeyDisplayData(InputKeyDisplayData actionKeyDisplayDataRef, string actionName)
	{
		List<string> currentPlatformCustomActionKeyNameList = (Global.PlayerController as TsBasePlayerController).GetCurrentPlatformCustomActionKeyNameList(actionName);
		if (currentPlatformCustomActionKeyNameList != null)
		{
			actionKeyDisplayDataRef.RefreshInput(actionName, currentPlatformCustomActionKeyNameList);
			return true;
		}
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName.GetCurrentPlatformKeyNameMap(dictionary);
			if (dictionary.Count > 0)
			{
				actionKeyDisplayDataRef.RefreshCombinationInput(actionName, dictionary);
				return true;
			}
		}
		InputActionBinding actionBinding = GetActionBinding(actionName);
		if (actionBinding != null)
		{
			IReadOnlyList<string> currentPlatformKeyNameList = actionBinding.GetCurrentPlatformKeyNameList();
			if (currentPlatformKeyNameList.Count > 0)
			{
				actionKeyDisplayDataRef.RefreshInput(actionName, currentPlatformKeyNameList);
				return true;
			}
		}
		return false;
	}

	public bool GetAxisKeyDisplayData(InputKeyDisplayData axisKeyDisplayDataRef, string axisName)
	{
		InputCombinationAxisBinding combinationAxisBindingByAxisName = GetCombinationAxisBindingByAxisName(axisName);
		if (combinationAxisBindingByAxisName != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationAxisBindingByAxisName.GetCurrentPlatformKeyNameMap(dictionary);
			if (dictionary != null && dictionary.Count > 0)
			{
				axisKeyDisplayDataRef.RefreshCombinationInput(axisName, dictionary);
				return true;
			}
		}
		InputAxisBinding axisBinding = GetAxisBinding(axisName);
		if (axisBinding != null)
		{
			IReadOnlyList<string> currentPlatformKeyNameList = axisBinding.GetCurrentPlatformKeyNameList();
			if (currentPlatformKeyNameList.Count > 0)
			{
				axisKeyDisplayDataRef.RefreshInput(axisName, currentPlatformKeyNameList);
				return true;
			}
		}
		return false;
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType)
	{
		CurrentBindingType = bindingType;
		SkillButtonUiModel.Instance.GamepadData?.AddChangeKeyReason(EGamepadChangeKeyReason.SwitchBattleInputData);
		CombinationActionMapping.SwitchKeysByBindingType(bindingType);
		CombinationAxisMapping.SwitchKeysByBindingType(bindingType);
		ActionMapping.SwitchKeysByBindingType(bindingType);
		AxisMapping.SwitchKeysByBindingType(bindingType);
		RebuildCurrentCombinationRuntimeMappings();
		SkillButtonUiModel.Instance.GamepadData?.RemoveChangeKeyReason(EGamepadChangeKeyReason.SwitchBattleInputData);
	}

	public bool IsOriginalCombinationActionName(string actionName, EInputControllerType inputControllerType)
	{
		if (!OriginalCombinationActionNameMap.TryGetValue(inputControllerType, out HashSet<string> value))
		{
			return false;
		}
		return value.Contains(actionName);
	}

	public bool IsNotInSettingsCombinationAction(string actionName, EKeySettingExclusiveType exclusiveType, EInputControllerType inputControllerType)
	{
		if (!IsOriginalCombinationActionName(actionName, inputControllerType))
		{
			return false;
		}
		InSettingActionNameMap.TryGetValue(exclusiveType, out Dictionary<EInputControllerType, HashSet<string>> value);
		if (value == null)
		{
			return true;
		}
		value.TryGetValue(inputControllerType, out var value2);
		if (value2 == null || !value2.Contains(actionName))
		{
			return true;
		}
		return false;
	}

	private void SetCombinationActionKeyMapDirty()
	{
		CombinationActionKeyMapDirty = true;
		StartCheckCombinationActionKeyMapSave();
	}

	private void StartCheckCombinationActionKeyMapSave()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (IsCheckingCombinationActionKeyMapSave())
		{
			return;
		}
		CheckCombinationActionKeyMapSaveTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (SaveCombinationActionKeyMapIfDirty())
			{
				StopCheckCombinationActionKeyMapSave();
			}
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	private void StopCheckCombinationActionKeyMapSave()
	{
		if (CheckCombinationActionKeyMapSaveTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckCombinationActionKeyMapSaveTimerId);
			CheckCombinationActionKeyMapSaveTimerId = null;
		}
	}

	private bool IsCheckingCombinationActionKeyMapSave()
	{
		return CheckCombinationActionKeyMapSaveTimerId != null;
	}

	private bool SaveCombinationActionKeyMapIfDirty()
	{
		if (CombinationActionKeyMapDirty == true)
		{
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.CombineAction, CombinationActionKeyMap);
			CombinationActionKeyMapDirty = false;
			return true;
		}
		return false;
	}

	private static void MarkAppliedKeyboardOverride(Dictionary<string, HashSet<EInputBindingType>> overrideMap, string name, EInputBindingType bindingType)
	{
		if (!overrideMap.TryGetValue(name, out HashSet<EInputBindingType> value))
		{
			value = (overrideMap[name] = new HashSet<EInputBindingType>());
		}
		value.Add(bindingType);
	}

	public void MarkAppliedKeyboardActionOverride(string actionName, EInputBindingType bindingType)
	{
		MarkAppliedKeyboardOverride(AppliedKeyboardActionOverrides, actionName, bindingType);
	}

	public void MarkAppliedKeyboardAxisOverride(string axisName, EInputBindingType bindingType)
	{
		MarkAppliedKeyboardOverride(AppliedKeyboardAxisOverrides, axisName, bindingType);
	}

	public void MarkAppliedKeyboardCombinationActionOverride(string actionName, EInputBindingType bindingType)
	{
		MarkAppliedKeyboardOverride(AppliedKeyboardCombinationActionOverrides, actionName, bindingType);
	}

	public void MarkAppliedKeyboardCombinationAxisOverride(string axisName, EInputBindingType bindingType)
	{
		MarkAppliedKeyboardOverride(AppliedKeyboardCombinationAxisOverrides, axisName, bindingType);
	}

	public void ClearAppliedServerOverrides()
	{
		AppliedKeyboardActionOverrides.Clear();
		AppliedKeyboardAxisOverrides.Clear();
		AppliedKeyboardCombinationActionOverrides.Clear();
		AppliedKeyboardCombinationAxisOverrides.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputSettingsManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputSettingsManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
