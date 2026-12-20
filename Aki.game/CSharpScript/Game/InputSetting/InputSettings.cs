using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputSettings : Singleton
{
	private sealed class NativeActionChange : IDisposable
	{
		private readonly InputSettings Owner;

		private readonly UInputSettings Settings;

		private readonly FName ActionName;

		private readonly bool TraceDetails;

		private TArray<FInputActionKeyMapping>? OldRemoval;

		private TArray<FInputActionKeyMapping>? TargetRemoval;

		private TArray<FInputActionKeyMapping>? Added;

		private bool OriginalPath;

		private bool Finished;

		private bool NativeCallStarted;

		internal NativeActionChange(InputSettings owner, UInputSettings settings, FName actionName, bool traceDetails)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			Owner = owner;
			Settings = settings;
			ActionName = actionName;
			TraceDetails = traceDetails;
		}

		internal bool CollectOldRemoval(TArray<FInputActionKeyMapping> mappings)
		{
			if (OriginalPath)
			{
				return false;
			}
			if (OldRemoval != null || TargetRemoval != null || Added != null)
			{
				UseOriginalPath();
				return false;
			}
			OldRemoval = mappings;
			return true;
		}

		internal bool CollectTargetRemoval(TArray<FInputActionKeyMapping> mappings)
		{
			if (OriginalPath)
			{
				return false;
			}
			if (TargetRemoval != null || Added != null)
			{
				UseOriginalPath();
				return false;
			}
			TargetRemoval = mappings;
			return true;
		}

		internal bool CollectAdd(TArray<FInputActionKeyMapping> mappings)
		{
			if (OriginalPath)
			{
				return false;
			}
			if (Added != null)
			{
				UseOriginalPath();
				return false;
			}
			Added = mappings;
			return true;
		}

		internal void Complete()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			if (OriginalPath)
			{
				Finished = true;
				return;
			}
			TArray<FInputActionKeyMapping> val = OldRemoval ?? new TArray<FInputActionKeyMapping>();
			TArray<FInputActionKeyMapping> val2 = TargetRemoval ?? new TArray<FInputActionKeyMapping>();
			TArray<FInputActionKeyMapping>? obj = Added ?? new TArray<FInputActionKeyMapping>();
			nint nativePtr = ((UnrealObject)Settings).NativePtr;
			nint nativePtr2 = ((UnrealObject)val).NativePtr;
			nint nativePtr3 = ((UnrealObject)val2).NativePtr;
			nint nativePtr4 = ((UnrealObject)obj).NativePtr;
			NativeCallStarted = true;
			bool flag = ApplyNativeActionMappingChange_Internal(nativePtr, ActionName, nativePtr2, nativePtr3, nativePtr4, TraceDetails);
			NativeCallStarted = false;
			if (!flag)
			{
				UseOriginalPath();
			}
			Finished = true;
			GC.KeepAlive(val);
			GC.KeepAlive(val2);
			GC.KeepAlive(obj);
			GC.KeepAlive(Settings);
		}

		internal void UseOriginalPath()
		{
			if (!OriginalPath)
			{
				OriginalPath = true;
				TArray<FInputActionKeyMapping> oldRemoval = OldRemoval;
				OldRemoval = null;
				if (oldRemoval != null)
				{
					Settings.RemoveActionMappings(ref oldRemoval, true);
				}
				TArray<FInputActionKeyMapping> targetRemoval = TargetRemoval;
				TargetRemoval = null;
				if (targetRemoval != null)
				{
					Settings.RemoveActionMappings(ref targetRemoval, true);
				}
				TArray<FInputActionKeyMapping> added = Added;
				Added = null;
				if (added != null)
				{
					Settings.AddActionMappings(ref added, true);
				}
			}
		}

		public void Dispose()
		{
			try
			{
				if (!Finished && !NativeCallStarted)
				{
					try
					{
						UseOriginalPath();
						return;
					}
					catch (Exception ex)
					{
						Log.Instance.ErrorWithStack((ELogModule)32, (ELogAuthor)10, "输入切换失败后的原映射提交异常", ex, default(ReadOnlySpan<(string, object)>));
						return;
					}
				}
				if (!Finished)
				{
					SetNativeActionMutationEnabled(enabled: false);
				}
			}
			finally
			{
				if (Owner.PendingNativeActionChange == this)
				{
					Owner.PendingNativeActionChange = null;
				}
			}
		}
	}

	private UInputSettings? InputSettingsInstance;

	private readonly Dictionary<string, InputKey> InputKeyMap = new Dictionary<string, InputKey>();

	private readonly Dictionary<string, Dictionary<EInputBindingType, Dictionary<string, InputActionKey>>> InputActionKeyMappings = new Dictionary<string, Dictionary<EInputBindingType, Dictionary<string, InputActionKey>>>();

	private readonly Dictionary<string, Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>> InputAxisKeyMappings = new Dictionary<string, Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>>();

	private readonly Dictionary<string, Dictionary<string, List<InputCombinationActionKey>>> InputCombinationActionKeyMappings = new Dictionary<string, Dictionary<string, List<InputCombinationActionKey>>>();

	private readonly Dictionary<string, Dictionary<string, IList<InputCombinationAxisKey>>> InputCombinationAxisKeyMappings = new Dictionary<string, Dictionary<string, IList<InputCombinationAxisKey>>>();

	private readonly List<InputActionKey> InputActionKeyPool = new List<InputActionKey>();

	private readonly List<InputAxisKey> InputAxisKeyPool = new List<InputAxisKey>();

	private int GamepadDeadZoneRestoreBatchDepth;

	private bool GamepadDeadZoneRestoreRequested;

	private readonly Stat? GamepadDeadZoneRestoreStat = Stat.Create("InputSettings.ReApplyGamepadDeadZone", "", "");

	[StaticVariableRuleIgnore]
	private static bool NativeActionMutationEnabled;

	[StaticVariableRuleIgnore]
	private static bool NativeActionMutationTrace;

	[StaticVariableRuleIgnore]
	private static bool? NativeActionMutationBridgeAvailable;

	private NativeActionChange? PendingNativeActionChange;

	private static InputSettings? _instance;

	public static InputSettings Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputSettings();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private InputActionKey PopInputActionKey(string actionName, bool bShift, bool bCtrl, bool bAlt, bool bCmd, string keyName)
	{
		InputActionKey inputActionKey = null;
		if (InputActionKeyPool.Count > 0)
		{
			int index = InputActionKeyPool.Count - 1;
			inputActionKey = InputActionKeyPool[index];
			InputActionKeyPool.RemoveAt(index);
		}
		if (inputActionKey != null)
		{
			InputActionKey.Refresh(inputActionKey, actionName, bShift, bCtrl, bAlt, bCmd, keyName);
		}
		else
		{
			inputActionKey = InputActionKey.New(actionName, bShift, bCtrl, bAlt, bCmd, keyName);
		}
		return inputActionKey;
	}

	private void RecycleInputActionKey(InputActionKey inputActionKey)
	{
		InputActionKeyPool.Add(inputActionKey);
	}

	private InputAxisKey PopInputAxisKey(string axisName, float scale, string keyName)
	{
		InputAxisKey inputAxisKey = null;
		if (InputAxisKeyPool.Count > 0)
		{
			int index = InputAxisKeyPool.Count - 1;
			inputAxisKey = InputAxisKeyPool[index];
			InputAxisKeyPool.RemoveAt(index);
		}
		if (inputAxisKey != null)
		{
			InputAxisKey.Refresh(inputAxisKey, axisName, scale, keyName);
		}
		else
		{
			inputAxisKey = InputAxisKey.New(axisName, scale, keyName);
		}
		return inputAxisKey;
	}

	private void RecycleInputAxisKey(InputAxisKey inputAxisKey)
	{
		InputAxisKeyPool.Add(inputAxisKey);
	}

	public void Initialize()
	{
		LanguageKeyTransUtils.Initialize();
		InputSettingsInstance = UInputSettings.GetInputSettings();
		Refresh();
	}

	public void Clear()
	{
		InputSettingsInstance = null;
		InputActionKeyMappings.Clear();
		InputAxisKeyMappings.Clear();
		InputCombinationActionKeyMappings.Clear();
		InputCombinationAxisKeyMappings.Clear();
		ClearKey();
	}

	private void ReApplyGamepadDeadZone()
	{
		if (GamepadDeadZoneRestoreBatchDepth > 0)
		{
			GamepadDeadZoneRestoreRequested = true;
			return;
		}
		try
		{
			ReApplyIfValid(EFunction.GamepadLeftStickDeadZone);
			ReApplyIfValid(EFunction.GamepadRightStickDeadZone);
			ReApplyIfValid(EFunction.GamepadLeftTriggerDeadZone);
			ReApplyIfValid(EFunction.GamepadRightTriggerDeadZone);
		}
		finally
		{
		}
	}

	private void ReApplyIfValid(EFunction id)
	{
		if (GameSettingsManager.Instance.IsValid(id, allowRebuild: false))
		{
			GameSettingsManager.Instance.ReApplyForInputMapping(id, EGameSettingsApplyReason.AnyTime);
		}
	}

	public void Refresh()
	{
		RefreshActionKeyMappings();
		RefreshAxisKeyMappings();
		RefreshCombinationAxis();
	}

	private void RefreshActionKeyMappings()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> actionNames = GetActionNames();
		for (int i = 0; i < actionNames.Num(); i++)
		{
			FName val = actionNames.Get(i);
			TArray<FInputActionKeyMapping> val2 = new TArray<FInputActionKeyMapping>();
			InputSettingsInstance.GetActionMappingByName(val, ref val2);
			TArray<FInputActionKeyMapping> val3 = val2;
			string key = ((object)val/*cast due to constrained. prefix*/).ToString();
			if (!InputActionKeyMappings.TryGetValue(key, out Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> value) || value == null)
			{
				value = new Dictionary<EInputBindingType, Dictionary<string, InputActionKey>>();
				InputActionKeyMappings[key] = value;
			}
			for (int j = 0; j < val3.Num(); j++)
			{
				FInputActionKeyMapping val4 = val3.Get(j);
				string text = ((object)val4.Key.KeyName/*cast due to constrained. prefix*/).ToString();
				TryAddKey(text);
				EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
				foreach (EInputBindingType key2 in inputBindingTypesArray)
				{
					if (!value.TryGetValue(key2, out var value2) || value2 == null)
					{
						value2 = (value[key2] = new Dictionary<string, InputActionKey>());
					}
					value2.TryGetValue(text, out var value3);
					if (value3 == null || !value3.IsEqual(val4))
					{
						InputActionKey inputActionKey = InputActionKey.NewByInputActionKeyMapping(val4);
						if (inputActionKey != null)
						{
							value2[text] = inputActionKey;
						}
					}
				}
			}
			val3.Empty(true);
		}
	}

	private void RefreshAxisKeyMappings()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> axisNames = GetAxisNames();
		for (int i = 0; i < axisNames.Num(); i++)
		{
			FName val = axisNames.Get(i);
			TArray<FInputAxisKeyMapping> val2 = new TArray<FInputAxisKeyMapping>();
			InputSettingsInstance.GetAxisMappingByName(val, ref val2);
			TArray<FInputAxisKeyMapping> val3 = val2;
			string key = ((object)val/*cast due to constrained. prefix*/).ToString();
			if (!InputAxisKeyMappings.TryGetValue(key, out Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> value) || value == null)
			{
				value = new Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>();
				InputAxisKeyMappings[key] = value;
			}
			for (int j = 0; j < val3.Num(); j++)
			{
				FInputAxisKeyMapping val4 = val3.Get(j);
				string text = ((object)val4.Key.KeyName/*cast due to constrained. prefix*/).ToString();
				TryAddKey(text);
				EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
				foreach (EInputBindingType key2 in inputBindingTypesArray)
				{
					if (!value.TryGetValue(key2, out var value2) || value2 == null)
					{
						value2 = (value[key2] = new Dictionary<string, InputAxisKey>());
					}
					value2.TryGetValue(text, out var value3);
					if (value3 == null || !value3.IsEqual(val4))
					{
						InputAxisKey value4 = InputAxisKey.NewByInputAxisKeyMapping(val4);
						value2[text] = value4;
					}
				}
			}
			val3.Empty(true);
		}
	}

	public void RemoveCombinationActionMapping(string actionName, string mainKeyName, string secondaryKeyName)
	{
		if (!InputCombinationActionKeyMappings.TryGetValue(actionName, out Dictionary<string, List<InputCombinationActionKey>> value) || value == null || !value.TryGetValue(mainKeyName, out var value2) || value2 == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2[i].GetSecondaryKey()?.GetKeyName() == secondaryKeyName)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			value2.RemoveAt(num);
		}
		if (value2.Count <= 0)
		{
			value.Remove(mainKeyName);
		}
	}

	public void NewInputCombinationActionKey(string actionName, string mainKeyName, string secondaryKeyName)
	{
		TryAddKey(mainKeyName);
		TryAddKey(secondaryKeyName);
		InputCombinationActionKey item = InputCombinationActionKey.New(actionName, mainKeyName, secondaryKeyName);
		if (InputCombinationActionKeyMappings.TryGetValue(actionName, out Dictionary<string, List<InputCombinationActionKey>> value) && value != null)
		{
			if (value.TryGetValue(mainKeyName, out var value2) && value2 != null)
			{
				value2.Add(item);
				return;
			}
			value[mainKeyName] = new List<InputCombinationActionKey> { item };
		}
		else
		{
			Dictionary<string, List<InputCombinationActionKey>> dictionary = new Dictionary<string, List<InputCombinationActionKey>>();
			dictionary[mainKeyName] = new List<InputCombinationActionKey> { item };
			InputCombinationActionKeyMappings[actionName] = dictionary;
		}
	}

	private void RefreshCombinationAxis()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		InputCombinationAxisKeyMappings.Clear();
		IReadOnlyList<CombinationAxis> allCombinationAxisConfig = InputSettingsConfig.Instance.GetAllCombinationAxisConfig();
		if (allCombinationAxisConfig == null)
		{
			return;
		}
		foreach (CombinationAxis item in allCombinationAxisConfig)
		{
			CombinationAxis current = item;
			string axisName = current.AxisName;
			DicStringString value;
			for (int i = 0; i < current.PcKeyMapLength; i++)
			{
				Nullable val = current.PcKeyMap(i);
				value = val.Value;
				string key = value.Key;
				value = val.Value;
				string value2 = value.Value;
				NewCombinationAxisKey(axisName, value2, key, current.GetSecondaryKeyScaleMap(key).GetValueOrDefault());
			}
			for (int j = 0; j < current.GamepadKeyMapLength; j++)
			{
				Nullable val2 = current.GamepadKeyMap(j);
				value = val2.Value;
				string key2 = value.Key;
				value = val2.Value;
				string value3 = value.Value;
				NewCombinationAxisKey(axisName, value3, key2, current.GetSecondaryKeyScaleMap(key2).GetValueOrDefault());
			}
		}
	}

	public void ClearCombinationActionMappings()
	{
		InputCombinationActionKeyMappings.Clear();
	}

	public void ClearCombinationAxisMappings()
	{
		InputCombinationAxisKeyMappings.Clear();
	}

	public void NewInputCombinationAxisKey(string axisName, string mainKeyName, string secondaryKeyName, float scale)
	{
		NewCombinationAxisKey(axisName, mainKeyName, secondaryKeyName, scale);
	}

	[Conditional("DEBUG")]
	public void RefreshDebugKey()
	{
	}

	public void RemoveCombinationAxisMapping(string axisName, string mainKeyName, string secondaryKeyName)
	{
		if (!InputCombinationAxisKeyMappings.TryGetValue(axisName, out Dictionary<string, IList<InputCombinationAxisKey>> value) || value == null || !value.TryGetValue(mainKeyName, out var value2) || value2 == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2[i].GetSecondaryKey()?.GetKeyName() == secondaryKeyName)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			value2.RemoveAt(num);
		}
		if (value2.Count <= 0)
		{
			value.Remove(mainKeyName);
		}
	}

	private void NewCombinationAxisKey(string axisName, string mainKeyName, string secondaryKeyName, float scale)
	{
		TryAddKey(mainKeyName);
		TryAddKey(secondaryKeyName);
		if (!InputCombinationAxisKeyMappings.TryGetValue(axisName, out Dictionary<string, IList<InputCombinationAxisKey>> value) || value == null)
		{
			value = new Dictionary<string, IList<InputCombinationAxisKey>>();
			InputCombinationAxisKeyMappings[axisName] = value;
		}
		if (!value.TryGetValue(mainKeyName, out var value2) || value2 == null)
		{
			value2 = (value[mainKeyName] = new List<InputCombinationAxisKey>());
		}
		InputCombinationAxisKey item = InputCombinationAxisKey.New(axisName, mainKeyName, secondaryKeyName, scale);
		value2.Add(item);
	}

	public void SaveKeyMappings()
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance != null)
		{
			inputSettingsInstance.SaveKeyMappingsNotSort();
		}
	}

	private void TryAddKey(string keyName)
	{
		if (!InputKeyMap.ContainsKey(keyName))
		{
			AddKey(keyName);
		}
	}

	private void AddKey(string keyName)
	{
		InputKey value = new InputKey(keyName);
		InputKeyMap[keyName] = value;
	}

	private void ClearKey()
	{
		InputKeyMap.Clear();
	}

	public InputKey? GetKey(EKey key)
	{
		return GetKey(key.ToString());
	}

	public InputKey? GetKey(string key)
	{
		if (InputKeyMap.TryGetValue(key, out InputKey value))
		{
			return value;
		}
		return null;
	}

	public FKey? GetUeKey(string keyName)
	{
		return GetKey(keyName)?.ToUeKey();
	}

	public float? GetInputAnalogKeyState(string keyName)
	{
		return GetKey(keyName)?.GetInputAnalogKeyState();
	}

	public bool IsInputKeyDown(string keyName)
	{
		return GetKey(keyName)?.IsInputKeyDown() ?? false;
	}

	public bool IsKeyboardKey(string keyName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		InputKey key = GetKey(keyName);
		if (key == null)
		{
			FKey val = new FKey
			{
				KeyName = new FName(keyName)
			};
			return UKismetInputLibrary.Key_IsKeyboardKey(ref val);
		}
		return key.IsKeyboardKey;
	}

	public bool IsGamepadKey(string keyName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		InputKey key = GetKey(keyName);
		if (key == null)
		{
			FKey val = new FKey
			{
				KeyName = new FName(keyName)
			};
			return UKismetInputLibrary.Key_IsGamepadKey(ref val);
		}
		return key.IsGamepadKey;
	}

	public bool IsMouseButton(string keyName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		InputKey key = GetKey(keyName);
		if (key == null)
		{
			FKey val = new FKey
			{
				KeyName = new FName(keyName)
			};
			return UKismetInputLibrary.Key_IsMouseButton(ref val);
		}
		return key.IsMouseButton;
	}

	public bool IsValidKey(string keyName)
	{
		if (keyName != EKey.Keyboard_Invalid && keyName != EKey.Gamepad_Invalid)
		{
			return keyName != EKey.GenericUSBController_ButtonInvalid;
		}
		return false;
	}

	public string? GetKeyIconPath(string keyName)
	{
		return GetKey(keyName)?.GetKeyIconPath();
	}

	public void SetActionMappingApplyInputSettings(string actionName, IList<string> keys, EInputBindingType bindingType, bool applyRemoveInputSettings, bool applyAddInputSettings)
	{
		ClearActionMappingInternalByBindingType(actionName, bindingType, applyRemoveInputSettings);
		SetAllActionMappingInternalByBindingType(actionName, keys, bindingType, applyAddInputSettings);
	}

	public void SetActionMapping(string actionName, IList<string> keys, EInputBindingType lastBindingType, EInputBindingType bindingType)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "设置Action按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return;
		}
		using NativeActionChange nativeActionChange = BeginNativeActionMutation(actionName, keys);
		if (lastBindingType != bindingType)
		{
			Dictionary<string, InputActionKey> inputActionKeyMapByBindingType = GetInputActionKeyMapByBindingType(actionName, lastBindingType);
			if (inputActionKeyMapByBindingType != null && inputActionKeyMapByBindingType.Count > 0)
			{
				TArray<FInputActionKeyMapping> val = new TArray<FInputActionKeyMapping>();
				foreach (InputActionKey value in inputActionKeyMapByBindingType.Values)
				{
					val.Add(value.ToUeInputActionKeyMapping());
				}
				SubmitOldActionRemoval(val);
			}
		}
		SetActionMappingApplyInputSettings(actionName, keys, bindingType, applyRemoveInputSettings: true, applyAddInputSettings: true);
		nativeActionChange?.Complete();
		ReApplyGamepadDeadZone();
	}

	public void AddActionMapping(string actionName, string keyName, EInputBindingType bindingType, bool needApply)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "添加Action按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			AddActionMappingInternal(actionName, keyName, bindingType, needApply);
		}
	}

	private void SetAllActionMappingInternalByBindingType(string actionName, IList<string> keys, EInputBindingType bindingType, bool applyAddInputSettings)
	{
		if (keys.Count <= 0)
		{
			return;
		}
		if (applyAddInputSettings)
		{
			TArray<FInputActionKeyMapping> val = new TArray<FInputActionKeyMapping>();
			foreach (string key in keys)
			{
				InputActionKey inputActionKey = AddActionMappingInternal(actionName, key, bindingType, needApply: false);
				val.Add(inputActionKey.ToUeInputActionKeyMapping());
			}
			SubmitNewActionMappings(val);
			ReApplyGamepadDeadZone();
			return;
		}
		foreach (string key2 in keys)
		{
			AddActionMappingInternal(actionName, key2, bindingType, needApply: false);
		}
	}

	private InputActionKey AddActionMappingInternal(string actionName, string keyName, EInputBindingType bindingType, bool needApply)
	{
		TryAddKey(keyName);
		Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> dictionary = GetInputActionKeyMap(actionName);
		if (dictionary == null)
		{
			dictionary = new Dictionary<EInputBindingType, Dictionary<string, InputActionKey>>();
			InputActionKeyMappings[actionName] = dictionary;
		}
		if (!dictionary.TryGetValue(bindingType, out var value) || value == null)
		{
			value = (dictionary[bindingType] = new Dictionary<string, InputActionKey>());
		}
		InputActionKey inputActionKey = PopInputActionKey(actionName, bShift: false, bCtrl: false, bAlt: false, bCmd: false, keyName);
		if (needApply)
		{
			UInputSettings? inputSettingsInstance = InputSettingsInstance;
			FInputActionKeyMapping val = inputActionKey.ToUeInputActionKeyMapping();
			inputSettingsInstance.AddActionMapping(ref val, true);
			ReApplyGamepadDeadZone();
		}
		value[keyName] = inputActionKey;
		return inputActionKey;
	}

	public void RemoveActionMapping(string actionName, string keyName, EInputBindingType bindingType, bool applyInputSettings, bool rebuildKeyMaps)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "删除Action按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return;
		}
		Dictionary<string, InputActionKey> inputActionKeyMapByBindingType = GetInputActionKeyMapByBindingType(actionName, bindingType);
		if (inputActionKeyMapByBindingType != null)
		{
			if (!inputActionKeyMapByBindingType.TryGetValue(keyName, out var value) || value == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("actionName", actionName);
				buffer[1] = ("key", keyName);
				instance.Warn((ELogModule)32, (ELogAuthor)10, "删除Action按键映射时,找不到对应按键", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				RemoveActionMappingInternal(value, inputActionKeyMapByBindingType, applyInputSettings, rebuildKeyMaps);
			}
		}
	}

	private void RemoveActionMappingInternal(InputActionKey inputActionKey, Dictionary<string, InputActionKey> inputActionKeyMap, bool applyInputSettings, bool rebuildKeyMaps)
	{
		string keyName = inputActionKey.KeyName;
		if (applyInputSettings)
		{
			UInputSettings? inputSettingsInstance = InputSettingsInstance;
			FInputActionKeyMapping val = inputActionKey.ToUeInputActionKeyMapping();
			inputSettingsInstance.RemoveActionMapping(ref val, rebuildKeyMaps);
			if (rebuildKeyMaps)
			{
				ReApplyGamepadDeadZone();
			}
		}
		inputActionKeyMap.Remove(keyName);
	}

	public void ClearActionMapping(string actionName)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "删除Action所有按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			ClearActionMappingInternal(actionName);
		}
	}

	private void ClearActionMappingInternal(string actionName)
	{
		Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> inputActionKeyMap = GetInputActionKeyMap(actionName);
		if (inputActionKeyMap == null || inputActionKeyMap.Count <= 0)
		{
			return;
		}
		TArray<FInputActionKeyMapping> val = new TArray<FInputActionKeyMapping>();
		foreach (Dictionary<string, InputActionKey> value in inputActionKeyMap.Values)
		{
			foreach (InputActionKey value2 in value.Values)
			{
				val.Add(value2.ToUeInputActionKeyMapping());
				RecycleInputActionKey(value2);
			}
			value.Clear();
		}
		InputSettingsInstance.RemoveActionMappings(ref val, true);
		ReApplyGamepadDeadZone();
	}

	private void ClearActionMappingInternalByBindingType(string actionName, EInputBindingType bindingType, bool applyInputSettings)
	{
		Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> inputActionKeyMap = GetInputActionKeyMap(actionName);
		if (inputActionKeyMap == null || !inputActionKeyMap.TryGetValue(bindingType, out var value) || value == null)
		{
			return;
		}
		if (applyInputSettings && value.Count > 0)
		{
			TArray<FInputActionKeyMapping> val = new TArray<FInputActionKeyMapping>();
			foreach (InputActionKey value2 in value.Values)
			{
				val.Add(value2.ToUeInputActionKeyMapping());
				RecycleInputActionKey(value2);
			}
			SubmitTargetActionRemoval(val);
			ReApplyGamepadDeadZone();
		}
		else
		{
			foreach (InputActionKey value3 in value.Values)
			{
				RecycleInputActionKey(value3);
			}
		}
		value.Clear();
	}

	public Dictionary<EInputBindingType, Dictionary<string, InputActionKey>>? GetInputActionKeyMap(string actionName)
	{
		if (InputActionKeyMappings.TryGetValue(actionName, out Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<string, InputActionKey>? GetInputActionKeyMapByBindingType(string actionName, EInputBindingType bindingType)
	{
		if (!InputActionKeyMappings.TryGetValue(actionName, out Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> value) || value == null)
		{
			return null;
		}
		if (value.TryGetValue(bindingType, out var value2))
		{
			return value2;
		}
		return null;
	}

	public InputActionKey? GetInputActionKey(string actionName, string keyName, EInputBindingType bindingType)
	{
		Dictionary<EInputBindingType, Dictionary<string, InputActionKey>> inputActionKeyMap = GetInputActionKeyMap(actionName);
		if (inputActionKeyMap == null)
		{
			return null;
		}
		if (!inputActionKeyMap.TryGetValue(bindingType, out var value) || value == null)
		{
			return null;
		}
		if (value.TryGetValue(keyName, out var value2))
		{
			return value2;
		}
		return null;
	}

	public TArray<FName> GetActionNames()
	{
		TArray<FName> result = new TArray<FName>();
		InputSettingsInstance.GetActionNames(ref result);
		return result;
	}

	public TArray<FInputActionKeyMapping> GetActionMappings(string actionName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TArray<FInputActionKeyMapping> result = new TArray<FInputActionKeyMapping>();
		InputSettingsInstance.GetActionMappingByName(FNameUtil.GetDynamicFName(actionName).Value, ref result);
		return result;
	}

	private void SetAxisMappingWithAddInputSettings(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		Dictionary<string, InputAxisKey> inputAxisKeyMap = GetInputAxisKeyMap(axisName, bindingType);
		if (inputAxisKeyMap != null)
		{
			foreach (InputAxisKey value in inputAxisKeyMap.Values)
			{
				RemoveAxisMappingInternal(value, inputAxisKeyMap, needApply: false);
			}
		}
		List<(string, float)> list = new List<(string, float)>();
		foreach (KeyValuePair<string, float> item in keyScaleMap)
		{
			list.Add((item.Key, item.Value));
		}
		if (list.Count <= 0)
		{
			return;
		}
		TArray<FInputAxisKeyMapping> val = new TArray<FInputAxisKeyMapping>();
		foreach (var item2 in list)
		{
			InputAxisKey inputAxisKey = AddAxisMappingInternal(axisName, item2.Item2, item2.Item1, bindingType, needApply: false);
			val.Add(inputAxisKey.ToUeInputAxisKeyMapping());
		}
		InputSettingsInstance.AddAxisMappings(ref val, true);
		ReApplyGamepadDeadZone();
	}

	private void SetAxisMappingApplyInputSettings(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		Dictionary<string, InputAxisKey> inputAxisKeyMap = GetInputAxisKeyMap(axisName, bindingType);
		if (inputAxisKeyMap != null)
		{
			List<InputAxisKey> list = new List<InputAxisKey>();
			foreach (InputAxisKey value2 in inputAxisKeyMap.Values)
			{
				string keyName = value2.KeyName;
				if (!keyScaleMap.ContainsKey(keyName) || value2.Scale != keyScaleMap[keyName])
				{
					list.Add(value2);
				}
			}
			if (list.Count > 0)
			{
				TArray<FInputAxisKeyMapping> val = new TArray<FInputAxisKeyMapping>();
				foreach (InputAxisKey item in list)
				{
					val.Add(item.ToUeInputAxisKeyMapping());
					RemoveAxisMappingInternal(item, inputAxisKeyMap, needApply: false);
				}
				InputSettingsInstance.RemoveAxisMappings(ref val, true);
				ReApplyGamepadDeadZone();
			}
		}
		List<(string, float)> list2 = new List<(string, float)>();
		foreach (KeyValuePair<string, float> item2 in keyScaleMap)
		{
			string key = item2.Key;
			float value = item2.Value;
			InputAxisKey inputAxisKey = GetInputAxisKey(axisName, key, bindingType);
			if (inputAxisKey == null || inputAxisKey.Scale != keyScaleMap[key])
			{
				list2.Add((key, value));
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		TArray<FInputAxisKeyMapping> val2 = new TArray<FInputAxisKeyMapping>();
		foreach (var item3 in list2)
		{
			InputAxisKey inputAxisKey2 = AddAxisMappingInternal(axisName, item3.Item2, item3.Item1, bindingType, needApply: false);
			val2.Add(inputAxisKey2.ToUeInputAxisKeyMapping());
		}
		InputSettingsInstance.AddAxisMappings(ref val2, true);
		ReApplyGamepadDeadZone();
	}

	public void SetAxisMappingWithoutInputSettings(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		Dictionary<string, InputAxisKey> inputAxisKeyMap = GetInputAxisKeyMap(axisName, bindingType);
		if (inputAxisKeyMap != null)
		{
			foreach (InputAxisKey value2 in inputAxisKeyMap.Values)
			{
				RemoveAxisMappingInternal(value2, inputAxisKeyMap, needApply: false);
			}
		}
		foreach (KeyValuePair<string, float> item in keyScaleMap)
		{
			string key = item.Key;
			float value = item.Value;
			AddAxisMappingInternal(axisName, value, key, bindingType, needApply: false);
		}
	}

	public void SetAxisMapping(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType lastBindingType, EInputBindingType bindingType)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "设置Axis按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("actionName", (object)axisName)));
			return;
		}
		if (lastBindingType != bindingType)
		{
			Dictionary<string, InputAxisKey> inputAxisKeyMap = GetInputAxisKeyMap(axisName, lastBindingType);
			if (inputAxisKeyMap != null && inputAxisKeyMap.Count > 0)
			{
				TArray<FInputAxisKeyMapping> val = new TArray<FInputAxisKeyMapping>();
				foreach (InputAxisKey value in inputAxisKeyMap.Values)
				{
					val.Add(value.ToUeInputAxisKeyMapping());
				}
				InputSettingsInstance.RemoveAxisMappings(ref val, true);
			}
			SetAxisMappingWithAddInputSettings(axisName, keyScaleMap, bindingType);
		}
		else
		{
			SetAxisMappingApplyInputSettings(axisName, keyScaleMap, bindingType);
		}
		ReApplyGamepadDeadZone();
	}

	private InputAxisKey AddAxisMappingInternal(string axisName, float scale, string keyName, EInputBindingType bindingType, bool needApply)
	{
		TryAddKey(keyName);
		Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> dictionary = GetInputAxisKeyMapByBindingType(axisName);
		if (dictionary == null)
		{
			dictionary = new Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>();
			InputAxisKeyMappings[axisName] = dictionary;
		}
		if (!dictionary.TryGetValue(bindingType, out var value) || value == null)
		{
			value = (dictionary[bindingType] = new Dictionary<string, InputAxisKey>());
		}
		InputAxisKey inputAxisKey = PopInputAxisKey(axisName, scale, keyName);
		if (needApply)
		{
			UInputSettings? inputSettingsInstance = InputSettingsInstance;
			FInputAxisKeyMapping val = inputAxisKey.ToUeInputAxisKeyMapping();
			inputSettingsInstance.AddAxisMapping(ref val, true);
			ReApplyGamepadDeadZone();
		}
		value[keyName] = inputAxisKey;
		return inputAxisKey;
	}

	private void RemoveAxisMappingInternal(InputAxisKey inputAxisKey, Dictionary<string, InputAxisKey> inputAxisMap, bool needApply)
	{
		string keyName = inputAxisKey.KeyName;
		if (needApply)
		{
			UInputSettings? inputSettingsInstance = InputSettingsInstance;
			FInputAxisKeyMapping val = inputAxisKey.ToUeInputAxisKeyMapping();
			inputSettingsInstance.RemoveAxisMapping(ref val, true);
			ReApplyGamepadDeadZone();
		}
		RecycleInputAxisKey(inputAxisKey);
		inputAxisMap.Remove(keyName);
	}

	public void ClearAxisMapping(string axisName)
	{
		UInputSettings? inputSettingsInstance = InputSettingsInstance;
		if (inputSettingsInstance == null || !((UnrealObject)inputSettingsInstance).IsValid())
		{
			Log.Instance.Error((ELogModule)32, (ELogAuthor)10, "删除Axis所有按键映射时，InputSetting不可用", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
			return;
		}
		Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> inputAxisKeyMapByBindingType = GetInputAxisKeyMapByBindingType(axisName);
		if (inputAxisKeyMapByBindingType == null || inputAxisKeyMapByBindingType.Count <= 0)
		{
			return;
		}
		TArray<FInputAxisKeyMapping> val = new TArray<FInputAxisKeyMapping>();
		foreach (Dictionary<string, InputAxisKey> value in inputAxisKeyMapByBindingType.Values)
		{
			foreach (InputAxisKey value2 in value.Values)
			{
				val.Add(value2.ToUeInputAxisKeyMapping());
				RecycleInputAxisKey(value2);
			}
			value.Clear();
		}
		InputSettingsInstance.RemoveAxisMappings(ref val, true);
		ReApplyGamepadDeadZone();
	}

	public Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>? GetInputAxisKeyMapByBindingType(string axisName)
	{
		if (InputAxisKeyMappings.TryGetValue(axisName, out Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<string, InputAxisKey>? GetInputAxisKeyMap(string axisName, EInputBindingType bindingType)
	{
		if (!InputAxisKeyMappings.TryGetValue(axisName, out Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> value) || value == null)
		{
			return null;
		}
		if (value.TryGetValue(bindingType, out var value2))
		{
			return value2;
		}
		return null;
	}

	public InputAxisKey? GetInputAxisKey(string axisName, string keyName, EInputBindingType bindingType)
	{
		if (!InputAxisKeyMappings.TryGetValue(axisName, out Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> value) || value == null)
		{
			return null;
		}
		if (!value.TryGetValue(bindingType, out var value2) || value2 == null)
		{
			return null;
		}
		if (value2.TryGetValue(keyName, out var value3))
		{
			return value3;
		}
		return null;
	}

	public TArray<FName> GetAxisNames()
	{
		TArray<FName> result = new TArray<FName>();
		InputSettingsInstance.GetAxisNames(ref result);
		return result;
	}

	public TArray<FInputAxisKeyMapping> GetAxisMappings(string actionName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TArray<FInputAxisKeyMapping> result = new TArray<FInputAxisKeyMapping>();
		InputSettingsInstance.GetAxisMappingByName(FNameUtil.GetDynamicFName(actionName).Value, ref result);
		return result;
	}

	public Dictionary<string, List<InputCombinationActionKey>>? GetCombinationActionKeyMap(string actionName)
	{
		if (InputCombinationActionKeyMappings.TryGetValue(actionName, out Dictionary<string, List<InputCombinationActionKey>> value))
		{
			return value;
		}
		return null;
	}

	public List<InputCombinationActionKey>? GetCombinationActionKey(string actionName, string mainKeyName)
	{
		if (!InputCombinationActionKeyMappings.TryGetValue(actionName, out Dictionary<string, List<InputCombinationActionKey>> value) || value == null)
		{
			return null;
		}
		if (value.TryGetValue(mainKeyName, out var value2))
		{
			return value2;
		}
		return null;
	}

	public Dictionary<string, IList<InputCombinationAxisKey>>? GetCombinationAxisKeyMap(string axisName)
	{
		if (InputCombinationAxisKeyMappings.TryGetValue(axisName, out Dictionary<string, IList<InputCombinationAxisKey>> value))
		{
			return value;
		}
		return null;
	}

	public IList<InputCombinationAxisKey>? GetCombinationAxisKey(string axisName, string mainKeyName)
	{
		if (!InputCombinationAxisKeyMappings.TryGetValue(axisName, out Dictionary<string, IList<InputCombinationAxisKey>> value) || value == null)
		{
			return null;
		}
		if (value.TryGetValue(mainKeyName, out var value2))
		{
			return value2;
		}
		return null;
	}

	public void SetUseMouseForTouch(bool value)
	{
		if (InputSettingsInstance != null)
		{
			InputSettingsInstance.bUseMouseForTouch = value;
		}
	}

	public EKeyboardPrimaryLangId GetKeyboardPrimaryLangId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (InputSettingsInstance != null)
		{
			EKeyboardPrimaryLangId eKeyboardPrimaryLangId = (EKeyboardPrimaryLangId)((object)InputSettingsInstance.GetKeyboardPrimaryLangId()/*cast due to constrained. prefix*/).ToString();
			if (eKeyboardPrimaryLangId == EKeyboardPrimaryLangId.French || eKeyboardPrimaryLangId == EKeyboardPrimaryLangId.Thai)
			{
				return eKeyboardPrimaryLangId;
			}
		}
		return EKeyboardPrimaryLangId.Default;
	}

	internal void BeginGamepadDeadZoneRestoreBatch()
	{
		GamepadDeadZoneRestoreBatchDepth++;
	}

	internal void EndGamepadDeadZoneRestoreBatch(bool switchCompleted)
	{
		GamepadDeadZoneRestoreBatchDepth--;
		if (GamepadDeadZoneRestoreBatchDepth != 0 || !GamepadDeadZoneRestoreRequested)
		{
			return;
		}
		GamepadDeadZoneRestoreRequested = false;
		try
		{
			ReApplyGamepadDeadZone();
		}
		catch (Exception ex) when (!switchCompleted)
		{
			Log.Instance.ErrorWithStack((ELogModule)32, (ELogAuthor)10, "输入切换失败后的死区恢复异常", ex, default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void SetNativeActionMutationEnabled(bool enabled)
	{
		NativeActionMutationEnabled = enabled;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool ApplyNativeActionMappingChange_Internal(nint settings, FName actionName, nint oldMappings, nint targetMappings, nint newMappings, bool traceDetails);

	private static bool HasNativeActionMutationBridge()
	{
		bool? nativeActionMutationBridgeAvailable = NativeActionMutationBridgeAvailable;
		if (nativeActionMutationBridgeAvailable.HasValue)
		{
			return nativeActionMutationBridgeAvailable == true;
		}
		int num = 0;
		bool flag = UConsoleCommandBPL.GetConsoleIntVariable("Kuro.Input.ActionMutationBridgeVersion", ref num) && num == 1;
		NativeActionMutationBridgeAvailable = flag;
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)10, "Input Native Action mutation bridge unavailable; using original mapping path", default(ReadOnlySpan<(string, object)>));
		}
		return flag;
	}

	private NativeActionChange? BeginNativeActionMutation(string actionName, IList<string> keys)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (PendingNativeActionChange != null)
		{
			PendingNativeActionChange.UseOriginalPath();
			return null;
		}
		if (NativeActionMutationEnabled && GamepadDeadZoneRestoreBatchDepth != 0 && keys.Count != 0 && !string.IsNullOrEmpty(actionName))
		{
			UInputSettings? inputSettingsInstance = InputSettingsInstance;
			if (inputSettingsInstance != null && ((UnrealObject)inputSettingsInstance).IsValid())
			{
				if (!HasNativeActionMutationBridge())
				{
					return null;
				}
				return PendingNativeActionChange = new NativeActionChange(this, InputSettingsInstance, FNameUtil.GetCheckDynamicFName(actionName), NativeActionMutationTrace);
			}
		}
		return null;
	}

	private void SubmitOldActionRemoval(TArray<FInputActionKeyMapping> mappings)
	{
		NativeActionChange? pendingNativeActionChange = PendingNativeActionChange;
		if (pendingNativeActionChange == null || !pendingNativeActionChange.CollectOldRemoval(mappings))
		{
			InputSettingsInstance.RemoveActionMappings(ref mappings, true);
		}
	}

	private void SubmitTargetActionRemoval(TArray<FInputActionKeyMapping> mappings)
	{
		NativeActionChange? pendingNativeActionChange = PendingNativeActionChange;
		if (pendingNativeActionChange == null || !pendingNativeActionChange.CollectTargetRemoval(mappings))
		{
			InputSettingsInstance.RemoveActionMappings(ref mappings, true);
		}
	}

	private void SubmitNewActionMappings(TArray<FInputActionKeyMapping> mappings)
	{
		NativeActionChange? pendingNativeActionChange = PendingNativeActionChange;
		if (pendingNativeActionChange == null || !pendingNativeActionChange.CollectAdd(mappings))
		{
			InputSettingsInstance.AddActionMappings(ref mappings, true);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputSettings? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputSettings()
	{
		NativeActionMutationEnabled = true;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
