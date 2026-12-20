using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Launcher.Platform;
using Google.Protobuf;

namespace CSharpScript.Game.InputSetting;

[Controller(0)]
public class InputSettingsController : ControllerBase
{
	private const float AXIS_SCALE_PROTOCOL_FACTOR = 1000f;

	private const int COMBINATION_KEY_NAME_COUNT = 2;

	private readonly Dictionary<EInputBindingType, SettingInputType> InputBindTypeMap = new Dictionary<EInputBindingType, SettingInputType>
	{
		{
			EInputBindingType.Original,
			(SettingInputType)0
		},
		{
			EInputBindingType.Motor,
			(SettingInputType)1
		},
		{
			EInputBindingType.MeleeMecha,
			(SettingInputType)2
		},
		{
			EInputBindingType.RemoteMecha,
			(SettingInputType)3
		}
	};

	private static InputSettingsController? _Instance;

	public static InputSettingsController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)21201, (Action<IMessage, CallbackStatus>)InputSettingUpdateNotify);
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21201);
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		return true;
	}

	private void OnGetPlayerBasicInfo()
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "登录直接请求服务端输入数据", default(ReadOnlySpan<(string, object)>));
		InputSettingRequest();
	}

	private void InputSettingUpdateNotify(IMessage? msg, CallbackStatus? Status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InputSettingUpdateNotify val = (InputSettingUpdateNotify)msg;
		if (((val != null) ? val.InputSettingData : null) == null)
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "输入设置通知缺少InputSettingData，保留当前状态", default(ReadOnlySpan<(string, object)>));
		}
		else if (TryApplySparseInputSettingSnapshot(val.InputSettingData, allowStartupDefaults: false, applyLinkedKeys: false))
		{
			EventSystem.Instance.Emit(EEventName.OnInputSettingUpdateNotify);
		}
	}

	public void InputSettingRequest()
	{
		InputSettingRequest val = InputSettingRequest.Create();
		Net.Instance.Call((ERequestMessageId)29973, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)InputSettingResponse, 0);
	}

	private void InputSettingResponse(IMessage? msg, CallbackStatus? Status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InputSettingResponse val = (InputSettingResponse)msg;
		if (((val != null) ? val.InputSettingData : null) == null)
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "输入设置响应缺少InputSettingData，保留当前状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InputSettingData inputSettingData = val.InputSettingData;
		if (inputSettingData.InputSettings == null || inputSettingData.InputSettings.Count <= 0)
		{
			ApplyEmptyServerInputSettings();
			EventSystem.Instance.Emit(EEventName.OnInputSettingResponse);
			return;
		}
		Log.Instance.Info((ELogModule)32, (ELogAuthor)96, "使用服务端键位数据更新本地输入", default(ReadOnlySpan<(string, object)>));
		if (TryApplySparseInputSettingSnapshot(inputSettingData, allowStartupDefaults: true, applyLinkedKeys: true))
		{
			EventSystem.Instance.Emit(EEventName.OnInputSettingResponse);
		}
	}

	private void ApplyEmptyServerInputSettings()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SkillButtonUiModel.Instance.GamepadData?.AddChangeKeyReason(EGamepadChangeKeyReason.ProtoInputSetting);
		try
		{
			PrepareInputWithoutServerRecords();
			HandleLinkActionKey();
			InputSettingsManager.Instance.RebuildCurrentCombinationRuntimeMappings();
		}
		finally
		{
			SkillButtonUiModel.Instance.GamepadData?.RemoveChangeKeyReason(EGamepadChangeKeyReason.ProtoInputSetting);
		}
		InputSettingsManager.Instance.ClearAppliedServerOverrides();
		GameSettingsUtils.RefreshViewRevertState(Info.Instance.InputControllerMainType);
		if (!Platform.Instance.IsMobilePlatform())
		{
			InputSettingUpdateRequest();
		}
	}

	private void PrepareInputWithoutServerRecords()
	{
		InputSettingsManager instance = InputSettingsManager.Instance;
		bool flag = instance.TryConsumeStartupDefaultSnapshot();
		if (LoginModel.Instance.IsNewAccount)
		{
			if (!flag)
			{
				instance.ResetDefaultInputKey();
			}
			else
			{
				instance.SwitchKeysByBindingType(instance.CurrentBindingType);
				InputSettings.Instance.SaveKeyMappings();
			}
			Log.Instance.Info((ELogModule)32, (ELogAuthor)96, "新号没有服务端键位数据，使用默认键位", new ReadOnlySpan<(string, object)>(("ReuseStartupDefaults", (object)flag)));
		}
		else
		{
			instance.MigrateLegacyLocalInputSettings();
			Log.Instance.Info((ELogModule)32, (ELogAuthor)96, "老号没有服务端键位数据，沿用本地状态并完成旧版本迁移", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void InputSettingUpdateRequest()
	{
		InputSettingsManager.Instance.TryConsumeStartupDefaultSnapshot();
		InputSettingUpdateRequest val = InputSettingUpdateRequest.Create();
		val.InputSettingData = BuildInputOverridesToProtoData();
		Net.Instance.Call((ERequestMessageId)25729, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)InputSettingUpdateResponse, 0);
	}

	private void InputSettingUpdateResponse(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		InputSettingUpdateResponse val = (InputSettingUpdateResponse)msg;
		if (val != null && (int)val.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 16404);
		}
	}

	private bool TryGetInputBindType(SettingInputType inputType, out EInputBindingType bindingType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (eInputBindingType2, val2) in InputBindTypeMap)
		{
			if (val2 == inputType)
			{
				bindingType = eInputBindingType2;
				return true;
			}
		}
		bindingType = EInputBindingType.Original;
		return false;
	}

	private bool TryGetInputControllerType(InputSettingDevice inputDeviceType, out EInputControllerType inputControllerType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if ((int)inputDeviceType == 0)
		{
			inputControllerType = EInputControllerType.Keyboard;
			return true;
		}
		if ((int)inputDeviceType == 1)
		{
			inputControllerType = EInputControllerType.Gamepad;
			return true;
		}
		inputControllerType = EInputControllerType.None;
		return false;
	}

	private bool TryApplySparseInputSettingSnapshot(InputSettingData inputSettingsData, bool allowStartupDefaults, bool applyLinkedKeys)
	{
		NormalizedInputSettingSnapshot normalizedInputSettingSnapshot = TryNormalizeInputSettingSnapshot(inputSettingsData);
		if (normalizedInputSettingSnapshot == null)
		{
			return false;
		}
		SkillButtonUiModel.Instance.GamepadData?.AddChangeKeyReason(EGamepadChangeKeyReason.ProtoInputSetting);
		try
		{
			PrepareDefaultSnapshotForServerRecords(allowStartupDefaults);
			InputSettingApplyCount inputSettingApplyCount = new InputSettingApplyCount();
			var (flag, flag2) = ApplyServerInputRecords(normalizedInputSettingSnapshot, inputSettingApplyCount);
			ApplyInputSnapshotDerivedRules(applyLinkedKeys, inputSettingApplyCount);
			InputSettingsManager.Instance.RebuildCurrentCombinationRuntimeMappings();
			bool flag3 = inputSettingApplyCount.EmptyOverrideRejected > 0;
			bool needNormalizeUpload = flag | flag2 | flag3;
			LogInputSettingApplyResult(normalizedInputSettingSnapshot.DeviceSettings.Count, inputSettingApplyCount, flag2, needNormalizeUpload);
			FinishApplyingInputSnapshot(needNormalizeUpload);
			return true;
		}
		catch (Exception error)
		{
			TryRestoreDefaultSnapshot(error);
			return false;
		}
		finally
		{
			SkillButtonUiModel.Instance.GamepadData?.RemoveChangeKeyReason(EGamepadChangeKeyReason.ProtoInputSetting);
		}
	}

	private void PrepareDefaultSnapshotForServerRecords(bool allowStartupDefaults)
	{
		InputSettingsManager instance = InputSettingsManager.Instance;
		if (allowStartupDefaults && instance.TryConsumeStartupDefaultSnapshot())
		{
			instance.SwitchKeysByBindingType(instance.CurrentBindingType);
		}
		else
		{
			instance.RebuildDefaultInputSnapshot();
		}
	}

	private (bool VersionChanged, bool DeviceLangChanged) ApplyServerInputRecords(NormalizedInputSettingSnapshot snapshot, InputSettingApplyCount applyCount)
	{
		InputSettingsManager instance = InputSettingsManager.Instance;
		instance.ClearAppliedServerOverrides();
		bool item = ApplyServerDeviceOverrides(snapshot.DeviceSettings, applyCount);
		string text = instance.CurrentDeviceLang;
		string serverDeviceLang = snapshot.KeyboardStorageLang ?? text;
		bool item2 = instance.ConvertAppliedServerKeyboardOverrides(serverDeviceLang, text);
		return (VersionChanged: item, DeviceLangChanged: item2);
	}

	private bool ApplyServerDeviceOverrides(IReadOnlyList<NormalizedOneDeviceInputSetting> deviceSettings, InputSettingApplyCount applyCount)
	{
		bool flag = false;
		foreach (NormalizedOneDeviceInputSetting deviceSetting in deviceSettings)
		{
			flag |= ApplyOneDeviceSparseOverrides(deviceSetting, applyCount, applyEmptyOverrides: false);
		}
		foreach (NormalizedOneDeviceInputSetting deviceSetting2 in deviceSettings)
		{
			flag |= ApplyOneDeviceSparseOverrides(deviceSetting2, applyCount, applyEmptyOverrides: true);
		}
		return flag;
	}

	private void ApplyInputSnapshotDerivedRules(bool applyLinkedKeys, InputSettingApplyCount applyCount)
	{
		if (applyLinkedKeys)
		{
			HandleLinkActionKey();
		}
		HandleBothActionSyncAllExclusiveKey();
		NormalizeActionCombinationActionExclusivity(applyCount);
	}

	private void LogInputSettingApplyResult(int deviceCount, InputSettingApplyCount applyCount, bool deviceLangChanged, bool needNormalizeUpload)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray14<(string, object)> buffer = default;
		buffer[0] = ("DeviceCount", deviceCount);
		buffer[1] = ("ActionApplied", applyCount.ActionApplied);
		buffer[2] = ("ActionSkipped", applyCount.ActionSkipped);
		buffer[3] = ("AxisApplied", applyCount.AxisApplied);
		buffer[4] = ("AxisSkipped", applyCount.AxisSkipped);
		buffer[5] = ("CombinationActionApplied", applyCount.CombinationActionApplied);
		buffer[6] = ("CombinationActionSkipped", applyCount.CombinationActionSkipped);
		buffer[7] = ("CombinationAxisApplied", applyCount.CombinationAxisApplied);
		buffer[8] = ("CombinationAxisSkipped", applyCount.CombinationAxisSkipped);
		buffer[9] = ("VersionOutdated", applyCount.VersionOutdated);
		buffer[10] = ("ExclusivityCleared", applyCount.ExclusivityCleared);
		buffer[11] = ("EmptyOverrideRejected", applyCount.EmptyOverrideRejected);
		buffer[12] = ("DeviceLangChanged", deviceLangChanged);
		buffer[13] = ("NeedNormalizeUpload", needNormalizeUpload);
		instance.Info((ELogModule)32, (ELogAuthor)96, "服务端键位数据应用完成", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void FinishApplyingInputSnapshot(bool needNormalizeUpload)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (needNormalizeUpload)
		{
			InputSettingUpdateRequest();
		}
		else
		{
			GameSettingsUtils.RefreshViewRevertState(Info.Instance.InputControllerMainType);
		}
	}

	private void TryRestoreDefaultSnapshot(Exception error)
	{
		try
		{
			InputSettingsManager.Instance.RebuildDefaultInputSnapshot();
			InputSettingsManager.Instance.ClearAppliedServerOverrides();
			Log.Instance.ErrorWithStack((ELogModule)32, (ELogAuthor)96, "应用服务端键位数据失败，已把所有键位恢复成配置表默认值", error, default(ReadOnlySpan<(string, object)>));
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)32, (ELogAuthor)96, "应用服务端键位数据失败，恢复配置表默认值也失败", ex, new ReadOnlySpan<(string, object)>(("error", (object)error.Message)));
		}
	}

	private NormalizedInputSettingSnapshot? TryNormalizeInputSettingSnapshot(InputSettingData inputSettingsData)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		NormalizedInputSettingSnapshot normalizedInputSettingSnapshot = new NormalizedInputSettingSnapshot();
		IReadOnlyList<OneDeviceInputSetting> inputSettings = (IReadOnlyList<OneDeviceInputSetting>)inputSettingsData.InputSettings;
		if (inputSettings == null)
		{
			return normalizedInputSettingSnapshot;
		}
		foreach (OneDeviceInputSetting item in inputSettings)
		{
			InputSettingDevice device = item.Device;
			if (!TryGetInputControllerType(device, out var inputControllerType))
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "服务端键位数据存在未知设备，跳过该设备", new ReadOnlySpan<(string, object)>(("Device", (object)device)));
				continue;
			}
			if ((int)device == 0)
			{
				normalizedInputSettingSnapshot.KeyboardStorageLang = (string.IsNullOrEmpty(item.DeviceSubType) ? null : item.DeviceSubType);
			}
			NormalizedOneDeviceInputSetting normalizedOneDeviceInputSetting = new NormalizedOneDeviceInputSetting
			{
				Device = device,
				InputControllerType = inputControllerType
			};
			NormalizeActionOverrides((IReadOnlyList<InputAction>?)item.InputAction, normalizedOneDeviceInputSetting.ActionOverrides);
			NormalizeAxisOverrides((IReadOnlyList<InputAxis>?)item.InputAxis, normalizedOneDeviceInputSetting.AxisOverrides);
			NormalizeCombinationActionOverrides((IReadOnlyList<CombinationAction>?)item.InputCombinationAction, normalizedOneDeviceInputSetting.CombinationActionOverrides);
			NormalizeCombinationAxisOverrides((IReadOnlyList<CombinationAxis>?)item.InputCombinationAxis, normalizedOneDeviceInputSetting.CombinationAxisOverrides);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray10<(string, object)> buffer = default;
			buffer[0] = ("Device", device);
			buffer[1] = ("DeviceSubType", item.DeviceSubType);
			buffer[2] = ("ActionReceived", item.InputAction.Count);
			buffer[3] = ("ActionKept", normalizedOneDeviceInputSetting.ActionOverrides.Count);
			buffer[4] = ("AxisReceived", item.InputAxis.Count);
			buffer[5] = ("AxisKept", normalizedOneDeviceInputSetting.AxisOverrides.Count);
			buffer[6] = ("CombinationActionReceived", item.InputCombinationAction.Count);
			buffer[7] = ("CombinationActionKept", normalizedOneDeviceInputSetting.CombinationActionOverrides.Count);
			buffer[8] = ("CombinationAxisReceived", item.InputCombinationAxis.Count);
			buffer[9] = ("CombinationAxisKept", normalizedOneDeviceInputSetting.CombinationAxisOverrides.Count);
			instance.Info((ELogModule)32, (ELogAuthor)96, "已解析服务端键位数据中一个设备的记录", (ReadOnlySpan<(string, object)>)buffer);
			normalizedInputSettingSnapshot.DeviceSettings.Add(normalizedOneDeviceInputSetting);
		}
		return normalizedInputSettingSnapshot;
	}

	private void AddWinnerRecord<TRecord>(Dictionary<string, Dictionary<EInputBindingType, TRecord>> winnerMap, string name, EInputBindingType bindingType, TRecord record, string categoryName)
	{
		if (!winnerMap.TryGetValue(name, out Dictionary<EInputBindingType, TRecord> value))
		{
			value = (winnerMap[name] = new Dictionary<EInputBindingType, TRecord>());
		}
		if (value.ContainsKey(bindingType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Category", categoryName);
			buffer[1] = ("Name", name);
			buffer[2] = ("bindingType", bindingType);
			instance.Warn((ELogModule)32, (ELogAuthor)96, "服务端键位数据中同一精确身份重复出现，只保留最后一条原始记录", (ReadOnlySpan<(string, object)>)buffer);
		}
		value[bindingType] = record;
	}

	private void NormalizeActionOverrides(IReadOnlyList<InputAction>? actionList, List<NormalizedActionOverride> overridesRef)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (actionList == null || actionList.Count == 0)
		{
			return;
		}
		Dictionary<string, Dictionary<EInputBindingType, InputAction>> dictionary = new Dictionary<string, Dictionary<EInputBindingType, InputAction>>();
		foreach (InputAction action in actionList)
		{
			if (!TryGetInputBindType(action.InputType, out var bindingType))
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "Action记录存在未知InputType，跳过该记录", new ReadOnlySpan<(string, object)>(("ActionName", (object)action.ActionName)));
			}
			else
			{
				AddWinnerRecord(dictionary, action.ActionName, bindingType, action, "Action");
			}
		}
		foreach (var (text2, dictionary3) in dictionary)
		{
			if (InputSettingsManager.Instance.GetActionBinding(text2) == null)
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "Action记录存在未知ActionName，跳过该记录", new ReadOnlySpan<(string, object)>(("ActionName", (object)text2)));
				continue;
			}
			foreach (var (bindingType2, val2) in dictionary3)
			{
				NormalizedActionOverride normalizedActionOverride = new NormalizedActionOverride
				{
					ActionName = text2,
					BindingType = bindingType2,
					ExclusiveType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2),
					Version = val2.Version
				};
				if (val2.KeyNameList != null)
				{
					normalizedActionOverride.KeyNameList.AddRange((IEnumerable<string>)val2.KeyNameList);
				}
				overridesRef.Add(normalizedActionOverride);
			}
		}
	}

	private void NormalizeAxisOverrides(IReadOnlyList<InputAxis>? axisList, List<NormalizedAxisOverride> overridesRef)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (axisList == null || axisList.Count == 0)
		{
			return;
		}
		Dictionary<string, Dictionary<EInputBindingType, InputAxis>> dictionary = new Dictionary<string, Dictionary<EInputBindingType, InputAxis>>();
		foreach (InputAxis axis in axisList)
		{
			if (!TryGetInputBindType(axis.InputType, out var bindingType))
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "Axis记录存在未知InputType，跳过该记录", new ReadOnlySpan<(string, object)>(("AxisName", (object)axis.AxisName)));
			}
			else
			{
				AddWinnerRecord(dictionary, axis.AxisName, bindingType, axis, "Axis");
			}
		}
		foreach (KeyValuePair<string, Dictionary<EInputBindingType, InputAxis>> item in dictionary)
		{
			item.Deconstruct(out var key, out var value);
			string text = key;
			Dictionary<EInputBindingType, InputAxis> dictionary2 = value;
			if (InputSettingsManager.Instance.GetAxisBinding(text) == null)
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "Axis记录存在未知AxisName，跳过该记录", new ReadOnlySpan<(string, object)>(("AxisName", (object)text)));
				continue;
			}
			foreach (var (bindingType2, val2) in dictionary2)
			{
				NormalizedAxisOverride normalizedAxisOverride = new NormalizedAxisOverride
				{
					AxisName = text,
					BindingType = bindingType2,
					ExclusiveType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2),
					Version = val2.Version
				};
				foreach (KeyValuePair<string, int> item2 in val2.KeyScaleMap)
				{
					item2.Deconstruct(out key, out var value2);
					string key2 = key;
					int num = value2;
					normalizedAxisOverride.KeyScaleMap[key2] = (float)num / 1000f;
				}
				overridesRef.Add(normalizedAxisOverride);
			}
		}
	}

	private void NormalizeCombinationActionOverrides(IReadOnlyList<CombinationAction>? combinationActionList, List<NormalizedCombinationActionOverride> overridesRef)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (combinationActionList == null || combinationActionList.Count == 0)
		{
			return;
		}
		Dictionary<string, Dictionary<EInputBindingType, CombinationAction>> dictionary = new Dictionary<string, Dictionary<EInputBindingType, CombinationAction>>();
		foreach (CombinationAction combinationAction in combinationActionList)
		{
			if (!TryGetInputBindType(combinationAction.InputType, out var bindingType))
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "组合Action记录存在未知InputType，跳过该记录", new ReadOnlySpan<(string, object)>(("ActionName", (object)combinationAction.ActionName)));
			}
			else
			{
				AddWinnerRecord(dictionary, combinationAction.ActionName, bindingType, combinationAction, "CombinationAction");
			}
		}
		foreach (var (text2, dictionary3) in dictionary)
		{
			foreach (var (bindingType2, val2) in dictionary3)
			{
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				if (TryNormalizeCombinationKeyList((IReadOnlyList<CombinationKey>?)val2.CombinationKeyList, text2, bindingType2, isAxisOrder: false, dictionary4))
				{
					overridesRef.Add(new NormalizedCombinationActionOverride
					{
						ActionName = text2,
						BindingType = bindingType2,
						ExclusiveType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2),
						Version = val2.Version,
						KeyMap = dictionary4
					});
				}
			}
		}
	}

	private void NormalizeCombinationAxisOverrides(IReadOnlyList<CombinationAxis>? combinationAxisList, List<NormalizedCombinationAxisOverride> overridesRef)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (combinationAxisList == null || combinationAxisList.Count == 0)
		{
			return;
		}
		Dictionary<string, Dictionary<EInputBindingType, CombinationAxis>> dictionary = new Dictionary<string, Dictionary<EInputBindingType, CombinationAxis>>();
		foreach (CombinationAxis combinationAxis in combinationAxisList)
		{
			if (!TryGetInputBindType(combinationAxis.InputType, out var bindingType))
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "组合Axis记录存在未知InputType，跳过该记录", new ReadOnlySpan<(string, object)>(("AxisName", (object)combinationAxis.AxisName)));
			}
			else
			{
				AddWinnerRecord(dictionary, combinationAxis.AxisName, bindingType, combinationAxis, "CombinationAxis");
			}
		}
		foreach (var (text2, dictionary3) in dictionary)
		{
			InputCombinationAxisBinding combinationAxisBindingByAxisName = InputSettingsManager.Instance.GetCombinationAxisBindingByAxisName(text2);
			if (combinationAxisBindingByAxisName == null)
			{
				Log.Instance.Warn((ELogModule)32, (ELogAuthor)96, "组合Axis记录存在未知AxisName，跳过该记录", new ReadOnlySpan<(string, object)>(("AxisName", (object)text2)));
				continue;
			}
			foreach (var (eInputBindingType2, val2) in dictionary3)
			{
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				if (!TryNormalizeCombinationKeyList((IReadOnlyList<CombinationKey>?)val2.CombinationKeyList, text2, eInputBindingType2, isAxisOrder: true, dictionary4))
				{
					continue;
				}
				bool flag = true;
				foreach (string key in dictionary4.Keys)
				{
					if (!combinationAxisBindingByAxisName.TryGetSourceAxisValueByBindingType(key, eInputBindingType2, out var _))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("AxisName", text2);
						buffer[1] = ("secondaryKeyName", key);
						buffer[2] = ("bindingType", eInputBindingType2);
						instance.Warn((ELogModule)32, (ELogAuthor)96, "组合Axis记录的副键找不到有效的轴输入值，该身份保留默认值", (ReadOnlySpan<(string, object)>)buffer);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					overridesRef.Add(new NormalizedCombinationAxisOverride
					{
						AxisName = text2,
						BindingType = eInputBindingType2,
						ExclusiveType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(eInputBindingType2),
						Version = val2.Version,
						KeyMap = dictionary4
					});
				}
			}
		}
	}

	private bool TryNormalizeCombinationKeyList(IReadOnlyList<CombinationKey>? combinationKeyList, string name, EInputBindingType bindingType, bool isAxisOrder, Dictionary<string, string> keyMapRef)
	{
		keyMapRef.Clear();
		if (combinationKeyList == null)
		{
			return true;
		}
		foreach (CombinationKey combinationKey in combinationKeyList)
		{
			IReadOnlyList<string> keyNameList = (IReadOnlyList<string>)combinationKey.KeyNameList;
			if (keyNameList == null || keyNameList.Count != 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Name", name);
				buffer[1] = ("bindingType", bindingType);
				buffer[2] = ("keyNameList", keyNameList);
				instance.Warn((ELogModule)32, (ELogAuthor)96, "组合键记录的键对结构错误，该身份保留默认值", (ReadOnlySpan<(string, object)>)buffer);
				keyMapRef.Clear();
				return false;
			}
			string text = keyNameList[0];
			string text2 = keyNameList[1];
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("Name", name);
				buffer2[1] = ("bindingType", bindingType);
				buffer2[2] = ("mainKeyName", text);
				buffer2[3] = ("secondaryKeyName", text2);
				instance2.Warn((ELogModule)32, (ELogAuthor)96, "组合键记录的键名无效，该身份保留默认值", (ReadOnlySpan<(string, object)>)buffer2);
				keyMapRef.Clear();
				return false;
			}
			if (isAxisOrder)
			{
				keyMapRef[text2] = text;
			}
			else
			{
				keyMapRef[text] = text2;
			}
		}
		return true;
	}

	private bool ApplyOneDeviceSparseOverrides(NormalizedOneDeviceInputSetting deviceSetting, InputSettingApplyCount applyCount, bool applyEmptyOverrides)
	{
		return (byte)(0u | (ApplyNormalizedActionOverrides(deviceSetting, applyCount, applyEmptyOverrides) ? 1u : 0u) | (ApplyNormalizedAxisOverrides(deviceSetting, applyCount, applyEmptyOverrides) ? 1u : 0u) | (ApplyNormalizedCombinationActionOverrides(deviceSetting, applyCount, applyEmptyOverrides) ? 1u : 0u) | (ApplyNormalizedCombinationAxisOverrides(deviceSetting, applyCount, applyEmptyOverrides) ? 1u : 0u)) != 0;
	}

	private static bool IsValidBindingKey(string keyName)
	{
		if (!string.IsNullOrEmpty(keyName) && keyName != EKey.Keyboard_Invalid)
		{
			return keyName != EKey.Gamepad_Invalid;
		}
		return false;
	}

	private static bool HasValidBindingKey(IEnumerable<string> keyNames)
	{
		foreach (string keyName in keyNames)
		{
			if (IsValidBindingKey(keyName))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasValidCombinationBinding(IReadOnlyDictionary<string, string> keyMap)
	{
		foreach (var (keyName, keyName2) in keyMap)
		{
			if (IsValidBindingKey(keyName) && IsValidBindingKey(keyName2))
			{
				return true;
			}
		}
		return false;
	}

	private bool CanApplyEmptyOverride(string name, EInputBindingType bindingType, EInputControllerType inputControllerType, bool isAction, bool isCombination, InputSettingApplyCount applyCount)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return true;
		}
		EKeySettingExclusiveType exclusiveTypeByBindingType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType);
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			bool flag = current.InputControllerType == 0 || current.InputControllerType == (int)inputControllerType;
			if (current.CanDisable || !flag || current.ActionOrAxis == 1 != isAction || current.ExclusiveType != (int)exclusiveTypeByBindingType)
			{
				continue;
			}
			bool flag2 = current.ActionOrAxisName == name;
			if (isAction)
			{
				int num = 0;
				while (!flag2 && num < current.BothActionNameLength)
				{
					flag2 = current.BothActionName(num) == name;
					num++;
				}
			}
			if (flag2 && ((!isCombination && !current.CanCombination) || !HasOtherBinding(name, bindingType, inputControllerType, isAction, isCombination)))
			{
				applyCount.EmptyOverrideRejected++;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("KeySettingId", current.Id);
				buffer[1] = ("Name", name);
				buffer[2] = ("InputControllerType", inputControllerType);
				buffer[3] = ("BindingType", bindingType);
				buffer[4] = ("IsAction", isAction);
				buffer[5] = ("IsCombination", isCombination);
				instance.Warn((ELogModule)32, (ELogAuthor)96, "服务端要求清空不可禁用的键位，忽略该记录并回传本地键位", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		return true;
	}

	private bool HasOtherBinding(string name, EInputBindingType bindingType, EInputControllerType inputControllerType, bool isAction, bool isCombination)
	{
		InputSettingsManager instance = InputSettingsManager.Instance;
		bool flag = inputControllerType == EInputControllerType.Keyboard;
		if (!isCombination)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (isAction)
			{
				InputCombinationActionBinding combinationActionBindingByActionName = instance.GetCombinationActionBindingByActionName(name);
				if (flag)
				{
					combinationActionBindingByActionName?.GetPcKeyNameMap(dictionary, bindingType);
				}
				else
				{
					combinationActionBindingByActionName?.GetGamepadKeyNameMapByBindingType(dictionary, bindingType);
				}
			}
			else
			{
				InputCombinationAxisBinding combinationAxisBindingByAxisName = instance.GetCombinationAxisBindingByAxisName(name);
				if (flag)
				{
					combinationAxisBindingByAxisName?.GetPcKeyNameMap(dictionary, bindingType);
				}
				else
				{
					combinationAxisBindingByAxisName?.GetGamepadKeyNameMap(dictionary, bindingType);
				}
			}
			return HasValidCombinationBinding(dictionary);
		}
		if (isAction)
		{
			List<string> list = new List<string>();
			InputActionBinding actionBinding = instance.GetActionBinding(name);
			if (flag)
			{
				actionBinding?.GetPcKeyNameListByBindingType(list, bindingType);
			}
			else
			{
				actionBinding?.GetGamepadKeyNameListByBindingType(list, bindingType);
			}
			return HasValidBindingKey(list);
		}
		Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
		InputAxisBinding axisBinding = instance.GetAxisBinding(name);
		if (flag)
		{
			axisBinding?.GetPcKeyNameMapByBindingType(dictionary2, bindingType);
		}
		else
		{
			axisBinding?.GetGamepadKeyNameMapByBindingType(dictionary2, bindingType);
		}
		return HasValidBindingKey(dictionary2.Keys);
	}

	private void LogVersionOutdatedKeys(string categoryName, EInputControllerType inputControllerType, int outdatedCount)
	{
		if (outdatedCount > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Category", categoryName);
			buffer[1] = ("InputControllerType", inputControllerType);
			buffer[2] = ("OutdatedCount", outdatedCount);
			instance.Info((ELogModule)32, (ELogAuthor)96, "服务端键位记录的版本号落后于配置表，这些键位保留配置表默认值", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private bool ApplyNormalizedActionOverrides(NormalizedOneDeviceInputSetting deviceSetting, InputSettingApplyCount applyCount, bool applyEmptyOverrides)
	{
		bool result = false;
		int num = 0;
		bool flag = deviceSetting.InputControllerType == EInputControllerType.Keyboard;
		foreach (NormalizedActionOverride actionOverride in deviceSetting.ActionOverrides)
		{
			bool flag2 = !HasValidBindingKey(actionOverride.KeyNameList);
			if (flag2 != applyEmptyOverrides)
			{
				continue;
			}
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(actionOverride.ActionName);
			if (actionBinding == null)
			{
				applyCount.ActionSkipped++;
				continue;
			}
			if ((flag ? actionBinding.GetKeyboardVersion(actionOverride.ExclusiveType) : actionBinding.GetGamepadVersion(actionOverride.ExclusiveType)) > actionOverride.Version)
			{
				applyCount.ActionSkipped++;
				applyCount.VersionOutdated++;
				num++;
				result = true;
				continue;
			}
			if (flag2 && !CanApplyEmptyOverride(actionOverride.ActionName, actionOverride.BindingType, deviceSetting.InputControllerType, isAction: true, isCombination: false, applyCount))
			{
				applyCount.ActionSkipped++;
				continue;
			}
			if (flag)
			{
				actionBinding.SetKeyboardKeys(actionOverride.KeyNameList, actionOverride.BindingType);
				actionBinding.SetKeyboardVersion(actionOverride.Version, actionOverride.ExclusiveType);
				InputSettingsManager.Instance.MarkAppliedKeyboardActionOverride(actionOverride.ActionName, actionOverride.BindingType);
			}
			else
			{
				actionBinding.SetGamepadKeys(actionOverride.KeyNameList, actionOverride.BindingType);
				actionBinding.SetGamepadVersion(actionOverride.Version, actionOverride.ExclusiveType);
			}
			applyCount.ActionApplied++;
		}
		LogVersionOutdatedKeys("Action", deviceSetting.InputControllerType, num);
		return result;
	}

	private bool ApplyNormalizedAxisOverrides(NormalizedOneDeviceInputSetting deviceSetting, InputSettingApplyCount applyCount, bool applyEmptyOverrides)
	{
		bool result = false;
		int num = 0;
		bool flag = deviceSetting.InputControllerType == EInputControllerType.Keyboard;
		foreach (NormalizedAxisOverride axisOverride in deviceSetting.AxisOverrides)
		{
			bool flag2 = !HasValidBindingKey(axisOverride.KeyScaleMap.Keys);
			if (flag2 != applyEmptyOverrides)
			{
				continue;
			}
			InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisOverride.AxisName);
			if (axisBinding == null)
			{
				applyCount.AxisSkipped++;
				continue;
			}
			if ((flag ? axisBinding.GetKeyboardVersion(axisOverride.ExclusiveType) : axisBinding.GetGamepadVersion(axisOverride.ExclusiveType)) > axisOverride.Version)
			{
				applyCount.AxisSkipped++;
				applyCount.VersionOutdated++;
				num++;
				result = true;
				continue;
			}
			if (flag2 && !CanApplyEmptyOverride(axisOverride.AxisName, axisOverride.BindingType, deviceSetting.InputControllerType, isAction: false, isCombination: false, applyCount))
			{
				applyCount.AxisSkipped++;
				continue;
			}
			if (flag)
			{
				axisBinding.SetKeyboardKeys(axisOverride.KeyScaleMap, axisOverride.BindingType);
				axisBinding.SetKeyboardVersion(axisOverride.Version, axisOverride.ExclusiveType);
				InputSettingsManager.Instance.MarkAppliedKeyboardAxisOverride(axisOverride.AxisName, axisOverride.BindingType);
			}
			else
			{
				axisBinding.SetGamepadKeys(axisOverride.KeyScaleMap, axisOverride.BindingType);
				axisBinding.SetGamepadVersion(axisOverride.Version, axisOverride.ExclusiveType);
			}
			applyCount.AxisApplied++;
		}
		LogVersionOutdatedKeys("Axis", deviceSetting.InputControllerType, num);
		return result;
	}

	private bool ApplyNormalizedCombinationActionOverrides(NormalizedOneDeviceInputSetting deviceSetting, InputSettingApplyCount applyCount, bool applyEmptyOverrides)
	{
		bool result = false;
		int num = 0;
		bool flag = deviceSetting.InputControllerType == EInputControllerType.Keyboard;
		foreach (NormalizedCombinationActionOverride combinationActionOverride in deviceSetting.CombinationActionOverrides)
		{
			bool flag2 = !HasValidCombinationBinding(combinationActionOverride.KeyMap);
			if (flag2 != applyEmptyOverrides)
			{
				continue;
			}
			InputCombinationActionBinding inputCombinationActionBinding = InputSettingsManager.Instance.TryGetCombinationActionBinding(combinationActionOverride.ActionName);
			if ((flag ? inputCombinationActionBinding.GetKeyboardVersion(combinationActionOverride.ExclusiveType) : inputCombinationActionBinding.GetGamepadVersion(combinationActionOverride.ExclusiveType)) > combinationActionOverride.Version)
			{
				applyCount.CombinationActionSkipped++;
				applyCount.VersionOutdated++;
				num++;
				result = true;
			}
			else if (InputSettingsManager.Instance.IsNotInSettingsCombinationAction(combinationActionOverride.ActionName, combinationActionOverride.ExclusiveType, deviceSetting.InputControllerType))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ActionName", combinationActionOverride.ActionName);
				buffer[1] = ("InputControllerType", deviceSetting.InputControllerType);
				buffer[2] = ("bindingType", combinationActionOverride.BindingType);
				instance.Warn((ELogModule)32, (ELogAuthor)96, "组合Action不在改键设置中，该身份保留默认值", (ReadOnlySpan<(string, object)>)buffer);
				applyCount.CombinationActionSkipped++;
			}
			else if (flag2 && !CanApplyEmptyOverride(combinationActionOverride.ActionName, combinationActionOverride.BindingType, deviceSetting.InputControllerType, isAction: true, isCombination: true, applyCount))
			{
				applyCount.CombinationActionSkipped++;
			}
			else
			{
				InputSettingsManager.Instance.ReplaceCombinationActionDeviceKeyMap(combinationActionOverride.ActionName, deviceSetting.InputControllerType, combinationActionOverride.BindingType, combinationActionOverride.KeyMap);
				if (flag)
				{
					inputCombinationActionBinding.SetKeyboardVersion(combinationActionOverride.Version, combinationActionOverride.ExclusiveType);
					InputSettingsManager.Instance.MarkAppliedKeyboardCombinationActionOverride(combinationActionOverride.ActionName, combinationActionOverride.BindingType);
				}
				else
				{
					inputCombinationActionBinding.SetGamepadVersion(combinationActionOverride.Version, combinationActionOverride.ExclusiveType);
				}
				applyCount.CombinationActionApplied++;
			}
		}
		LogVersionOutdatedKeys("CombinationAction", deviceSetting.InputControllerType, num);
		return result;
	}

	private bool ApplyNormalizedCombinationAxisOverrides(NormalizedOneDeviceInputSetting deviceSetting, InputSettingApplyCount applyCount, bool applyEmptyOverrides)
	{
		bool result = false;
		int num = 0;
		bool flag = deviceSetting.InputControllerType == EInputControllerType.Keyboard;
		foreach (NormalizedCombinationAxisOverride combinationAxisOverride in deviceSetting.CombinationAxisOverrides)
		{
			bool flag2 = !HasValidCombinationBinding(combinationAxisOverride.KeyMap);
			if (flag2 != applyEmptyOverrides)
			{
				continue;
			}
			InputCombinationAxisBinding combinationAxisBindingByAxisName = InputSettingsManager.Instance.GetCombinationAxisBindingByAxisName(combinationAxisOverride.AxisName);
			if (combinationAxisBindingByAxisName == null)
			{
				applyCount.CombinationAxisSkipped++;
				continue;
			}
			if ((flag ? combinationAxisBindingByAxisName.GetKeyboardVersion(combinationAxisOverride.ExclusiveType) : combinationAxisBindingByAxisName.GetGamepadVersion(combinationAxisOverride.ExclusiveType)) > combinationAxisOverride.Version)
			{
				applyCount.CombinationAxisSkipped++;
				applyCount.VersionOutdated++;
				num++;
				result = true;
				continue;
			}
			if (flag2 && !CanApplyEmptyOverride(combinationAxisOverride.AxisName, combinationAxisOverride.BindingType, deviceSetting.InputControllerType, isAction: false, isCombination: true, applyCount))
			{
				applyCount.CombinationAxisSkipped++;
				continue;
			}
			InputSettingsManager.Instance.ReplaceCombinationAxisDeviceKeyMap(combinationAxisOverride.AxisName, deviceSetting.InputControllerType, combinationAxisOverride.BindingType, combinationAxisOverride.KeyMap);
			if (flag)
			{
				combinationAxisBindingByAxisName.SetKeyboardVersion(combinationAxisOverride.Version, combinationAxisOverride.ExclusiveType);
				InputSettingsManager.Instance.MarkAppliedKeyboardCombinationAxisOverride(combinationAxisOverride.AxisName, combinationAxisOverride.BindingType);
			}
			else
			{
				combinationAxisBindingByAxisName.SetGamepadVersion(combinationAxisOverride.Version, combinationAxisOverride.ExclusiveType);
			}
			applyCount.CombinationAxisApplied++;
		}
		LogVersionOutdatedKeys("CombinationAxis", deviceSetting.InputControllerType, num);
		return result;
	}

	private void ProcessConnectedKeySetting(int connectedKeySettingId, KeySetting keySettingConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable targetConfig = ConfigKeySettingById.GetConfig(connectedKeySettingId, true);
		KeySettingRowData sourceRow;
		KeySettingRowData targetRow;
		if (targetConfig.HasValue)
		{
			sourceRow = new KeySettingRowData();
			sourceRow.InitializeKeySetting(keySettingConfig);
			targetRow = new KeySettingRowData();
			targetRow.InitializeKeySetting(targetConfig.Value);
			ApplyLinkedKeys(EInputControllerType.Keyboard);
			ApplyLinkedKeys(EInputControllerType.Gamepad);
		}
		void ApplyLinkedKeys(EInputControllerType device)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			EInputControllerType inputControllerType = (EInputControllerType)keySettingConfig.InputControllerType;
			KeySetting value = targetConfig.Value;
			EInputControllerType inputControllerType2 = (EInputControllerType)value.InputControllerType;
			if ((inputControllerType == EInputControllerType.None || inputControllerType == device) && (inputControllerType2 == EInputControllerType.None || inputControllerType2 == device) && (!sourceRow.IsActionOrAxis || sourceRow.GetKeyIndex(device) >= 0) && (!targetRow.IsActionOrAxis || targetRow.GetKeyIndex(device) >= 0))
			{
				List<string> currentKeyName = sourceRow.GetCurrentKeyName(device);
				if (currentKeyName != null && currentKeyName.Count != 0)
				{
					targetRow.SetKey(currentKeyName, device);
				}
			}
		}
	}

	private void HandleLinkActionKey()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			foreach (int linkedTarget in InputSettingsManager.Instance.GetLinkedTargets(current.Id))
			{
				ProcessConnectedKeySetting(linkedTarget, current);
			}
		}
	}

	public void HandleBothActionSyncAllExclusiveKey()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KeySetting> configList = ConfigKeySettingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (KeySetting item in configList)
		{
			KeySetting current = item;
			if (current.BothActionNameLength != 2 || !current.BothActionSyncAllExclusive)
			{
				continue;
			}
			for (int i = 0; i < current.BothActionNameLength; i++)
			{
				string text = current.BothActionName(i);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(text);
				if (actionBinding == null)
				{
					continue;
				}
				List<string> list = new List<string>();
				actionBinding.GetKeyNameListByBindingType(list, EInputBindingType.Original);
				EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
				foreach (EInputBindingType eInputBindingType in inputBindingTypesArray)
				{
					if (eInputBindingType != EInputBindingType.Original)
					{
						actionBinding.SetKeys(list, eInputBindingType);
					}
				}
			}
		}
	}

	private void NormalizeActionCombinationActionExclusivity(InputSettingApplyCount applyCount)
	{
		List<string> list = new List<string>(InputSettingsManager.Instance.GetCombinationActionBindingMap().Keys);
		Dictionary<string, string> keyMap = new Dictionary<string, string>();
		foreach (string item in list)
		{
			InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(item);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(item);
			if (actionBinding == null)
			{
				continue;
			}
			EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
			foreach (EInputBindingType bindingType in inputBindingTypesArray)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				combinationActionBindingByActionName.GetGamepadKeyNameMapByBindingType(dictionary, bindingType);
				if (dictionary.Count > 0)
				{
					List<string> list2 = new List<string>();
					actionBinding.GetGamepadKeyNameListByBindingType(list2, bindingType);
					if (list2.Count > 0 && !(list2[0] == EKey.Gamepad_Invalid))
					{
						InputSettingsManager.Instance.ReplaceCombinationActionDeviceKeyMap(item, EInputControllerType.Gamepad, bindingType, keyMap);
						applyCount.ExclusivityCleared++;
					}
				}
			}
		}
		if (applyCount.ExclusivityCleared > 0)
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)96, "手柄同名单键有效，已清除对应的组合键配置", new ReadOnlySpan<(string, object)>(("ClearedCount", (object)applyCount.ExclusivityCleared)));
		}
	}

	private InputSettingData BuildInputOverridesToProtoData()
	{
		InputSettingData val = InputSettingData.Create();
		OneDeviceInputSetting val2 = OneDeviceInputSetting.Create();
		OneDeviceInputSetting val3 = OneDeviceInputSetting.Create();
		val2.Device = (InputSettingDevice)0;
		val2.DeviceSubType = InputSettingsManager.Instance.DeviceLang;
		val3.Device = (InputSettingDevice)1;
		BuildActionBindingToProtoData(val2, val3);
		BuildAxisBindingToProtoData(val2, val3);
		BuildCombinationActionBindingToProtoData(val2, val3);
		BuildCombinationAxisBindingToProtoData(val2, val3);
		val.InputSettings.AddRange((IEnumerable<OneDeviceInputSetting>)new _003C_003Ez__ReadOnlyArray<OneDeviceInputSetting>(new OneDeviceInputSetting[2] { val2, val3 }));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray9<(string, object)> buffer = default;
		buffer[0] = ("DeviceSubType", val2.DeviceSubType);
		buffer[1] = ("KeyboardAction", val2.InputAction.Count);
		buffer[2] = ("KeyboardAxis", val2.InputAxis.Count);
		buffer[3] = ("KeyboardCombinationAction", val2.InputCombinationAction.Count);
		buffer[4] = ("KeyboardCombinationAxis", val2.InputCombinationAxis.Count);
		buffer[5] = ("GamepadAction", val3.InputAction.Count);
		buffer[6] = ("GamepadAxis", val3.InputAxis.Count);
		buffer[7] = ("GamepadCombinationAction", val3.InputCombinationAction.Count);
		buffer[8] = ("GamepadCombinationAxis", val3.InputCombinationAxis.Count);
		instance.Info((ELogModule)32, (ELogAuthor)96, "已构建待上传的非默认键位数据", (ReadOnlySpan<(string, object)>)buffer);
		return val;
	}

	private void BuildActionBindingToProtoData(OneDeviceInputSetting keyboardInputSettings, OneDeviceInputSetting gamepadInputSettings)
	{
		foreach (var (actionName, inputActionBinding2) in InputSettingsManager.Instance.GetActionBindingMap())
		{
			Dictionary<EInputBindingType, List<string>> dictionary = new Dictionary<EInputBindingType, List<string>>();
			inputActionBinding2.GetAllPcKeyNameMap(dictionary);
			EInputBindingType key;
			List<string> value;
			foreach (KeyValuePair<EInputBindingType, List<string>> item in dictionary)
			{
				item.Deconstruct(out key, out value);
				EInputBindingType bindingType = key;
				List<string> list = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType);
				int keyboardVersion = inputActionBinding2.GetKeyboardVersion(exclusiveTypeByBindingType);
				BuildActionKey(actionName, keyboardInputSettings, list.ToArray(), keyboardVersion, bindingType);
			}
			Dictionary<EInputBindingType, List<string>> dictionary2 = new Dictionary<EInputBindingType, List<string>>();
			inputActionBinding2.GetAllGamepadKeyNameMap(dictionary2);
			foreach (KeyValuePair<EInputBindingType, List<string>> item2 in dictionary2)
			{
				item2.Deconstruct(out key, out value);
				EInputBindingType bindingType2 = key;
				List<string> list2 = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType2 = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2);
				int gamepadVersion = inputActionBinding2.GetGamepadVersion(exclusiveTypeByBindingType2);
				BuildActionKey(actionName, gamepadInputSettings, list2.ToArray(), gamepadVersion, bindingType2);
			}
		}
	}

	private void BuildAxisBindingToProtoData(OneDeviceInputSetting keyboardInputSettings, OneDeviceInputSetting gamepadInputSettings)
	{
		foreach (var (axisName, inputAxisBinding2) in InputSettingsManager.Instance.GetAxisBindingMap())
		{
			EInputBindingType key;
			Dictionary<string, float> value;
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, float>> item in inputAxisBinding2.GetAllPcKeyScaleMap())
			{
				item.Deconstruct(out key, out value);
				EInputBindingType bindingType = key;
				Dictionary<string, float> keyScaleMap = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType);
				int keyboardVersion = inputAxisBinding2.GetKeyboardVersion(exclusiveTypeByBindingType);
				BuildAxisKey(axisName, keyboardInputSettings, keyScaleMap, keyboardVersion, bindingType);
			}
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, float>> item2 in inputAxisBinding2.GetAllGamepadKeyScaleMap())
			{
				item2.Deconstruct(out key, out value);
				EInputBindingType bindingType2 = key;
				Dictionary<string, float> keyScaleMap2 = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType2 = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2);
				int gamepadVersion = inputAxisBinding2.GetGamepadVersion(exclusiveTypeByBindingType2);
				BuildAxisKey(axisName, gamepadInputSettings, keyScaleMap2, gamepadVersion, bindingType2);
			}
		}
	}

	private void BuildCombinationActionBindingToProtoData(OneDeviceInputSetting keyboardInputSettings, OneDeviceInputSetting gamepadInputSettings)
	{
		foreach (var (actionName, inputCombinationActionBinding2) in InputSettingsManager.Instance.GetCombinationActionBindingMap())
		{
			Dictionary<EInputBindingType, Dictionary<string, string>> dictionary = new Dictionary<EInputBindingType, Dictionary<string, string>>();
			inputCombinationActionBinding2.GetAllPcKeyNameMap(dictionary);
			EInputBindingType key;
			Dictionary<string, string> value;
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in dictionary)
			{
				item.Deconstruct(out key, out value);
				EInputBindingType bindingType = key;
				Dictionary<string, string> keyMap = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType);
				int keyboardVersion = inputCombinationActionBinding2.GetKeyboardVersion(exclusiveTypeByBindingType);
				BuildCombinationActionKey(actionName, keyboardInputSettings, keyMap, keyboardVersion, bindingType);
			}
			Dictionary<EInputBindingType, Dictionary<string, string>> dictionary2 = new Dictionary<EInputBindingType, Dictionary<string, string>>();
			inputCombinationActionBinding2.GetAllGamepadKeyNameMap(dictionary2);
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item2 in dictionary2)
			{
				item2.Deconstruct(out key, out value);
				EInputBindingType bindingType2 = key;
				Dictionary<string, string> keyMap2 = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType2 = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2);
				int gamepadVersion = inputCombinationActionBinding2.GetGamepadVersion(exclusiveTypeByBindingType2);
				BuildCombinationActionKey(actionName, gamepadInputSettings, keyMap2, gamepadVersion, bindingType2);
			}
		}
	}

	private void BuildCombinationAxisBindingToProtoData(OneDeviceInputSetting keyboardInputSettings, OneDeviceInputSetting gamepadInputSettings)
	{
		foreach (var (axisName, inputCombinationAxisBinding2) in InputSettingsManager.Instance.GetCombinationAxisBindingMap())
		{
			Dictionary<EInputBindingType, Dictionary<string, string>> dictionary = new Dictionary<EInputBindingType, Dictionary<string, string>>();
			inputCombinationAxisBinding2.GetAllPcKeyNameMap(dictionary);
			EInputBindingType key;
			Dictionary<string, string> value;
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in dictionary)
			{
				item.Deconstruct(out key, out value);
				EInputBindingType bindingType = key;
				Dictionary<string, string> keyMap = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType);
				int keyboardVersion = inputCombinationAxisBinding2.GetKeyboardVersion(exclusiveTypeByBindingType);
				BuildCombinationAxisKey(axisName, keyboardInputSettings, keyMap, keyboardVersion, bindingType);
			}
			Dictionary<EInputBindingType, Dictionary<string, string>> dictionary2 = new Dictionary<EInputBindingType, Dictionary<string, string>>();
			inputCombinationAxisBinding2.GetAllGamepadKeyNameMap(dictionary2);
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item2 in dictionary2)
			{
				item2.Deconstruct(out key, out value);
				EInputBindingType bindingType2 = key;
				Dictionary<string, string> keyMap2 = value;
				EKeySettingExclusiveType exclusiveTypeByBindingType2 = InputSettingsManager.Instance.GetExclusiveTypeByBindingType(bindingType2);
				int gamepadVersion = inputCombinationAxisBinding2.GetGamepadVersion(exclusiveTypeByBindingType2);
				BuildCombinationAxisKey(axisName, gamepadInputSettings, keyMap2, gamepadVersion, bindingType2);
			}
		}
	}

	private void BuildActionKey(string actionName, OneDeviceInputSetting inputSettings, string[] keyNameList, int version, EInputBindingType bindingType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		InputSettingsManager instance = InputSettingsManager.Instance;
		EInputControllerType device = (((int)inputSettings.Device != 1) ? EInputControllerType.Keyboard : EInputControllerType.Gamepad);
		if (!InputSettingsManager.IsSameDefaultKeyList(keyNameList, instance.ReadEffectiveActionDefaults(actionName, bindingType, device, instance.CurrentDeviceLang).NormalKeys))
		{
			SettingInputType inputType = InputBindTypeMap[bindingType];
			InputAction val = InputAction.Create();
			val.ActionName = actionName;
			val.Version = version;
			val.InputType = inputType;
			val.KeyNameList.AddRange((IEnumerable<string>)keyNameList);
			inputSettings.InputAction.Add(val);
		}
	}

	private void BuildAxisKey(string axisName, OneDeviceInputSetting inputSettings, IReadOnlyDictionary<string, float> keyScaleMap, int version, EInputBindingType bindingType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		EInputControllerType device = (((int)inputSettings.Device != 1) ? EInputControllerType.Keyboard : EInputControllerType.Gamepad);
		Nullable axisMappingConfigByAxisName = InputSettingsConfig.Instance.GetAxisMappingConfigByAxisName(axisName);
		if (axisMappingConfigByAxisName.HasValue)
		{
			AxisMapping valueOrDefault = axisMappingConfigByAxisName.GetValueOrDefault();
			Dictionary<string, float> defaults = InputSettingsManager.Instance.ReadAxisDefaultKeys(valueOrDefault, device);
			if (IsSameDefaultAxisKeyMap(keyScaleMap, defaults))
			{
				return;
			}
		}
		SettingInputType inputType = InputBindTypeMap[bindingType];
		InputAxis val = InputAxis.Create();
		val.AxisName = axisName;
		val.Version = version;
		val.InputType = inputType;
		foreach (var (text2, scale) in keyScaleMap)
		{
			int num2 = ConvertAxisScaleToProtocol(scale);
			val.KeyScaleMap[text2] = num2;
		}
		inputSettings.InputAxis.Add(val);
	}

	private static int ConvertAxisScaleToProtocol(float scale)
	{
		return (int)Math.Round(scale * 1000f);
	}

	private static bool IsSameDefaultAxisKeyMap(IReadOnlyDictionary<string, float> keys, IReadOnlyDictionary<string, float> defaults)
	{
		if (keys.Count != defaults.Count)
		{
			return false;
		}
		foreach (var (key, scale) in keys)
		{
			if (!defaults.TryGetValue(key, out var value))
			{
				return false;
			}
			int num2 = ConvertAxisScaleToProtocol(scale);
			int num3 = ConvertAxisScaleToProtocol(value);
			if (num2 != num3)
			{
				return false;
			}
		}
		return true;
	}

	private void BuildCombinationActionKey(string actionName, OneDeviceInputSetting inputSettings, Dictionary<string, string> keyMap, int version, EInputBindingType bindingType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		InputSettingsManager instance = InputSettingsManager.Instance;
		EInputControllerType device = (((int)inputSettings.Device != 1) ? EInputControllerType.Keyboard : EInputControllerType.Gamepad);
		if (InputSettingsManager.IsSameDefaultKeyMap(keyMap, instance.ReadEffectiveActionDefaults(actionName, bindingType, device, instance.CurrentDeviceLang).CombinationKeys))
		{
			return;
		}
		SettingInputType inputType = InputBindTypeMap[bindingType];
		CombinationAction val = CombinationAction.Create();
		val.ActionName = actionName;
		val.Version = version;
		val.InputType = inputType;
		foreach (var (text3, text4) in keyMap)
		{
			CombinationKey val2 = CombinationKey.Create();
			val2.KeyNameList.AddRange((IEnumerable<string>)new _003C_003Ez__ReadOnlyArray<string>(new string[2] { text3, text4 }));
			val.CombinationKeyList.Add(val2);
		}
		inputSettings.InputCombinationAction.Add(val);
	}

	private void BuildCombinationAxisKey(string axisName, OneDeviceInputSetting inputSettings, Dictionary<string, string> keyMap, int version, EInputBindingType bindingType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		EInputControllerType device = (((int)inputSettings.Device != 1) ? EInputControllerType.Keyboard : EInputControllerType.Gamepad);
		Nullable combinationAxisConfigByAxisName = InputSettingsConfig.Instance.GetCombinationAxisConfigByAxisName(axisName);
		if (combinationAxisConfigByAxisName.HasValue)
		{
			CombinationAxis valueOrDefault = combinationAxisConfigByAxisName.GetValueOrDefault();
			Dictionary<string, string> defaults = InputSettingsManager.ReadCombinationAxisDefaultKeys(valueOrDefault, device);
			if (InputSettingsManager.IsSameDefaultKeyMap(keyMap, defaults))
			{
				return;
			}
		}
		SettingInputType inputType = InputBindTypeMap[bindingType];
		CombinationAxis val = CombinationAxis.Create();
		val.AxisName = axisName;
		val.Version = version;
		val.InputType = inputType;
		foreach (var (text3, text4) in keyMap)
		{
			CombinationKey val2 = CombinationKey.Create();
			val2.KeyNameList.AddRange((IEnumerable<string>)new _003C_003Ez__ReadOnlyArray<string>(new string[2] { text4, text3 }));
			val.CombinationKeyList.Add(val2);
		}
		inputSettings.InputCombinationAxis.Add(val);
	}

	public static InputSettingsController GetOrCreateInstance()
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
		_Instance = new InputSettingsController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputSettingsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
