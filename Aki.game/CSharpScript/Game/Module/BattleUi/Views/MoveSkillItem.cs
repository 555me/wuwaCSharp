using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MoveSkillItem : BattleSkillItem
{
	private EInputAxis InputAxis = EInputAxis.None;

	private float InputValue;

	private int CustomDynamicEffectId;

	private bool AutoClearInput = true;

	private bool IsPress;

	public void RefreshByMoveType(EInputAxis inputAxis, float inputValue, bool autoClearInput = true)
	{
		InputAxis = inputAxis;
		InputValue = inputValue;
		AutoClearInput = autoClearInput;
		if (!IsShowOrShowing)
		{
			Show();
		}
	}

	public void RefreshKeyByActionName(string actionName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		EOperationType operationType = Info.Instance.OperationType;
		if ((int)operationType == 2 && (!(KeyActionName == actionName) || KeyOperationType != (Nullable)operationType))
		{
			if (KeyItem != null)
			{
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = actionName
				};
				KeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
				KeyItem.SetActive(visibility: true);
			}
			KeyOperationType = operationType;
			KeyActionName = actionName;
		}
	}

	public void RefreshSkillIconByResId(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSkillIcon(resourcePath);
	}

	protected override void OnSkillButtonPressed()
	{
		IsPress = true;
		ClickEffect?.Play();
		InputController.Instance.InputAxis(InputAxis, InputValue, AutoClearInput);
	}

	protected override void OnSkillButtonReleased()
	{
		IsPress = false;
		InputController.Instance.InputAxis(InputAxis, 0f, AutoClearInput);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (IsPress && AutoClearInput)
		{
			InputController.Instance.InputAxis(InputAxis, InputValue);
		}
	}

	protected override void OnBeforeHide()
	{
		IsPress = false;
	}

	public override void OnInputAction(bool bForcePlayClickEffect = false)
	{
		ClickEffect?.Play();
	}

	public void SetCustomDynamicEffectId(int effectId)
	{
		CustomDynamicEffectId = effectId;
		RefreshDynamicEffect();
	}

	protected override Nullable GetDynamicEffectConfig()
	{
		if (CustomDynamicEffectId == 0)
		{
			return null;
		}
		return SkillButtonConfig.Instance.GetSkillButtonEffectConfig(CustomDynamicEffectId);
	}

	public void SetCustomSkillItemEnable(bool bEnable)
	{
		SetSkillItemEnable(bEnable, bForce: true);
	}
}
