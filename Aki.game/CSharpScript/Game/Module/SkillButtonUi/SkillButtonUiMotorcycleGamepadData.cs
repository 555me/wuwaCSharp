using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonUiMotorcycleGamepadData : SkillButtonUiGamepadDataBase
{
	[StaticVariableRuleIgnore]
	private static readonly string[] mainKeys = new string[4]
	{
		EKey.Gamepad_FaceButton_Top,
		EKey.Gamepad_FaceButton_Left,
		EKey.Gamepad_FaceButton_Bottom,
		EKey.Gamepad_FaceButton_Right
	};

	private const int MAIN_HALF_NUM = 4;

	[StaticVariableRuleIgnore]
	private static readonly string[] dPadKeys = new string[4]
	{
		EKey.Gamepad_DPad_Up,
		EKey.Gamepad_DPad_Left,
		EKey.Gamepad_DPad_Down,
		EKey.Gamepad_DPad_Right
	};

	private const int DPAD_KEY_NUM = 4;

	[StaticVariableRuleIgnore]
	private static readonly string[] subKeys = new string[4]
	{
		EKey.Gamepad_LeftTrigger,
		EKey.Gamepad_RightTrigger,
		EKey.Gamepad_LeftShoulder,
		EKey.Gamepad_RightShoulder
	};

	private const int SUB_KEY_NUM = 3;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, string> axisToActionKey = new Dictionary<string, string>
	{
		[EKey.Gamepad_LeftTriggerAxis] = EKey.Gamepad_LeftTrigger,
		[EKey.Gamepad_RightTriggerAxis] = EKey.Gamepad_RightTrigger
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int> actionNameToButtonTypeMap = new Dictionary<string, int>
	{
		["载具漂移"] = 1,
		["载具氮气"] = 5,
		["载具子弹跳"] = 6,
		["载具辅助机攻击"] = 4,
		["载具探索工具"] = 7,
		["载具退场技和下车"] = 8,
		["通用交互"] = 104,
		["载具视角切换"] = 101
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, int[]> axisNameToButtonTypeMap = new Dictionary<string, int[]> { ["MotorMoveForward"] = new int[2] { 201, 202 } };

	private static readonly IReadOnlyList<string> initActionNames = new _003C_003Ez__ReadOnlyArray<string>(new string[7] { "载具漂移", "载具氮气", "载具子弹跳", "载具探索工具", "载具退场技和下车", "通用交互", "载具视角切换" });

	[StaticVariableRuleIgnore]
	private static readonly string[] initAxisNames = new string[1] { "MotorMoveForward" };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> mainSecondButtonTypeSet = new HashSet<int> { 1, 5, 6, 8, 7, 104, 101, 201, 202 };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> subButtonTypeSet = new HashSet<int> { 1, 5, 6, 8, 7, 104, 101, 201, 202 };

	private static readonly IReadOnlyList<string> musicActionNames = new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "载具音乐上一首", "载具音乐下一首", "载具音乐播放暂停" });

	private readonly List<string> AllActionNameList = new List<string>();

	public readonly HashSet<string> AllowChangeKeyReasonSet = new HashSet<string>();

	private readonly HashSet<EGamepadChangeKeyReason> ChangeKeyReasonSet = new HashSet<EGamepadChangeKeyReason>();

	private readonly Dictionary<string, string> ButtonKeyToActionNameMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> CombinationKeyToActionNameMap = new Dictionary<string, string>();

	private readonly Dictionary<string, SkillButtonAxisKey> ButtonKeyToAxisKeyMap = new Dictionary<string, SkillButtonAxisKey>();

	private bool IsPressCombineButton;

	public bool IsShowCombineButton;

	private bool ChangeKeyActionInMenuView;

	private readonly bool LockRefresh;

	public bool ShootEnable;

	public int CurStateTagId;

	public List<int>? StateButtonTypeList;

	private readonly Dictionary<EInputAxis, float> InputAxisMap = new Dictionary<EInputAxis, float>();

	public List<string> MusicSubKeyList = new List<string>();

	public override void Init()
	{
		GamepadDataType = ESkillButtonGamepadDataType.Motorcycle;
		IsPressCombineButton = false;
		InitAllActionNameList();
		InitGamepadIcon();
		SwitchInteractData.Init(ESkillButtonGamepadDataType.Motorcycle, "载具探索工具");
		RefreshBaseConfigByUserSetting();
		RefreshSwitchInteractOpen(isInit: true);
		RefreshButtonData();
	}

	public override void Clear()
	{
		ControlCameraByMoveAxis = false;
		ClearInputAxis();
	}

	private void InitAllActionNameList()
	{
		foreach (string key in actionNameToButtonTypeMap.Keys)
		{
			AllActionNameList.Add(key);
		}
	}

	public override IReadOnlyList<string> GetAllActionNameList()
	{
		return AllActionNameList;
	}

	public override IReadOnlyList<string> GetAllAxisNameList()
	{
		return initAxisNames;
	}

	private void InitGamepadIcon()
	{
		NoneIcon = UiResourceConfig.Instance.GetResourcePath("SP_IconXboxNoneIcon");
	}

	public override void RefreshBaseConfigByUserSetting()
	{
		CombineButtonKey = EKey.Gamepad_LeftShoulder;
		ButtonKeyList.Clear();
		string[] array = mainKeys;
		foreach (string item in array)
		{
			ButtonKeyList.Add(item);
		}
		array = dPadKeys;
		foreach (string item2 in array)
		{
			ButtonKeyList.Add(item2);
		}
		array = subKeys;
		foreach (string text in array)
		{
			if (!(text == CombineButtonKey))
			{
				ButtonKeyList.Add(text);
			}
		}
		ButtonKeyList.Add(EKey.Gamepad_RightThumbstick);
		ButtonKeyToActionNameMap.Clear();
		foreach (string initActionName in initActionNames)
		{
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(initActionName);
			if (actionBinding == null)
			{
				continue;
			}
			List<string> list = new List<string>();
			actionBinding.GetKeyNameList(list);
			if (list == null || list.Count == 0)
			{
				continue;
			}
			foreach (string item3 in list)
			{
				if (ButtonKeyList.Contains(item3))
				{
					ButtonKeyToActionNameMap[item3] = initActionName;
				}
			}
		}
		CombinationKeyToActionNameMap.Clear();
		foreach (string initActionName2 in initActionNames)
		{
			InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(initActionName2);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName.GetKeyMap(dictionary);
			foreach (KeyValuePair<string, string> item4 in dictionary)
			{
				string key = item4.Key;
				string value = item4.Value;
				if (!(key != CombineButtonKey) && ButtonKeyList.Contains(value))
				{
					CombinationKeyToActionNameMap[value] = initActionName2;
				}
			}
		}
		ButtonKeyToAxisKeyMap.Clear();
		array = initAxisNames;
		foreach (string axisName in array)
		{
			InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
			if (axisBinding == null)
			{
				continue;
			}
			for (int j = 0; j < 2; j++)
			{
				InputAxisKey gamepadKeyByIndex = axisBinding.GetGamepadKeyByIndex(j);
				if (gamepadKeyByIndex != null)
				{
					string valueOrDefault = axisToActionKey.GetValueOrDefault(gamepadKeyByIndex.KeyName, gamepadKeyByIndex.KeyName);
					if (!string.IsNullOrEmpty(valueOrDefault) && ButtonKeyList.Contains(valueOrDefault))
					{
						ButtonKeyToAxisKeyMap[valueOrDefault] = new SkillButtonAxisKey
						{
							AxisName = axisName,
							KeyName = valueOrDefault,
							Scale = gamepadKeyByIndex.Scale
						};
					}
				}
			}
		}
		RefreshRouletteKey();
		RefreshMusicKey();
		RefreshSkillButtonTypeList();
		RefreshCombineButtonVisible();
	}

	private void RefreshRouletteKey()
	{
		RouletteKey = null;
		RouletteMainKey = null;
		RouletteSecondKey = null;
		string actionName = "幻象探索选择界面";
		IReadOnlyList<string> readOnlyList = InputSettingsManager.Instance.GetActionBinding(actionName)?.GetGamepadKeyNameListReadonly();
		if (readOnlyList != null && readOnlyList.Count > 0 && readOnlyList[0] != EKey.Gamepad_Invalid)
		{
			RouletteKey = readOnlyList[0];
			return;
		}
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(actionName);
		if (combinationActionBindingByActionName == null || !combinationActionBindingByActionName.HasGamepadCombinationAction())
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		combinationActionBindingByActionName.GetGamepadKeyNameMap(dictionary);
		using Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<string, string> current = enumerator.Current;
			RouletteMainKey = current.Key;
			RouletteSecondKey = current.Value;
		}
	}

	private void RefreshMusicKey()
	{
		MusicSubKeyList.Clear();
		foreach (string musicActionName in musicActionNames)
		{
			InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(musicActionName);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName.GetKeyMap(dictionary);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				string key = item.Key;
				string value = item.Value;
				if (!(key != CombineButtonKey))
				{
					MusicSubKeyList.Add(value);
					if (ButtonKeyList.Contains(value))
					{
						CombinationKeyToActionNameMap[value] = musicActionName;
					}
				}
			}
		}
	}

	private void RefreshSkillButtonTypeList()
	{
		Array.Resize(ref MainSkillButtonTypeList, 4);
		Array.Resize(ref MainSkillCombineButtonTypeList, 4);
		for (int i = 0; i < 4; i++)
		{
			MainSkillButtonTypeList[i] = (int)GetNormalSkillButtonTypeByIndex(i, isPressCombineButton: false);
			MainSkillCombineButtonTypeList[i] = (int)GetNormalSkillButtonTypeByIndex(i, isPressCombineButton: true);
		}
		Array.Resize(ref DpadSkillButtonTypeList, 4);
		Array.Resize(ref DpadSkillCombineButtonTypeList, 4);
		for (int j = 0; j < 4; j++)
		{
			DpadSkillButtonTypeList[j] = (int)GetNormalSkillButtonTypeByIndex(4 + j, isPressCombineButton: false);
			DpadSkillCombineButtonTypeList[j] = (int)GetNormalSkillButtonTypeByIndex(4 + j, isPressCombineButton: true);
		}
		Array.Resize(ref SubSkillButtonTypeList, 3);
		Array.Resize(ref SubSkillCombineButtonTypeList, 3);
		for (int k = 0; k < 3; k++)
		{
			SubSkillButtonTypeList[k] = (int)GetNormalSkillButtonTypeByIndex(8 + k, isPressCombineButton: false);
			SubSkillCombineButtonTypeList[k] = (int)GetNormalSkillButtonTypeByIndex(8 + k, isPressCombineButton: true);
		}
	}

	private void RefreshCombineButtonVisible()
	{
		int[] mainSkillCombineButtonTypeList = MainSkillCombineButtonTypeList;
		for (int i = 0; i < mainSkillCombineButtonTypeList.Length; i++)
		{
			if (mainSkillCombineButtonTypeList[i] != 0)
			{
				IsShowCombineButton = true;
				return;
			}
		}
		mainSkillCombineButtonTypeList = SubSkillCombineButtonTypeList;
		for (int i = 0; i < mainSkillCombineButtonTypeList.Length; i++)
		{
			if (mainSkillCombineButtonTypeList[i] != 0)
			{
				IsShowCombineButton = true;
				return;
			}
		}
		IsShowCombineButton = false;
	}

	private ESkillButtonType GetNormalSkillButtonTypeByIndex(int index, bool isPressCombineButton)
	{
		string value = null;
		string key = ButtonKeyList[index];
		if (isPressCombineButton)
		{
			CombinationKeyToActionNameMap.TryGetValue(key, out value);
		}
		else
		{
			ButtonKeyToActionNameMap.TryGetValue(key, out value);
		}
		if (!string.IsNullOrEmpty(value))
		{
			if (actionNameToButtonTypeMap.TryGetValue(value, out var value2))
			{
				return (ESkillButtonType)value2;
			}
			return ESkillButtonType.None;
		}
		if (!isPressCombineButton && ButtonKeyToAxisKeyMap.TryGetValue(key, out SkillButtonAxisKey value3) && value3 != null && axisNameToButtonTypeMap.TryGetValue(value3.AxisName, out int[] value4) && value4 != null)
		{
			if (value3.Scale != 1f)
			{
				return (ESkillButtonType)value4[1];
			}
			return (ESkillButtonType)value4[0];
		}
		return ESkillButtonType.None;
	}

	public override void RefreshSwitchInteractOpen(bool isInit = false)
	{
		SwitchInteractData.RefreshSwitchInteractOpen(isInit);
	}

	public override bool RefreshButtonData()
	{
		RefreshStateByTag();
		List<int?> curButtonTypeList = CurButtonTypeList;
		CurButtonTypeList = LastButtonTypeList;
		LastButtonTypeList = curButtonTypeList;
		CurButtonTypeList.Clear();
		if (!IsPressCombineButton)
		{
			for (int i = 0; i < 4; i++)
			{
				CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillButtonTypeList, i));
			}
			for (int j = 0; j < 4; j++)
			{
				CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillCombineButtonTypeList, j, isSecondButton: true));
			}
			for (int k = 0; k < 4; k++)
			{
				CurButtonTypeList.Add(GetButtonTypeByIndex(DpadSkillButtonTypeList, k));
			}
			for (int l = 0; l < 3; l++)
			{
				PushSubSkillButton(SubSkillButtonTypeList[l]);
			}
			CurButtonTypeList.Add(null);
		}
		else
		{
			for (int m = 0; m < 4; m++)
			{
				int? buttonTypeByIndex = GetButtonTypeByIndex(MainSkillCombineButtonTypeList, m);
				if (MainSkillCombineButtonTypeList[m] != 0)
				{
					CurButtonTypeList.Add(buttonTypeByIndex);
				}
				else
				{
					CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillButtonTypeList, m));
				}
			}
			for (int n = 0; n < 4; n++)
			{
				CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillCombineButtonTypeList, n, isSecondButton: true));
			}
			for (int num = 0; num < 4; num++)
			{
				int? buttonTypeByIndex2 = GetButtonTypeByIndex(DpadSkillCombineButtonTypeList, num);
				if (DpadSkillCombineButtonTypeList[num] != 0)
				{
					CurButtonTypeList.Add(buttonTypeByIndex2);
				}
				else
				{
					CurButtonTypeList.Add(GetButtonTypeByIndex(DpadSkillButtonTypeList, num));
				}
			}
			for (int num2 = 0; num2 < 3; num2++)
			{
				PushSubSkillButton(SubSkillCombineButtonTypeList[num2]);
			}
		}
		if (ShootEnable)
		{
			int num3 = CurButtonTypeList.IndexOf(1);
			if (num3 != -1)
			{
				CurButtonTypeList[num3] = 4;
			}
		}
		int count = CurButtonTypeList.Count;
		if (count != LastButtonTypeList.Count)
		{
			return true;
		}
		for (int num4 = 0; num4 < count; num4++)
		{
			if (CurButtonTypeList[num4] != LastButtonTypeList[num4])
			{
				return true;
			}
		}
		return false;
	}

	private int? GetButtonTypeByIndex(int[] buttonTypeList, int index, bool isSecondButton = false)
	{
		int num = buttonTypeList[index];
		if ((num == 101 || CheckSkillButtonVisibleByButtonType(num) == true) && CheckSkillButtonVisibleByState(num, isSecondButton))
		{
			return num;
		}
		return 0;
	}

	private bool CheckSkillButtonVisibleByState(int buttonType, bool isSecondButton = false)
	{
		if (CurStateTagId != 0 && StateButtonTypeList != null && !StateButtonTypeList.Contains(buttonType))
		{
			return false;
		}
		if (isSecondButton && !mainSecondButtonTypeSet.Contains(buttonType))
		{
			return false;
		}
		return true;
	}

	private bool? CheckSkillButtonVisibleByButtonType(int buttonType)
	{
		if (buttonType == 0)
		{
			return false;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		SkillButtonData skillButtonData = instance?.GetSkillButtonDataByButton((ESkillButtonType)buttonType);
		if (skillButtonData != null)
		{
			return skillButtonData.IsVisible();
		}
		return (instance?.GetBehaviorButtonDataByButton((EBehaviorType)buttonType))?.IsVisible();
	}

	private void PushSubSkillButton(int buttonType)
	{
		if (CurStateTagId != 0)
		{
			if (!CheckSkillButtonVisibleByState(buttonType))
			{
				CurButtonTypeList.Add(null);
			}
			else
			{
				CurButtonTypeList.Add(buttonType);
			}
		}
		else if (!subButtonTypeSet.Contains(buttonType))
		{
			CurButtonTypeList.Add(null);
		}
		else
		{
			CurButtonTypeList.Add(buttonType);
		}
	}

	private void RefreshStateByTag()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		BaseTagComponent baseTagComponent = ((Entity)getCurrentEntity.Entity).CheckGetComponent<BaseTagComponent>();
		ShootEnable = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.移动端浮游炮攻击按钮"]);
		CurStateTagId = 0;
		StateButtonTypeList = null;
		SkillButtonIndexData curSkillButtonIndexData = SkillButtonUiModel.Instance.CurSkillButtonIndexData;
		if (curSkillButtonIndexData == null)
		{
			return;
		}
		foreach (SkillButtonIndex buttonIndexConfig in curSkillButtonIndexData.ButtonIndexConfigList)
		{
			SkillButtonIndex current = buttonIndexConfig;
			foreach (DicIntIntArray item in current.GamepadButtonTypeMapIter())
			{
				DicIntIntArray current2 = item;
				int key = current2.Key;
				IntArray value = current2.Value.Value;
				if (baseTagComponent.HasTag(key))
				{
					CurStateTagId = key;
					StateButtonTypeList = new List<int>();
					for (int i = 0; i < value.ArrayIntLength; i++)
					{
						StateButtonTypeList.Add(value.ArrayInt(i));
					}
					return;
				}
			}
		}
	}

	public override int GetButtonTypeByActionName(string actionName)
	{
		if (!actionNameToButtonTypeMap.TryGetValue(actionName, out var value))
		{
			return 0;
		}
		return value;
	}

	public override int GetButtonTypeByAxisName(string axisName, float value)
	{
		if (axisNameToButtonTypeMap.TryGetValue(axisName, out int[] value2) && value2 != null)
		{
			if (!(value > 0f))
			{
				return value2[1];
			}
			return value2[0];
		}
		return 0;
	}

	public override void SetIsPressCombineButton(bool value)
	{
		if (IsPressCombineButton != value)
		{
			IsPressCombineButton = value;
			RefreshButtonData();
		}
	}

	public override bool GetIsPressCombineButton()
	{
		return IsPressCombineButton;
	}

	public BehaviorButtonData? GetBehaviorButtonDataByButtonType(EBehaviorType buttonType)
	{
		return SkillButtonUiModel.Instance.GetBehaviorButtonDataByButton(buttonType);
	}

	public override void RefreshSkillButtonData(ESkillButtonRefreshReason refreshReason)
	{
		if (refreshReason == ESkillButtonRefreshReason.ChangeRole)
		{
			RefreshButtonData();
			RefreshInteractBehaviorData();
		}
	}

	public override void RefreshInteractBehaviorData()
	{
		BehaviorButtonData behaviorButtonDataByButtonType = GetBehaviorButtonDataByButtonType(EBehaviorType.Interact);
		if (behaviorButtonDataByButtonType != null)
		{
			bool flag = UiManager.Instance.IsViewOpen(EUiViewName.InteractionHintView);
			behaviorButtonDataByButtonType.SetEnable(flag);
			SwitchInteractData.SetInteractExist(flag, EGamepadInteractExistReason.InteractView);
		}
	}

	public override void OnActionKeyChanged(string actionName)
	{
		if (actionName == "幻象探索选择界面")
		{
			RefreshRouletteKey();
			EventSystem.Instance.Emit(EEventName.BattleUiRouletteKeyChanged);
		}
		else
		{
			if (AllowChangeKeyReasonSet.Count > 0)
			{
				return;
			}
			if (ChangeKeyReasonSet.Count > 0)
			{
				if (ChangeKeyActionInMenuView)
				{
					return;
				}
				bool flag = false;
				for (int i = 0; i < initActionNames.Count; i++)
				{
					if (initActionNames[i] == actionName)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					ChangeKeyActionInMenuView = true;
				}
			}
			else
			{
				if (LockRefresh)
				{
					return;
				}
				bool flag2 = false;
				for (int j = 0; j < initActionNames.Count; j++)
				{
					if (initActionNames[j] == actionName)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "在未知情况下触发了改键", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
	}

	public override void AddChangeKeyReason(EGamepadChangeKeyReason reason)
	{
		ChangeKeyReasonSet.Add(reason);
	}

	public override void RemoveChangeKeyReason(EGamepadChangeKeyReason reason)
	{
		ChangeKeyReasonSet.Remove(reason);
		if (ChangeKeyReasonSet.Count == 0)
		{
			if (ChangeKeyActionInMenuView)
			{
				ChangeKeyActionInMenuView = false;
				RefreshBaseConfigByUserSetting();
			}
			RefreshButtonData();
			if (Info.Instance.IsInGamepad())
			{
				SkillButtonUiModel.Instance?.GetCurSkillButtonEntityData()?.RefreshSkillButtonData(ESkillButtonRefreshReason.GamepadRefreshKeyAction);
			}
		}
	}

	public override void ForceRefreshBaseConfigOnRemoveReason()
	{
		ChangeKeyActionInMenuView = true;
	}

	public override void AddAllowChangeKeyReason(string reason)
	{
		AllowChangeKeyReasonSet.Add(reason);
	}

	public override void RemoveAllowChangeKeyReason(string reason)
	{
		AllowChangeKeyReasonSet.Remove(reason);
	}

	public override void CacheInputAxis(in EInputAxis axis, float value)
	{
		InputAxisMap[axis] = value;
	}

	public override float GetInputAxis(in EInputAxis axis)
	{
		return InputAxisMap.GetValueOrDefault(axis, 0f);
	}

	public override void ClearInputAxis()
	{
		InputAxisMap.Clear();
	}
}
