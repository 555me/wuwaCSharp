using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class GamepadSwitchInteractData
{
	public ESkillButtonGamepadDataType GamepadDataType;

	public bool IsSwitchInteractOpen;

	public EGamepadSwitchInteractState State;

	private readonly HashSet<EGamepadInteractExistReason> InteractExistReason = new HashSet<EGamepadInteractExistReason>();

	public int SwitchTime;

	private TimerHandle? SwitchTimer;

	private bool IsPressExplore;

	private string ExploreActionName = "幻象1";

	private string? PressedExploreActionName;

	public void Init(ESkillButtonGamepadDataType gamepadDataType, string exploreActionName)
	{
		GamepadDataType = gamepadDataType;
		ExploreActionName = exploreActionName;
		SwitchTime = ConfigCommonParamById.GetIntConfig("SwitchInteractTime") ?? 500;
	}

	public void SetInteractExist(bool exist, EGamepadInteractExistReason reason)
	{
		if (exist)
		{
			InteractExistReason.Add(reason);
		}
		else
		{
			InteractExistReason.Remove(reason);
		}
		SetHasInteract(InteractExistReason.Count > 0);
	}

	public void RefreshSwitchInteractOpen(bool isInit = false)
	{
		bool gamepadOperationPreferences = MenuModel.Instance.GetGamepadOperationPreferences();
		if (gamepadOperationPreferences != IsSwitchInteractOpen)
		{
			IsSwitchInteractOpen = gamepadOperationPreferences;
			if (!isInit)
			{
				EventSystem.Instance.Emit(EEventName.BattleUiSwitchInteractOpenChanged, gamepadOperationPreferences);
			}
			SetHasInteract(InteractExistReason.Count > 0);
			InputDistributeController.Instance.RefreshInputTag();
		}
	}

	public void InputInteractButton(bool bPress)
	{
		if (bPress)
		{
			if (IsSwitchInteractOpen && Info.Instance.IsInGamepad() && State == EGamepadSwitchInteractState.Explore)
			{
				IsPressExplore = true;
				PressedExploreActionName = GetCurrentExploreActionName();
				InputDistributeController.Instance.InputAction(PressedExploreActionName, bPress: true);
			}
		}
		else if (IsPressExplore)
		{
			IsPressExplore = false;
			string actionName = PressedExploreActionName ?? GetCurrentExploreActionName();
			PressedExploreActionName = null;
			InputDistributeController.Instance.InputAction(actionName, bPress: false);
		}
	}

	private string GetCurrentExploreActionName()
	{
		if (GamepadDataType == ESkillButtonGamepadDataType.Normal && InputBindingDefine.IsMechaBindingType(InputSettingsManager.Instance.CurrentBindingType))
		{
			return "机甲探索工具";
		}
		return ExploreActionName;
	}

	private void SetHasInteract(bool value)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		if (!IsSwitchInteractOpen)
		{
			SetState(EGamepadSwitchInteractState.Interact);
			return;
		}
		EGamepadSwitchInteractState state;
		if (value)
		{
			state = State;
			if (state != EGamepadSwitchInteractState.Interact && (uint)(state - 1) <= 1u)
			{
				DestroySwitchTimer();
				SetState(EGamepadSwitchInteractState.Interact);
			}
			return;
		}
		state = State;
		if (state != EGamepadSwitchInteractState.Interact)
		{
			_ = state - 1;
			_ = 1;
		}
		else
		{
			SetState(EGamepadSwitchInteractState.Switching);
			DestroySwitchTimer();
			SwitchTimer = TimerSystem.Instance.Delay((TTimerAction)OnSwitchFinish, (float)SwitchTime, (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetState(EGamepadSwitchInteractState state)
	{
		if (State != state)
		{
			State = state;
			EventSystem.Instance.Emit(EEventName.BattleUiSwitchInteractStateChanged);
		}
	}

	private void OnSwitchFinish(float _)
	{
		SetState(EGamepadSwitchInteractState.Explore);
		SwitchTimer = null;
	}

	private void DestroySwitchTimer()
	{
		if (SwitchTimer != null)
		{
			SwitchTimer.Remove();
			SwitchTimer = null;
		}
	}
}
