using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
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
	[Flags]
	private enum EActionDefaultSource
	{
		None = 0,
		Normal = 1,
		Combination = 2
	}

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

	public EInputBindingType? PendingBindingType;

	private readonly HashSet<string> CombinationChangedActionNames = new HashSet<string>();

	private readonly Stat ActionSwitchKeysStat = Stat.Create("InputSettingsManager.ActionSwitchKeys", "", "");

	private readonly Stat AxisSwitchKeysStat = Stat.Create("InputSettingsManager.AxisSwitchKeys", "", "");

	private readonly Stat CombinationActionSwitchKeysStat = Stat.Create("InputSettingsManager.CombinationActionSwitchKeys", "", "");

	private readonly Stat CombinationAxisSwitchKeysStat = Stat.Create("InputSettingsManager.CombinationAxisSwitchKeys", "", "");

	private readonly HashSet<string> OriginalActionNameSet = new HashSet<string>();

	private readonly HashSet<string> OriginalCombinationActionNameSet = new HashSet<string>();

	private readonly Dictionary<EKeySettingExclusiveType, Dictionary<EInputControllerType, HashSet<string>>> InSettingActionNameMap = new Dictionary<EKeySettingExclusiveType, Dictionary<EInputControllerType, HashSet<string>>>();

	private readonly Dictionary<int, HashSet<int>> LinkedTargets = new Dictionary<int, HashSet<int>>();

	private bool StartupDefaultSnapshotAvailable;

	[StaticVariableRuleIgnore]
	public static bool SwitchKeysOptEnabled;

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardActionOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardAxisOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardCombinationActionOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<string, HashSet<EInputBindingType>> AppliedKeyboardCombinationAxisOverrides = new Dictionary<string, HashSet<EInputBindingType>>();

	private readonly Dictionary<(EInputBindingType BindingType, string ActionName), ActionDefaultKeys> ActionDefaultKeysMap = new Dictionary<(EInputBindingType, string), ActionDefaultKeys>();

	private readonly Dictionary<(string ActionName, EInputBindingType BindingType, EInputControllerType Device), EActionDefaultSource> ActionDefaultSources = new Dictionary<(string, EInputBindingType, EInputControllerType), EActionDefaultSource>();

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
		CollectInputConfiguration();
		CreateInputBindings();
		InitializeInputEnvironment();
		RestoreDefaultInputKeys();
		FinishInputInitialization();
	}

	private void CollectInputConfiguration()
	{
		InitActionDefaultConfig();
		InitKeySettingActionNames();
		InitLinkedTargets();
	}

	private void CreateInputBindings()
	{
		ActionMapping = new InputActionMapping();
		ActionMapping.Initialize();
		AxisMapping = new InputAxisMapping();
		AxisMapping.Initialize();
		CombinationActionMapping = new InputCombinationActionMapping();
		CombinationAxisMapping = new InputCombinationAxisMapping();
		CreateConfiguredCombinationActionBindings();
		CreateConfiguredCombinationAxisBindings();
	}

	private void InitializeInputEnvironment()
	{
		InitDeviceLangChangeDelegate();
		RefreshOriginalCombinationActionNames();
	}

	private void RestoreDefaultInputKeys()
	{
		RestoreAllActionDefaultKeys();
		RestoreAllAxisDefaultKeys();
	}

	private void RestoreAllAxisDefaultKeys()
	{
		RefreshAllAxisKeys();
		RestoreCombinationAxisDefaultKeys();
		RestoreKeySettingAxisKeys();
	}

	private void FinishInputInitialization()
	{
		RebuildCurrentCombinationRuntimeMappings();
		StartupDefaultSnapshotAvailable = true;
		TryFirstSaveKeyMappings();
	}

	internal bool TryConsumeStartupDefaultSnapshot()
	{
		bool startupDefaultSnapshotAvailable = StartupDefaultSnapshotAvailable;
		StartupDefaultSnapshotAvailable = false;
		return startupDefaultSnapshotAvailable;
	}

	internal void MigrateLegacyLocalInputSettings()
	{
		ConvertInputActionSort();
		ConvertPhantomInput();
	}

	public void Clear()
	{
		StartupDefaultSnapshotAvailable = false;
		LinkedTargets.Clear();
		InSettingActionNameMap.Clear();
		ActionDefaultKeysMap.Clear();
		ActionDefaultSources.Clear();
		OriginalActionNameSet.Clear();
		OriginalCombinationActionNameSet.Clear();
		OriginalCombinationActionNameMap.Clear();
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
		if (ActionMapping == null)
		{
			return;
		}
		foreach (var (text2, inputActionBinding2) in ActionMapping.GetActionBindingMap())
		{
			foreach (EInputBindingType key2 in inputActionBinding2.GetCopyKeyNameListToBindingTypeMap().Keys)
			{
				List<string> list = new List<string>();
				inputActionBinding2.GetPcKeyNameListByBindingType(list, key2);
				if (ActionDefaultKeysMap.ContainsKey((key2, text2)) && IsSameDefaultKeyList(list, ReadEffectiveActionDefaults(text2, key2, EInputControllerType.Keyboard, (EKeyboardPrimaryLangId)lastDeviceLang).NormalKeys))
				{
					ReplaceNormalActionDeviceKeys(text2, EInputControllerType.Keyboard, key2, ReadEffectiveActionDefaults(text2, key2, EInputControllerType.Keyboard, (EKeyboardPrimaryLangId)deviceLang).NormalKeys);
					continue;
				}
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					InputKey key = InputSettings.Instance.GetKey(list[i]);
					if (key != null && key.IsKeyboardKey)
					{
						string keyNameByKeyboardLang = GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, list[i]);
						flag |= keyNameByKeyboardLang != list[i];
						list[i] = keyNameByKeyboardLang;
					}
				}
				if (flag)
				{
					ReplaceNormalActionDeviceKeys(text2, EInputControllerType.Keyboard, key2, list);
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
		foreach (KeyValuePair<string, InputCombinationActionBinding> item in CombinationActionMapping.GetCombinationActionBindingMap())
		{
			item.Deconstruct(out var key, out var value);
			string text = key;
			InputCombinationActionBinding inputCombinationActionBinding = value;
			foreach (EInputBindingType key3 in inputCombinationActionBinding.GetCopyKeyMapToBindingTypeMap().Keys)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				inputCombinationActionBinding.GetPcKeyNameMap(dictionary, key3);
				if (ActionDefaultKeysMap.ContainsKey((key3, text)) && IsSameDefaultKeyMap(dictionary, ReadEffectiveActionDefaults(text, key3, EInputControllerType.Keyboard, (EKeyboardPrimaryLangId)lastDeviceLang).CombinationKeys))
				{
					ReplaceCombinationActionDeviceKeyMap(text, EInputControllerType.Keyboard, key3, ReadEffectiveActionDefaults(text, key3, EInputControllerType.Keyboard, (EKeyboardPrimaryLangId)deviceLang).CombinationKeys);
					continue;
				}
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				foreach (KeyValuePair<string, string> item2 in dictionary)
				{
					item2.Deconstruct(out key, out var value2);
					string text2 = key;
					string text3 = value2;
					InputKey key2 = InputSettings.Instance.GetKey(text2);
					if (key2 == null || !key2.IsKeyboardKey)
					{
						key2 = InputSettings.Instance.GetKey(text3);
						if (key2 == null || !key2.IsKeyboardKey)
						{
							dictionary2[text2] = text3;
							continue;
						}
					}
					string keyNameByKeyboardLang = GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, text2);
					string keyNameByKeyboardLang2 = GetKeyNameByKeyboardLang(lastDeviceLang, deviceLang, text3);
					dictionary2[keyNameByKeyboardLang] = keyNameByKeyboardLang2;
				}
				if (!IsSameDefaultKeyMap(dictionary, dictionary2))
				{
					ReplaceCombinationActionDeviceKeyMap(text, EInputControllerType.Keyboard, key3, dictionary2);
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
			CurrentDeviceLang = (EKeyboardPrimaryLangId)deviceLang;
			ChangeCombinationActionPcKeys(deviceLangInternal, deviceLang);
			ChangeActionPcKeys(deviceLangInternal, deviceLang);
			ChangeAxisPcKeys(deviceLangInternal, deviceLang);
			RebuildCurrentCombinationRuntimeMappings();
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
		StartupDefaultSnapshotAvailable = false;
		ResetInputBindingsForDefaultSnapshot();
		RestoreDefaultInputKeys();
		SwitchKeysByBindingType(CurrentBindingType);
	}

	private void ResetInputBindingsForDefaultSnapshot()
	{
		ResetAllActionAndAxisBindingStates();
		ClearCombinationActionKeyMap();
		ClearCombinationAxisKeyMap();
		CreateConfiguredCombinationActionBindings();
		CreateConfiguredCombinationAxisBindings();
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
		StartupDefaultSnapshotAvailable = false;
		ActionMapping?.ClearAllActionKeys();
		AxisMapping?.ClearAllAxisKeys();
		ClearCombinationActionKeyMap();
		ClearCombinationAxisKeyMap();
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, float> dictionary = ReadAxisDefaultKeys(axisMappingConfig, EInputControllerType.Keyboard);
		Dictionary<string, float> dictionary2 = ReadAxisDefaultKeys(axisMappingConfig, EInputControllerType.Gamepad);
		Dictionary<string, float> dictionary3 = new Dictionary<string, float>();
		DictionaryExtension.AddRange<string, float>((IDictionary<string, float>)dictionary3, (IEnumerable<KeyValuePair<string, float>>)dictionary);
		DictionaryExtension.AddRange<string, float>((IDictionary<string, float>)dictionary3, (IEnumerable<KeyValuePair<string, float>>)dictionary2);
		SetAxisKeys(axisName, dictionary3, bindingType);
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
		InputCombinationActionBinding combinationActionBinding = TryGetCombinationActionBinding(actionName);
		ReplaceCombinationActionDeviceKeyMap(combinationActionBinding, inputControllerType, bindingType, keyMap);
	}

	private void ReplaceCombinationActionDeviceKeyMap(InputCombinationActionBinding combinationActionBinding, EInputControllerType inputControllerType, EInputBindingType bindingType, IReadOnlyDictionary<string, string> keyMap)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionName", combinationActionBinding.GetActionName());
		buffer[1] = ("InputControllerType", inputControllerType);
		buffer[2] = ("bindingType", bindingType);
		buffer[3] = ("keyMap", keyMap);
		instance.Info((ELogModule)32, (ELogAuthor)96, "整体替换组合Action按键", (ReadOnlySpan<(string, object)>)buffer);
		if (inputControllerType == EInputControllerType.Gamepad)
		{
			combinationActionBinding.ReplaceGamepadKeyMap(bindingType, keyMap);
		}
		else
		{
			combinationActionBinding.ReplaceKeyboardKeyMap(bindingType, keyMap);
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

	private void InitKeySettingAxisKey(InputAxisBinding axisBinding, KeySetting config)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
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
			Dictionary<string, float> dictionary = ReadAxisDefaultKeys(axisMappingConfigByAxisName.Value, EInputControllerType.Keyboard);
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				axisBinding.SetKeyboardKeysWithoutOriginal(dictionary);
			}
			else
			{
				axisBinding.SetKeyboardKeys(dictionary, bindTypeByExclusiveType);
			}
		}
		if (inputControllerType != EInputControllerType.Gamepad && inputControllerType != EInputControllerType.None)
		{
			return;
		}
		Dictionary<string, float> dictionary2 = ReadAxisDefaultKeys(axisMappingConfigByAxisName.Value, EInputControllerType.Gamepad);
		if (dictionary2 != null)
		{
			if (bindTypeByExclusiveType == EInputBindingType.Original)
			{
				axisBinding.SetGamepadKeysWithoutOriginal(dictionary2);
			}
			else
			{
				axisBinding.SetGamepadKeys(dictionary2, bindTypeByExclusiveType);
			}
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
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		string axisName = combinationAxisBinding.GetAxisName();
		Nullable combinationAxisConfigByAxisName = InputSettingsConfig.Instance.GetCombinationAxisConfigByAxisName(axisName);
		if (!combinationAxisConfigByAxisName.HasValue)
		{
			return;
		}
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		if (inputControllerType == EInputControllerType.Keyboard || inputControllerType == EInputControllerType.None)
		{
			Dictionary<string, string> dictionary = ReadCombinationAxisDefaultKeys(combinationAxisConfigByAxisName.Value, EInputControllerType.Keyboard);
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
		Dictionary<string, string> dictionary2 = ReadCombinationAxisDefaultKeys(combinationAxisConfigByAxisName2.Value, EInputControllerType.Gamepad);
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

	private void InitKeySettingActionNames()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		InSettingActionNameMap.Clear();
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			if (current.ActionOrAxis == 1 && !StringUtils.IsBlank(current.ActionOrAxisName))
			{
				AddInSettingActionName(current);
			}
		}
	}

	private void RestoreKeySettingAxisKeys()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			string actionOrAxisName = current.ActionOrAxisName;
			if (current.ActionOrAxis != 1 && !StringUtils.IsBlank(actionOrAxisName))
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
		ClearCombinationAxisKeyMap();
		CreateConfiguredCombinationAxisBindings();
		RestoreCombinationAxisDefaultKeys();
		RebuildCurrentCombinationAxisRuntimeMappings();
	}

	private void CreateConfiguredCombinationAxisBindings()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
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

	private void RestoreCombinationAxisDefaultKeys()
	{
		foreach (InputCombinationAxisBinding value in CombinationAxisMapping.GetCombinationAxisBindingMap().Values)
		{
			value.RestoreDefaultKeys();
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

	public bool GetActionKeyDisplayData(InputKeyDisplayData actionKeyDisplayDataRef, string actionName, EInputBindingType? bindingType = null)
	{
		List<string> currentPlatformCustomActionKeyNameList = (Global.PlayerController as TsBasePlayerController).GetCurrentPlatformCustomActionKeyNameList(actionName);
		if (currentPlatformCustomActionKeyNameList != null)
		{
			actionKeyDisplayDataRef.RefreshInput(actionName, currentPlatformCustomActionKeyNameList);
			return true;
		}
		if (bindingType.HasValue)
		{
			EInputBindingType valueOrDefault = bindingType.GetValueOrDefault();
			if (valueOrDefault != EInputBindingType.Original && TryGetActionKeyDisplayDataByBindingType(actionKeyDisplayDataRef, actionName, valueOrDefault))
			{
				return true;
			}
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

	private bool TryGetActionKeyDisplayDataByBindingType(InputKeyDisplayData actionKeyDisplayDataRef, string actionName, EInputBindingType bindingType)
	{
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (Info.Instance.IsInKeyBoard())
			{
				combinationActionBindingByActionName.GetPcKeyNameMap(dictionary, bindingType);
			}
			else if (Info.Instance.IsInGamepad())
			{
				combinationActionBindingByActionName.GetGamepadKeyNameMapByBindingType(dictionary, bindingType);
			}
			if (dictionary.Count > 0)
			{
				actionKeyDisplayDataRef.RefreshCombinationInput(actionName, dictionary);
				return true;
			}
		}
		InputActionBinding actionBinding = GetActionBinding(actionName);
		if (actionBinding != null)
		{
			List<string> list = new List<string>();
			if (Info.Instance.IsInKeyBoard())
			{
				actionBinding.GetPcKeyNameListByBindingType(list, bindingType, fallbackToOriginal: true);
			}
			else if (Info.Instance.IsInGamepad())
			{
				actionBinding.GetGamepadKeyNameListByBindingType(list, bindingType, fallbackToOriginal: true);
			}
			if (list.Count > 0)
			{
				actionKeyDisplayDataRef.RefreshInput(actionName, list);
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

	public void SwitchKeysByBindingType(EInputBindingType bindingType, bool isGameplaySwitch = false)
	{
		if (isGameplaySwitch && SwitchKeysOptEnabled && Info.Instance.IsInTouch())
		{
			CurrentBindingType = bindingType;
			PendingBindingType = bindingType;
		}
		else
		{
			SwitchKeysByBindingTypeInternal(bindingType, isGameplaySwitch);
		}
	}

	public void FlushPendingBindingType()
	{
		if (PendingBindingType.HasValue)
		{
			SwitchKeysByBindingTypeInternal(PendingBindingType.Value, isGameplaySwitch: true);
		}
	}

	private void SwitchKeysByBindingTypeInternal(EInputBindingType bindingType, bool isGameplaySwitch)
	{
		bool flag = isGameplaySwitch && SwitchKeysOptEnabled;
		PendingBindingType = null;
		CurrentBindingType = bindingType;
		CombinationChangedActionNames.Clear();
		InputSettings instance = InputSettings.Instance;
		instance.BeginGamepadDeadZoneRestoreBatch();
		bool switchCompleted = false;
		try
		{
			SkillButtonUiModel.Instance.GamepadData?.AddChangeKeyReason(EGamepadChangeKeyReason.SwitchBattleInputData);
			CombinationActionMapping.SwitchKeysByBindingType(bindingType, CombinationChangedActionNames);
			CombinationAxisMapping.SwitchKeysByBindingType(bindingType);
			ActionMapping.SwitchKeysByBindingType(bindingType, flag, CombinationChangedActionNames);
			AxisMapping.SwitchKeysByBindingType(bindingType, flag);
			RebuildCurrentCombinationRuntimeMappings();
			if (flag)
			{
				SkillButtonUiModel.Instance.GamepadData?.ForceRefreshBaseConfigOnRemoveReason();
			}
			SkillButtonUiModel.Instance.GamepadData?.RemoveChangeKeyReason(EGamepadChangeKeyReason.SwitchBattleInputData);
			switchCompleted = true;
		}
		finally
		{
			instance.EndGamepadDeadZoneRestoreBatch(switchCompleted);
		}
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
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType(exclusiveType);
		if (!HasDefaultCombinationAction(actionName, bindTypeByExclusiveType, inputControllerType))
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

	private void InitActionDefaultConfig()
	{
		ActionDefaultKeysMap.Clear();
		ActionDefaultSources.Clear();
		OriginalActionNameSet.Clear();
		OriginalCombinationActionNameSet.Clear();
		CollectNormalActionDefaultSources();
		CollectCombinationActionDefaultSources();
		CollectKeySettingActionDefaultSources();
		IndexActionDefaultOverrides();
	}

	private void CollectNormalActionDefaultSources()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.Instance.GetAllActionMappingConfig();
		if (allActionMappingConfig == null)
		{
			return;
		}
		foreach (ActionMapping item in allActionMappingConfig)
		{
			ActionMapping current = item;
			OriginalActionNameSet.Add(current.ActionName);
			for (int i = 0; i < current.ExclusiveTypeListLength; i++)
			{
				EInputBindingType type = (EInputBindingType)current.ExclusiveTypeList(i);
				AddActionDefaultSource(current.ActionName, type, EInputControllerType.Keyboard, EActionDefaultSource.Normal);
				AddActionDefaultSource(current.ActionName, type, EInputControllerType.Gamepad, EActionDefaultSource.Normal);
			}
		}
	}

	private void CollectCombinationActionDefaultSources()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CombinationAction> allCombinationActionConfig = InputSettingsConfig.Instance.GetAllCombinationActionConfig();
		if (allCombinationActionConfig == null)
		{
			return;
		}
		foreach (CombinationAction item in allCombinationActionConfig)
		{
			CombinationAction current = item;
			OriginalCombinationActionNameSet.Add(current.ActionName);
			for (int i = 0; i < current.ExclusiveTypeListLength; i++)
			{
				EInputBindingType eInputBindingType = (EInputBindingType)current.ExclusiveTypeList(i);
				if (eInputBindingType == EInputBindingType.Original)
				{
					EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
					foreach (EInputBindingType type in inputBindingTypesArray)
					{
						AddActionDefaultSource(current.ActionName, type, EInputControllerType.Keyboard, EActionDefaultSource.Combination);
						AddActionDefaultSource(current.ActionName, type, EInputControllerType.Gamepad, EActionDefaultSource.Combination);
					}
				}
				else
				{
					AddActionDefaultSource(current.ActionName, eInputBindingType, EInputControllerType.Keyboard, EActionDefaultSource.Combination);
					AddActionDefaultSource(current.ActionName, eInputBindingType, EInputControllerType.Gamepad, EActionDefaultSource.Combination);
				}
			}
		}
	}

	private void CollectKeySettingActionDefaultSources()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			if (current.ActionOrAxis == 1 && !string.IsNullOrEmpty(current.ActionOrAxisName))
			{
				AddKeySettingActionDefaultSources(current);
			}
		}
	}

	private void IndexActionDefaultOverrides()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionDefaultKeys> allActionDefaultKeysConfig = InputSettingsConfig.Instance.GetAllActionDefaultKeysConfig();
		if (allActionDefaultKeysConfig == null)
		{
			return;
		}
		foreach (ActionDefaultKeys item in allActionDefaultKeysConfig)
		{
			ActionDefaultKeys current = item;
			EInputBindingType inputType = (EInputBindingType)current.InputType;
			if (Array.IndexOf(InputBindingDefine.inputBindingTypesArray, inputType) < 0 || (!OriginalActionNameSet.Contains(current.ActionName) && !OriginalCombinationActionNameSet.Contains(current.ActionName)))
			{
				Log.Instance.Error((ELogModule)32, (ELogAuthor)96, "Action默认键位的Action或玩法类型不存在", new ReadOnlySpan<(string, object)>(("Id", (object)current.Id)));
			}
			else if (!ActionDefaultSources.ContainsKey((current.ActionName, inputType, EInputControllerType.Keyboard)) && !ActionDefaultSources.ContainsKey((current.ActionName, inputType, EInputControllerType.Gamepad)))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Id", current.Id);
				buffer[1] = ("ActionName", current.ActionName);
				buffer[2] = ("InputType", inputType);
				instance.Error((ELogModule)32, (ELogAuthor)96, "Action默认键位没有可覆盖的Action和玩法来源", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!OriginalActionNameSet.Contains(current.ActionName) && (current.PcKeysLength > 0 || current.FrancePcKeysLength > 0 || current.ThaiPcKeysLength > 0 || current.GamepadKeysLength > 0))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Id", current.Id);
				buffer2[1] = ("ActionName", current.ActionName);
				instance2.Error((ELogModule)32, (ELogAuthor)96, "Action默认普通键缺少ActionMapping配置", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else if (!OriginalCombinationActionNameSet.Contains(current.ActionName) && (current.CombinationPcKeysLength > 0 || current.CombinationFrancePcKeysLength > 0 || current.CombinationThaiPcKeysLength > 0 || current.CombinationGamepadKeysLength > 0))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Id", current.Id);
				buffer3[1] = ("ActionName", current.ActionName);
				instance3.Error((ELogModule)32, (ELogAuthor)96, "Action默认组合键缺少CombinationAction配置", (ReadOnlySpan<(string, object)>)buffer3);
			}
			else if (!ActionDefaultKeysMap.TryAdd((inputType, current.ActionName), current))
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
				buffer4[0] = ("Id", current.Id);
				buffer4[1] = ("ActionName", current.ActionName);
				buffer4[2] = ("InputType", inputType);
				instance4.Error((ELogModule)32, (ELogAuthor)96, "Action默认键位配置身份重复", (ReadOnlySpan<(string, object)>)buffer4);
			}
		}
	}

	private void AddActionDefaultSource(string actionName, EInputBindingType type, EInputControllerType device, EActionDefaultSource source)
	{
		(string, EInputBindingType, EInputControllerType) key = (actionName, type, device);
		EActionDefaultSource valueOrDefault = ActionDefaultSources.GetValueOrDefault(key, EActionDefaultSource.None);
		ActionDefaultSources[key] = valueOrDefault | source;
	}

	private void AddKeySettingActionDefaultSources(KeySetting config)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		string actionOrAxisName = config.ActionOrAxisName;
		EInputBindingType bindTypeByExclusiveType = GetBindTypeByExclusiveType((EKeySettingExclusiveType)config.ExclusiveType);
		EInputControllerType inputControllerType = (EInputControllerType)config.InputControllerType;
		bool flag = OriginalActionNameSet.Contains(actionOrAxisName);
		bool flag2 = OriginalCombinationActionNameSet.Contains(actionOrAxisName);
		EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
		foreach (EInputBindingType eInputBindingType in inputBindingTypesArray)
		{
			if ((bindTypeByExclusiveType == EInputBindingType.Original) ? (eInputBindingType == EInputBindingType.Original) : (eInputBindingType != bindTypeByExclusiveType))
			{
				continue;
			}
			if ((uint)inputControllerType <= 1u)
			{
				if (flag)
				{
					AddActionDefaultSource(actionOrAxisName, eInputBindingType, EInputControllerType.Keyboard, EActionDefaultSource.Normal);
				}
				if (flag2)
				{
					AddActionDefaultSource(actionOrAxisName, eInputBindingType, EInputControllerType.Keyboard, EActionDefaultSource.Combination);
				}
			}
			if ((inputControllerType != EInputControllerType.None && inputControllerType != EInputControllerType.Gamepad) || 1 == 0)
			{
				continue;
			}
			if (flag)
			{
				Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(actionOrAxisName);
				bool flag3 = false;
				int num = 0;
				while (true)
				{
					int num2 = num;
					ActionMapping value = actionMappingConfigByActionName.Value;
					if (num2 >= value.GamepadKeysLength)
					{
						break;
					}
					bool flag4 = flag3;
					value = actionMappingConfigByActionName.Value;
					flag3 = flag4 | !string.IsNullOrEmpty(value.GamepadKeys(num));
					num++;
				}
				(string, EInputBindingType, EInputControllerType) key = (actionOrAxisName, eInputBindingType, EInputControllerType.Keyboard);
				(string, EInputBindingType, EInputControllerType) key2 = (actionOrAxisName, eInputBindingType, EInputControllerType.Gamepad);
				EActionDefaultSource valueOrDefault = ActionDefaultSources.GetValueOrDefault(key, EActionDefaultSource.None);
				EActionDefaultSource valueOrDefault2 = ActionDefaultSources.GetValueOrDefault(key2, EActionDefaultSource.None);
				bool flag5 = ((valueOrDefault | valueOrDefault2) & EActionDefaultSource.Normal) != 0;
				if (flag3 && ((bindTypeByExclusiveType != EInputBindingType.Original) | flag5))
				{
					AddActionDefaultSource(actionOrAxisName, eInputBindingType, EInputControllerType.Gamepad, EActionDefaultSource.Normal);
				}
			}
			if (flag2)
			{
				AddActionDefaultSource(actionOrAxisName, eInputBindingType, EInputControllerType.Gamepad, EActionDefaultSource.Combination);
			}
		}
	}

	private void RefreshOriginalCombinationActionNames()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		OriginalCombinationActionNameMap.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		OriginalCombinationActionNameMap[EInputControllerType.Keyboard] = hashSet;
		OriginalCombinationActionNameMap[EInputControllerType.Gamepad] = hashSet2;
		IReadOnlyList<CombinationAction> allCombinationActionConfig = InputSettingsConfig.Instance.GetAllCombinationActionConfig();
		if (allCombinationActionConfig == null)
		{
			return;
		}
		LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang);
		foreach (CombinationAction item in allCombinationActionConfig)
		{
			CombinationAction current = item;
			if (keyTrans.GetCombinationActionPcKeys(current).Count > 0)
			{
				hashSet.Add(current.ActionName);
			}
			if (current.GamepadKeysLength > 0)
			{
				hashSet2.Add(current.ActionName);
			}
		}
	}

	private void CreateConfiguredCombinationActionBindings()
	{
		foreach (string item in OriginalCombinationActionNameSet)
		{
			TryGetCombinationActionBinding(item);
		}
	}

	private void RestoreAllActionDefaultKeys()
	{
		RestoreOverriddenActionDefaultKeys();
		RestoreOriginalActionDefaultKeys();
	}

	private void RestoreOverriddenActionDefaultKeys()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActionDefaultKeys value in ActionDefaultKeysMap.Values)
		{
			ActionDefaultKeys current = value;
			EInputBindingType inputType = (EInputBindingType)current.InputType;
			RestoreActionDefaultKeys(current.ActionName, inputType, EInputControllerType.Keyboard);
			RestoreActionDefaultKeys(current.ActionName, inputType, EInputControllerType.Gamepad);
		}
	}

	private void RestoreOriginalActionDefaultKeys()
	{
		foreach (var (text, eInputBindingType, device) in ActionDefaultSources.Keys)
		{
			if (!ActionDefaultKeysMap.ContainsKey((eInputBindingType, text)))
			{
				RestoreActionDefaultKeys(text, eInputBindingType, device);
			}
		}
	}

	internal (List<string> NormalKeys, Dictionary<string, string> CombinationKeys) ReadEffectiveActionDefaults(string actionName, EInputBindingType type, EInputControllerType device, EKeyboardPrimaryLangId lang)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		if (ActionDefaultKeysMap.TryGetValue((type, actionName), out var value))
		{
			if (device == EInputControllerType.Gamepad)
			{
				List<string> item = ReadDefaultKeyList(value.GamepadKeysLength, (Func<int, string>)((ActionDefaultKeys)(object)value).GamepadKeys);
				Dictionary<string, string> item2 = ReadDefaultKeyMap(value.CombinationGamepadKeysLength, (Func<int, Nullable>)((ActionDefaultKeys)(object)value).CombinationGamepadKeys);
				return (NormalKeys: item, CombinationKeys: item2);
			}
			if (lang == EKeyboardPrimaryLangId.French)
			{
				List<string> item3 = ReadDefaultKeyList(value.FrancePcKeysLength, (Func<int, string>)((ActionDefaultKeys)(object)value).FrancePcKeys);
				Dictionary<string, string> item4 = ReadDefaultKeyMap(value.CombinationFrancePcKeysLength, (Func<int, Nullable>)((ActionDefaultKeys)(object)value).CombinationFrancePcKeys);
				return (NormalKeys: item3, CombinationKeys: item4);
			}
			if (lang == EKeyboardPrimaryLangId.Thai)
			{
				List<string> item5 = ReadDefaultKeyList(value.ThaiPcKeysLength, (Func<int, string>)((ActionDefaultKeys)(object)value).ThaiPcKeys);
				Dictionary<string, string> item6 = ReadDefaultKeyMap(value.CombinationThaiPcKeysLength, (Func<int, Nullable>)((ActionDefaultKeys)(object)value).CombinationThaiPcKeys);
				return (NormalKeys: item5, CombinationKeys: item6);
			}
			List<string> item7 = ReadDefaultKeyList(value.PcKeysLength, (Func<int, string>)((ActionDefaultKeys)(object)value).PcKeys);
			Dictionary<string, string> item8 = ReadDefaultKeyMap(value.CombinationPcKeysLength, (Func<int, Nullable>)((ActionDefaultKeys)(object)value).CombinationPcKeys);
			return (NormalKeys: item7, CombinationKeys: item8);
		}
		List<string> item9 = new List<string>();
		Dictionary<string, string> item10 = new Dictionary<string, string>();
		(string, EInputBindingType, EInputControllerType) key = (actionName, type, device);
		(string, EInputBindingType, EInputControllerType) key2 = (actionName, EInputBindingType.Original, device);
		EActionDefaultSource num = ActionDefaultSources.GetValueOrDefault(key, EActionDefaultSource.None) | ActionDefaultSources.GetValueOrDefault(key2, EActionDefaultSource.None);
		LanguageKeyTransBase keyTrans = LanguageKeyTransUtils.GetKeyTrans(lang);
		if ((num & EActionDefaultSource.Normal) != 0)
		{
			Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(actionName);
			if (actionMappingConfigByActionName.HasValue)
			{
				ActionMapping valueOrDefault = actionMappingConfigByActionName.GetValueOrDefault();
				item9 = ((device == EInputControllerType.Gamepad) ? ReadDefaultKeyList(valueOrDefault.GamepadKeysLength, (Func<int, string>)((ActionMapping)(object)valueOrDefault).GamepadKeys) : new List<string>(keyTrans.GetActionPcKeys(valueOrDefault)));
			}
		}
		if ((num & EActionDefaultSource.Combination) != 0)
		{
			Nullable combinationActionConfigByActionName = InputSettingsConfig.Instance.GetCombinationActionConfigByActionName(actionName);
			if (combinationActionConfigByActionName.HasValue)
			{
				CombinationAction valueOrDefault2 = combinationActionConfigByActionName.GetValueOrDefault();
				item10 = ((device == EInputControllerType.Gamepad) ? valueOrDefault2.GamepadKeys() : keyTrans.GetCombinationActionPcKeys(valueOrDefault2));
			}
		}
		return (NormalKeys: item9, CombinationKeys: item10);
	}

	private static List<string> ReadDefaultKeyList(int count, Func<int, string> getKey)
	{
		List<string> list = new List<string>(count);
		for (int i = 0; i < count; i++)
		{
			string text = getKey(i);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	private static Dictionary<string, string> ReadDefaultKeyMap(int count, Func<int, Nullable> getPair)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>(count);
		for (int i = 0; i < count; i++)
		{
			DicStringString value = getPair(i).Value;
			dictionary.Add(value.Key, value.Value);
		}
		return dictionary;
	}

	public void RebuildActionDefaultBinding(string actionName, EInputBindingType type, EInputControllerType device)
	{
		if (HasDefaultCombinationAction(actionName, type, device))
		{
			TryGetCombinationActionBinding(actionName);
		}
		RestoreActionDefaultKeys(actionName, type, device);
	}

	private void RestoreActionDefaultKeys(string actionName, EInputBindingType type, EInputControllerType device)
	{
		(List<string>, Dictionary<string, string>) tuple = ReadEffectiveActionDefaults(actionName, type, device, CurrentDeviceLang);
		InputCombinationActionBinding combinationActionBindingByActionName = GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName != null)
		{
			ReplaceCombinationActionDeviceKeyMap(combinationActionBindingByActionName, device, type, tuple.Item2);
		}
		ReplaceNormalActionDeviceKeys(actionName, device, type, tuple.Item1);
	}

	private void ReplaceNormalActionDeviceKeys(string actionName, EInputControllerType device, EInputBindingType type, IReadOnlyList<string> keys)
	{
		InputActionBinding actionBinding = GetActionBinding(actionName);
		if (actionBinding != null)
		{
			List<string> list = new List<string>();
			if (device == EInputControllerType.Gamepad)
			{
				actionBinding.GetPcKeyNameListByBindingType(list, type, fallbackToOriginal: true);
				actionBinding.SetDeviceKeys(list, keys, type);
			}
			else
			{
				actionBinding.GetGamepadKeyNameListByBindingType(list, type, fallbackToOriginal: true);
				actionBinding.SetDeviceKeys(keys, list, type);
			}
		}
	}

	private bool HasDefaultCombinationAction(string actionName, EInputBindingType type, EInputControllerType device)
	{
		return ReadEffectiveActionDefaults(actionName, type, device, CurrentDeviceLang).CombinationKeys.Count > 0;
	}

	internal Dictionary<string, float> ReadAxisDefaultKeys(AxisMapping config, EInputControllerType device)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (device == EInputControllerType.Gamepad)
		{
			return config.GamepadKeys();
		}
		if (CheckUseFrenchKeyboard)
		{
			return config.FrancePcKeys();
		}
		return LanguageKeyTransUtils.GetKeyTrans(CurrentDeviceLang).GetAxisPcKeys(config);
	}

	internal static Dictionary<string, string> ReadCombinationAxisDefaultKeys(CombinationAxis config, EInputControllerType device)
	{
		if (device != EInputControllerType.Gamepad)
		{
			return config.PcKeyMap();
		}
		return config.GamepadKeyMap();
	}

	internal static bool IsSameDefaultKeyList(IReadOnlyList<string> keys, IReadOnlyList<string> defaults)
	{
		if (keys.Count == defaults.Count)
		{
			return new HashSet<string>(keys).SetEquals(defaults);
		}
		return false;
	}

	internal static bool IsSameDefaultKeyMap(IReadOnlyDictionary<string, string> keys, IReadOnlyDictionary<string, string> defaults)
	{
		if (keys.Count != defaults.Count)
		{
			return false;
		}
		foreach (var (key, text3) in keys)
		{
			if (!defaults.TryGetValue(key, out string value) || text3 != value)
			{
				return false;
			}
		}
		return true;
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
		SwitchKeysOptEnabled = true;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
