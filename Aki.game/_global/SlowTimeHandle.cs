using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;

public class SlowTimeHandle : HudUnitHandleBase
{
	private SlowTimeUnit? Unit;

	private bool IsInSelfCenteredMode;

	private bool IsSlowTimeState;

	private bool NeedShow;

	private bool IsFull;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		IsSlowTimeState = BattleUiModel.Instance.GetRoleSpecialState(ERoleSpecialState.SlowTimeWorld);
	}

	protected override void OnDestroyed()
	{
		DestroyUnit();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		EventSystem.Instance.Add<ERoleSpecialState, bool>(EEventName.BattleUiRoleSpecialStateChanged, OnRoleSpecialStateChanged);
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.TimeScaleStrength, OnStrengthChanged);
		FormationAttributeController.Instance.AddMaxListener(EFormationAttributeId.TimeScaleStrength, OnStrengthChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		EventSystem.Instance.Remove<ERoleSpecialState, bool>(EEventName.BattleUiRoleSpecialStateChanged, OnRoleSpecialStateChanged);
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.TimeScaleStrength, OnStrengthChanged);
		FormationAttributeController.Instance.RemoveMaxListener(EFormationAttributeId.TimeScaleStrength, OnStrengthChanged);
	}

	private void OnSwitchSelfCenteredMode(ESelfCenteredMode selfCenteredMode, float globalTimeDilation)
	{
		IsInSelfCenteredMode = selfCenteredMode == ESelfCenteredMode.Skill;
		RefreshUnitVisible();
	}

	private void OnRoleSpecialStateChanged(ERoleSpecialState state, bool enable)
	{
		if (state == ERoleSpecialState.SlowTimeWorld)
		{
			IsSlowTimeState = enable;
			RefreshUnitVisible();
		}
	}

	private void RefreshUnitVisible()
	{
		NeedShow = IsInSelfCenteredMode || IsSlowTimeState;
		if (NeedShow)
		{
			NewUnit();
			Unit?.SetTranslucence(value: false);
		}
		else
		{
			CheckDestroyUnit();
			Unit?.SetTranslucence(value: true);
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		UpdateStrength();
	}

	private void UpdateStrength()
	{
		float max = FormationAttributeController.Instance.GetMax(EFormationAttributeId.TimeScaleStrength);
		float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.TimeScaleStrength);
		IsFull = value >= max;
		Unit?.UpdateProgress(value, max);
		CheckDestroyUnit();
	}

	private void NewUnit()
	{
		if (Unit != null)
		{
			return;
		}
		NewHudUnitWithReturn(typeof(SlowTimeUnit), "UiView_SlowMotionProgress", out Unit, showAfterCreate: true, (SlowTimeUnit _) =>
		{
			UpdateStrength();
			if (!NeedShow)
			{
				Unit?.SetTranslucence(value: true);
			}
		});
		EventSystem.Instance.Emit(EEventName.BattleUiSlowTimeVisibleChanged, p1: true);
	}

	private void CheckDestroyUnit()
	{
		if (!NeedShow && IsFull)
		{
			DestroyUnit();
		}
	}

	private void DestroyUnit()
	{
		if (Unit != null)
		{
			DestroyHudUnit(Unit);
			Unit = null;
			EventSystem.Instance.Emit(EEventName.BattleUiSlowTimeVisibleChanged, p1: false);
		}
	}
}
