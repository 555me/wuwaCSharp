using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonUiGamepadData : SkillButtonUiGamepadDataBase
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
	private static readonly Dictionary<string, int> actionNameToButtonTypeMap = new Dictionary<string, int>
	{
		["跳跃"] = 1,
		["攀爬"] = 2,
		["攻击"] = 4,
		["闪避"] = 5,
		["技能1"] = 6,
		["幻象1"] = 7,
		["大招"] = 8,
		["幻象2"] = 9,
		["瞄准"] = 101,
		["通用交互"] = 104,
		["任务追踪"] = 105,
		["机甲特技"] = 204,
		["机甲闪避"] = 5,
		["机甲普攻"] = 4,
		["机甲跳跃"] = 1,
		["机甲技能"] = 6,
		["机甲大招"] = 8,
		["机甲探索工具"] = 7,
		["机甲飞行"] = 9
	};

	[StaticVariableRuleIgnore]
	private static readonly string[] initActionNames = new string[17]
	{
		"跳跃", "攻击", "闪避", "技能1", "幻象1", "大招", "幻象2", "瞄准", "通用交互", "机甲特技",
		"机甲闪避", "机甲普攻", "机甲跳跃", "机甲技能", "机甲大招", "机甲探索工具", "机甲飞行"
	};

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> mainSecondButtonTypeSet = new HashSet<int> { 1, 2, 4, 6, 8, 7, 9, 101, 104 };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> subButtonTypeSet = new HashSet<int> { 1, 2, 4, 6, 8, 7, 9, 11, 101, 104 };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> mechaExtraButtonTypeSet = new HashSet<int> { 5, 204 };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<string> mechaOverriddenActionNameSet = new HashSet<string> { "跳跃", "攻击", "闪避", "技能1", "幻象1", "大招", "幻象2", "瞄准" };

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> phantomRoleButtonTypeSet = new HashSet<int> { 101, 104 };

	private static readonly IReadOnlyList<string> musicActionNames = new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "载具音乐上一首", "载具音乐下一首", "载具音乐播放暂停" });

	private readonly List<string> AllActionNameList = new List<string>();

	public readonly HashSet<string> AllowChangeKeyReasonSet = new HashSet<string>();

	private readonly HashSet<EGamepadChangeKeyReason> ChangeKeyReasonSet = new HashSet<EGamepadChangeKeyReason>();

	private readonly Dictionary<string, string> ButtonKeyToActionNameMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> CombinationKeyToActionNameMap = new Dictionary<string, string>();

	private int KeyRightTriggerIndex = 1;

	private string? ChangeSkillActionName;

	private List<string>? ChangeSkillAimKeys;

	private List<string>? AttackActionNormalKeys;

	private List<string>? AttackActionAimKeys;

	private List<string>? ClimbActionNormalKeys;

	private bool IsPressCombineButton;

	public bool IsShowCombineButton;

	private bool IsFollowerAiming;

	private bool IsAimActionKeys;

	private bool ChangeKeyActionInMenuView;

	private bool LockRefresh;

	public bool Climbing;

	public int CurStateTagId;

	public List<int>? StateButtonTypeList;

	public bool IsPhantomRole;

	public bool IsMechaRole;

	public List<string> MusicSubKeyList = new List<string>();

	public int[]? PhantomRoleButtonTypeList;

	private readonly Dictionary<EInputAxis, float> InputAxisMap = new Dictionary<EInputAxis, float>();

	public override void Init()
	{
		GamepadDataType = ESkillButtonGamepadDataType.Normal;
		IsPressCombineButton = false;
		InitAllActionNameList();
		InitGamepadIcon();
		SwitchInteractData.Init(ESkillButtonGamepadDataType.Normal, "幻象1");
		RefreshBaseConfigByUserSetting();
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			RefreshIsPhantomRole();
			RefreshFollowerAiming();
			ChangeSkillOnAimStateChange();
		}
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
		AllActionNameList.Clear();
		foreach (string key in actionNameToButtonTypeMap.Keys)
		{
			AllActionNameList.Add(key);
		}
		AllActionNameList.Add("手柄主攻击");
		AllActionNameList.Add("手柄副攻击");
	}

	public override IReadOnlyList<string> GetAllActionNameList()
	{
		return AllActionNameList;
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
				if (text == EKey.Gamepad_RightTrigger)
				{
					KeyRightTriggerIndex = ButtonKeyList.Count - 4 - 4;
				}
				ButtonKeyList.Add(text);
			}
		}
		ButtonKeyList.Add(EKey.Gamepad_RightThumbstick);
		ChangeSkillActionName = null;
		ChangeSkillAimKeys = null;
		AttackActionNormalKeys = null;
		AttackActionAimKeys = null;
		ButtonKeyToActionNameMap.Clear();
		bool flag = InputBindingDefine.IsMechaBindingType(InputSettingsManager.Instance.CurrentBindingType);
		array = initActionNames;
		foreach (string text2 in array)
		{
			if (!flag && InputBindingDefine.IsMechaExclusiveAction(text2))
			{
				continue;
			}
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(text2);
			if (actionBinding == null)
			{
				continue;
			}
			List<string> list = new List<string>();
			actionBinding.GetKeyNameList(list);
			if (list.Count == 0)
			{
				continue;
			}
			bool flag2 = flag && mechaOverriddenActionNameSet.Contains(text2);
			foreach (string item3 in list)
			{
				if (ButtonKeyList.Contains(item3))
				{
					if (!flag2)
					{
						ButtonKeyToActionNameMap[item3] = text2;
					}
					if (item3 == EKey.Gamepad_RightTrigger)
					{
						ChangeSkillActionName = text2;
						ChangeSkillAimKeys = list;
						List<string> list2 = new List<string>(ChangeSkillAimKeys);
						list2.RemoveAt(list2.IndexOf(item3));
						list2.Add(EKey.Gamepad_RightThumbstick);
						ChangeSkillAimKeys = list2;
					}
				}
			}
			if (text2 == "攻击")
			{
				AttackActionNormalKeys = list;
				AttackActionAimKeys = AttackActionNormalKeys;
				List<string> attackActionAimKeys = AttackActionAimKeys;
				int num = 1 + attackActionAimKeys.Count;
				List<string> list3 = new List<string>(num);
				CollectionsMarshal.SetCount(list3, num);
				Span<string> span = CollectionsMarshal.AsSpan(list3);
				int num2 = 0;
				Span<string> span2 = CollectionsMarshal.AsSpan(attackActionAimKeys);
				span2.CopyTo(span.Slice(num2, span2.Length));
				num2 += span2.Length;
				span[num2] = EKey.Gamepad_RightTrigger;
				List<string> attackActionAimKeys2 = list3;
				AttackActionAimKeys = attackActionAimKeys2;
			}
		}
		if (ChangeSkillActionName == "攻击")
		{
			InputActionBinding? actionBinding2 = InputSettingsManager.Instance.GetActionBinding("攀爬");
			List<string> list4 = new List<string>();
			actionBinding2?.GetKeyNameList(list4);
			ClimbActionNormalKeys = list4;
		}
		else
		{
			ClimbActionNormalKeys = null;
		}
		CombinationKeyToActionNameMap.Clear();
		array = initActionNames;
		foreach (string text3 in array)
		{
			if ((!flag && InputBindingDefine.IsMechaExclusiveAction(text3)) || (flag && mechaOverriddenActionNameSet.Contains(text3)))
			{
				continue;
			}
			InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(text3);
			if (combinationActionBindingByActionName == null)
			{
				continue;
			}
			IReadOnlyDictionary<string, string> keyMap = combinationActionBindingByActionName.GetKeyMap();
			if (keyMap == null)
			{
				continue;
			}
			foreach (var (text6, text7) in keyMap)
			{
				if (!(text6 != CombineButtonKey) && ButtonKeyList.Contains(text7))
				{
					CombinationKeyToActionNameMap[text7] = text3;
				}
			}
		}
		RefreshGamepadMainAttackKey();
		RefreshRouletteKey();
		RefreshMusicKey();
		RefreshSkillButtonTypeList();
		RefreshCombineButtonVisible();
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
			var (rouletteMainKey, rouletteSecondKey) = enumerator.Current;
			RouletteMainKey = rouletteMainKey;
			RouletteSecondKey = rouletteSecondKey;
		}
	}

	private void RefreshGamepadMainAttackKey()
	{
		InputActionBinding? actionBinding = InputSettingsManager.Instance.GetActionBinding("手柄主攻击");
		InputActionBinding actionBinding2 = InputSettingsManager.Instance.GetActionBinding("攻击");
		IReadOnlyList<string> keyNameListA = actionBinding?.GetGamepadKeyNameList();
		IReadOnlyList<string> readOnlyList = actionBinding2?.GetGamepadKeyNameList();
		if (!CheckKeyNameListEqual(keyNameListA, readOnlyList))
		{
			List<string> list = new List<string>();
			if (readOnlyList != null)
			{
				list.AddRange(readOnlyList);
			}
			InputSettingsManager.Instance.SetActionKeys("手柄主攻击", list);
		}
		InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName("手柄主攻击");
		InputCombinationActionBinding combinationActionBindingByActionName2 = InputSettingsManager.Instance.GetCombinationActionBindingByActionName("攻击");
		IReadOnlyDictionary<string, string> readOnlyDictionary = combinationActionBindingByActionName?.GetGamepadKeyNameMap();
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = combinationActionBindingByActionName2?.GetGamepadKeyNameMap();
		if (CheckKeyNameMapEqual(readOnlyDictionary, readOnlyDictionary2))
		{
			return;
		}
		string value;
		string key;
		if (readOnlyDictionary != null)
		{
			foreach (KeyValuePair<string, string> item in readOnlyDictionary)
			{
				item.Deconstruct(out value, out key);
				string mainKeyName = value;
				string secondaryKeyName = key;
				EInputBindingType currentBindingType = combinationActionBindingByActionName.CurrentBindingType;
				InputSettingsManager.Instance.RemoveCombinationActionKeyMap("手柄主攻击", mainKeyName, secondaryKeyName, currentBindingType);
			}
		}
		if (readOnlyDictionary2 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item2 in readOnlyDictionary2)
		{
			item2.Deconstruct(out key, out value);
			string mainKeyName2 = key;
			string secondaryKeyName2 = value;
			EInputBindingType currentBindingType2 = combinationActionBindingByActionName2.CurrentBindingType;
			InputSettingsManager.Instance.AddCombinationActionKeyMap("手柄主攻击", mainKeyName2, secondaryKeyName2, currentBindingType2);
		}
	}

	private bool CheckKeyNameListEqual(IReadOnlyList<string>? keyNameListA, IReadOnlyList<string>? keyNameListB)
	{
		if (keyNameListA == keyNameListB)
		{
			return true;
		}
		if (keyNameListA == null || keyNameListB == null)
		{
			return false;
		}
		if (keyNameListA.Count != keyNameListB.Count)
		{
			return false;
		}
		for (int i = 0; i < keyNameListA.Count; i++)
		{
			if (keyNameListA[i] != keyNameListB[i])
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckKeyNameMapEqual(IReadOnlyDictionary<string, string>? keyNameMapA, IReadOnlyDictionary<string, string>? keyNameMapB)
	{
		if (keyNameMapA == keyNameMapB)
		{
			return true;
		}
		if (keyNameMapA == null || keyNameMapB == null)
		{
			return false;
		}
		if (keyNameMapA.Count != keyNameMapB.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> item in keyNameMapA)
		{
			string key = item.Key;
			string value = item.Value;
			if (!keyNameMapB.TryGetValue(key, out string value2) || value2 != value)
			{
				return false;
			}
		}
		return true;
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
		Array.Resize(ref SubAimSkillButtonTypeList, 4);
		for (int l = 0; l < 3; l++)
		{
			SubAimSkillButtonTypeList[l] = SubSkillButtonTypeList[l];
		}
		SubAimSkillButtonTypeList[KeyRightTriggerIndex] = 11;
		SubAimSkillButtonTypeList[3] = SubSkillButtonTypeList[KeyRightTriggerIndex];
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
		string key = ButtonKeyList[index];
		string value;
		if (isPressCombineButton)
		{
			CombinationKeyToActionNameMap.TryGetValue(key, out value);
		}
		else
		{
			ButtonKeyToActionNameMap.TryGetValue(key, out value);
		}
		if (string.IsNullOrEmpty(value))
		{
			return ESkillButtonType.None;
		}
		if (!actionNameToButtonTypeMap.TryGetValue(value, out var value2))
		{
			return ESkillButtonType.None;
		}
		return (ESkillButtonType)value2;
	}

	public override void RefreshSwitchInteractOpen(bool isInit = false)
	{
		SwitchInteractData.RefreshSwitchInteractOpen(isInit);
	}

	public override bool RefreshButtonData()
	{
		RefreshStateByTag();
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
			if (!IsAimActionKeys)
			{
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
					if (!IsPressCombineButton || SubAimSkillButtonTypeList[m] != 11)
					{
						PushSubSkillButton(SubAimSkillButtonTypeList[m]);
					}
				}
			}
		}
		else
		{
			for (int n = 0; n < 4; n++)
			{
				int? buttonTypeByIndex = GetButtonTypeByIndex(MainSkillCombineButtonTypeList, n);
				if (MainSkillCombineButtonTypeList[n] != 0)
				{
					CurButtonTypeList.Add(buttonTypeByIndex);
				}
				else
				{
					CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillButtonTypeList, n));
				}
			}
			for (int num = 0; num < 4; num++)
			{
				CurButtonTypeList.Add(GetButtonTypeByIndex(MainSkillCombineButtonTypeList, num, isSecondButton: true));
			}
			for (int num2 = 0; num2 < 4; num2++)
			{
				int? buttonTypeByIndex2 = GetButtonTypeByIndex(DpadSkillCombineButtonTypeList, num2);
				if (DpadSkillCombineButtonTypeList[num2] != 0)
				{
					CurButtonTypeList.Add(buttonTypeByIndex2);
				}
				else
				{
					CurButtonTypeList.Add(GetButtonTypeByIndex(DpadSkillButtonTypeList, num2));
				}
			}
			for (int num3 = 0; num3 < 3; num3++)
			{
				PushSubSkillButton(SubSkillCombineButtonTypeList[num3]);
			}
		}
		if (Climbing)
		{
			int num4 = CurButtonTypeList.IndexOf(4);
			if (num4 != -1)
			{
				CurButtonTypeList[num4] = 2;
			}
		}
		if (Array.IndexOf(NoLinq.ToArray<int>((IEnumerable<int>)SkillButtonUiModel.Instance.GetButtonTypeList()), 12) >= 0)
		{
			int num5 = CurButtonTypeList.IndexOf(101);
			if (num5 >= 0)
			{
				CurButtonTypeList[num5] = 12;
			}
		}
		return true;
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
		if (IsPhantomRole)
		{
			if (phantomRoleButtonTypeSet.Contains(buttonType) || (PhantomRoleButtonTypeList != null && Array.IndexOf(PhantomRoleButtonTypeList, buttonType) >= 0))
			{
				return true;
			}
			return false;
		}
		if (CurStateTagId != 0 && StateButtonTypeList != null && !StateButtonTypeList.Contains(buttonType))
		{
			return false;
		}
		if (isSecondButton && !mainSecondButtonTypeSet.Contains(buttonType) && !IsMechaExtraButtonVisible(buttonType))
		{
			return false;
		}
		return true;
	}

	private bool IsMechaExtraButtonVisible(int buttonType)
	{
		if (IsMechaRole)
		{
			return mechaExtraButtonTypeSet.Contains(buttonType);
		}
		return false;
	}

	private bool? CheckSkillButtonVisibleByButtonType(int buttonType)
	{
		if (buttonType == 0)
		{
			return false;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton((ESkillButtonType)buttonType);
		if (skillButtonDataByButton != null)
		{
			return skillButtonDataByButton.IsVisible();
		}
		return instance.GetBehaviorButtonDataByButton((EBehaviorType)buttonType)?.IsVisible();
	}

	private void PushSubSkillButton(int buttonType)
	{
		if (IsPhantomRole || CurStateTagId != 0)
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
		else if (!subButtonTypeSet.Contains(buttonType) && !IsMechaExtraButtonVisible(buttonType))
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
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		BaseTagComponent baseTagComponent = ((Entity)getCurrentEntity.Entity).CheckGetComponent<BaseTagComponent>();
		Climbing = baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]);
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

	public override bool IsAim()
	{
		BehaviorButtonData? behaviorButtonDataByButtonType = GetBehaviorButtonDataByButtonType(EBehaviorType.Aim);
		if (behaviorButtonDataByButtonType == null || behaviorButtonDataByButtonType.State != 1)
		{
			return IsFollowerAiming;
		}
		return true;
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
			RefreshIsPhantomRole();
			RefreshFollowerAiming();
			ChangeSkillOnAimStateChange();
			RefreshButtonData();
			RefreshInteractBehaviorData();
		}
	}

	private void RefreshIsPhantomRole()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		IsPhantomRole = false;
		IsMechaRole = false;
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return;
		}
		IsMechaRole = component.IsMecha();
		Nullable roleConfig = component.GetRoleConfig();
		RoleInfo value = roleConfig.Value;
		IsPhantomRole = value.RoleType == 2;
		if (!IsPhantomRole)
		{
			return;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		SkillButtonEntityData? curSkillButtonEntityData = instance.GetCurSkillButtonEntityData();
		object phantomRoleButtonTypeList;
		if (curSkillButtonEntityData == null)
		{
			phantomRoleButtonTypeList = null;
		}
		else
		{
			ref Nullable skillButtonIndexConfig = ref curSkillButtonEntityData.SkillButtonIndexConfig;
			if (!skillButtonIndexConfig.HasValue)
			{
				phantomRoleButtonTypeList = null;
			}
			else
			{
				SkillButtonIndex valueOrDefault = skillButtonIndexConfig.GetValueOrDefault();
				phantomRoleButtonTypeList = valueOrDefault.DesktopButtonTypeList();
			}
		}
		PhantomRoleButtonTypeList = (int[]?)phantomRoleButtonTypeList;
	}

	public override bool RefreshAimState()
	{
		RefreshFollowerAiming();
		if (ChangeSkillOnAimStateChange())
		{
			RefreshButtonData();
			return true;
		}
		return false;
	}

	private bool RefreshFollowerAiming()
	{
		bool followerAiming = BattleUiModel.Instance.FormationData.GetFollowerAiming();
		if (IsFollowerAiming != followerAiming)
		{
			IsFollowerAiming = followerAiming;
			return true;
		}
		return false;
	}

	public bool ChangeSkillOnAimStateChange()
	{
		if (IsAim() == IsAimActionKeys)
		{
			return false;
		}
		ChangeAimActionKeys();
		return true;
	}

	private void ChangeAimActionKeys()
	{
		if (LockRefresh)
		{
			return;
		}
		LockRefresh = true;
		IsAimActionKeys = !IsAimActionKeys;
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)114, "[ChangeAimActionKeys] playerController is null", default(ReadOnlySpan<(string, object)>));
		}
		if (IsAimActionKeys)
		{
			if (ChangeSkillActionName == "攻击")
			{
				if (AttackActionAimKeys != null)
				{
					characterController?.SetActionEnable("攻击", bEnable: false);
					foreach (string attackActionAimKey in AttackActionAimKeys)
					{
						characterController?.SetCustomAction(attackActionAimKey, "攻击");
					}
					characterController?.SetCustomAction(EKey.Gamepad_RightThumbstick, "攻击");
					characterController?.SetActionEnable("攀爬", bEnable: false);
					if (ClimbActionNormalKeys != null)
					{
						foreach (string climbActionNormalKey in ClimbActionNormalKeys)
						{
							if (climbActionNormalKey != EKey.Gamepad_RightTrigger)
							{
								characterController?.SetCustomAction(climbActionNormalKey, "攀爬");
							}
						}
					}
					characterController?.SetCustomAction(EKey.Gamepad_RightThumbstick, "攀爬");
				}
				else
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "攻击输入没有绑定任何按键，瞄准时使RT键生效", default(ReadOnlySpan<(string, object)>));
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(ChangeSkillActionName))
				{
					characterController?.SetActionEnable(ChangeSkillActionName, bEnable: false);
					foreach (string changeSkillAimKey in ChangeSkillAimKeys)
					{
						characterController?.SetCustomAction(changeSkillAimKey, ChangeSkillActionName);
					}
				}
				if (AttackActionAimKeys != null)
				{
					characterController?.SetActionEnable("攻击", bEnable: false);
					foreach (string attackActionAimKey2 in AttackActionAimKeys)
					{
						characterController?.SetCustomAction(attackActionAimKey2, "攻击");
					}
				}
				else
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "攻击输入没有绑定任何按键，瞄准时使RT键生效", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		else if (ChangeSkillActionName == "攻击")
		{
			characterController?.SetActionEnable("攀爬", bEnable: true);
			characterController?.SetActionEnable("攻击", bEnable: true);
			if (AttackActionAimKeys != null)
			{
				foreach (string attackActionAimKey3 in AttackActionAimKeys)
				{
					characterController?.ResetAllCustomAction(attackActionAimKey3);
				}
			}
			if (ClimbActionNormalKeys != null)
			{
				foreach (string climbActionNormalKey2 in ClimbActionNormalKeys)
				{
					if (climbActionNormalKey2 != EKey.Gamepad_RightTrigger)
					{
						characterController?.ResetAllCustomAction(climbActionNormalKey2);
					}
				}
			}
			characterController?.ResetAllCustomAction(EKey.Gamepad_RightThumbstick);
		}
		else
		{
			if (!string.IsNullOrEmpty(ChangeSkillActionName))
			{
				characterController?.SetActionEnable(ChangeSkillActionName, bEnable: true);
				if (ChangeSkillAimKeys != null)
				{
					foreach (string changeSkillAimKey2 in ChangeSkillAimKeys)
					{
						characterController?.ResetAllCustomAction(changeSkillAimKey2);
					}
				}
			}
			characterController?.SetActionEnable("攻击", bEnable: true);
			if (AttackActionAimKeys != null)
			{
				foreach (string attackActionAimKey4 in AttackActionAimKeys)
				{
					characterController?.ResetAllCustomAction(attackActionAimKey4);
				}
			}
		}
		LockRefresh = false;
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
				if (!ChangeKeyActionInMenuView && Array.IndexOf(initActionNames, actionName) >= 0)
				{
					ChangeKeyActionInMenuView = true;
				}
			}
			else if (!LockRefresh && Array.IndexOf(initActionNames, actionName) >= 0)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "在未知情况下触发了改键", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public override void AddChangeKeyReason(EGamepadChangeKeyReason reason)
	{
		if (ChangeKeyReasonSet.Count == 0 && IsAimActionKeys)
		{
			ChangeAimActionKeys();
		}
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
			if (IsAim() != IsAimActionKeys)
			{
				ChangeAimActionKeys();
			}
			RefreshButtonData();
			if (Info.Instance.IsInGamepad())
			{
				SkillButtonUiModel.Instance.GetCurSkillButtonEntityData()?.RefreshSkillButtonData(ESkillButtonRefreshReason.GamepadRefreshKeyAction);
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
