using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefensePsFeedbackManager : IStaticVariableResetter
{
	private static bool IsInCombinationKey;

	static TrapDefensePsFeedbackManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsInCombinationKey = false;
	}

	public static void ResetStaticDefaultValue()
	{
		IsInCombinationKey = false;
	}

	public static void Initialize()
	{
		AddEvent();
	}

	public static void Clear()
	{
		RemoveEvent();
		StopFeedback();
	}

	public static void TryRefreshFeedback()
	{
		if (!CheckFeedbackCondition())
		{
			StopFeedback();
		}
		else
		{
			RefreshFeedback();
		}
	}

	private static void AddEvent()
	{
		EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		EventSystem.Instance.Add<KeySettingRowData, EInputControllerType>(EEventName.OnCommonKeySettingKeyChange, OnCommonKeySettingKeyChange);
		EventSystem.Instance.Add(EEventName.RefreshTrapDefensePsFeedback, (Action)RefreshTrapDefensePsFeedback);
		InputDistributeController.Instance.BindAction("组合主键", OnInputCombineButton);
	}

	private static void RemoveEvent()
	{
		EventSystem.Instance.Remove<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnInputDistributeTagChanged);
		EventSystem.Instance.Remove<KeySettingRowData, EInputControllerType>(EEventName.OnCommonKeySettingKeyChange, OnCommonKeySettingKeyChange);
		EventSystem.Instance.Remove(EEventName.RefreshTrapDefensePsFeedback, (Action)RefreshTrapDefensePsFeedback);
		InputDistributeController.Instance.UnBindAction("组合主键", OnInputCombineButton);
	}

	private static void OnInputDistributeTagChanged(IReadOnlyList<InputDistributeTag> inputDistributeTags)
	{
		TryRefreshFeedback();
	}

	private static void RefreshTrapDefensePsFeedback()
	{
		TryRefreshFeedback();
	}

	private static void OnCommonKeySettingKeyChange(KeySettingRowData keyData, EInputControllerType inputControllerType)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GamepadConfig.Instance?.GetPsFeedbackReason(EGamepadPsFeedbackReason.TrapDefense.ToString());
		string actionOrAxisName = keyData.GetActionOrAxisName();
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			PsFeedback valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.ActionName;
		}
		if (actionOrAxisName == (string?)obj && inputControllerType == EInputControllerType.Gamepad)
		{
			TryRefreshFeedback();
		}
	}

	private static void OnInputCombineButton(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		IsInCombinationKey = actionType == InputDistributeDefine.EActionType.Press;
		TryRefreshFeedback();
	}

	private static bool CheckInputDistribute()
	{
		return InputDistributeModel.Instance.IsTagMatchAnyCurrentInputTag("FightInputRoot");
	}

	private static bool CheckFeedbackCondition()
	{
		if (!CheckInputDistribute())
		{
			return false;
		}
		if (!TowerDefensePlayerController.IsPlayerFollowerEnabled())
		{
			return false;
		}
		if (IsInCombinationKey)
		{
			return false;
		}
		if (TowerDefensePlayerController.Model.FollowerState != TDPlayerDefine.EFollowerState.CDReady)
		{
			return false;
		}
		return true;
	}

	private static string? GetDefaultFeedback()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int? currentFollowerProxyId = TowerDefensePlayerController.Model.CurrentFollowerProxyId;
		if ((!currentFollowerProxyId.HasValue || currentFollowerProxyId.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		Nullable auxiliaryById = TrapDefenseConfig.Instance.GetAuxiliaryById(currentFollowerProxyId.Value);
		if (!auxiliaryById.HasValue)
		{
			return null;
		}
		TrapDefenseConfig instance = TrapDefenseConfig.Instance;
		TrapDefenseAuxiliary value = auxiliaryById.Value;
		Nullable auxiliaryTypeById = instance.GetAuxiliaryTypeById(value.AuxiliaryType);
		if (!auxiliaryTypeById.HasValue)
		{
			return null;
		}
		TrapDefenseAuxiliaryType value2 = auxiliaryTypeById.Value;
		return value2.PsFeedbackId;
	}

	private static void RefreshFeedback()
	{
		int? currentFollowerProxyId = TowerDefensePlayerController.Model.CurrentFollowerProxyId;
		if ((currentFollowerProxyId.HasValue && currentFollowerProxyId.GetValueOrDefault() != 0) || 1 == 0)
		{
			string text = TowerDefensePlayerController.Model.PsFeedbackId;
			if (string.IsNullOrEmpty(text))
			{
				text = GetDefaultFeedback();
			}
			if (string.IsNullOrEmpty(text))
			{
				StopFeedback();
			}
			else
			{
				GamepadController.Instance.TryAddFeedbackReason(EGamepadPsFeedbackReason.TrapDefense, text);
			}
		}
	}

	private static void StopFeedback()
	{
		GamepadController.Instance.RemoveFeedbackReason(EGamepadPsFeedbackReason.TrapDefense);
	}
}
