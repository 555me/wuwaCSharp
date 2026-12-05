using System;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PetalMechanicSkillItem : BattleSkillItem
{
	private CSharpScript.Game.Input.EInputAction InputAction = CSharpScript.Game.Input.EInputAction.None;

	public void SetActionType(CSharpScript.Game.Input.EInputAction inputAction)
	{
		InputAction = inputAction;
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
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		ClickEffect?.Play();
		InputController.Instance.InputAction(InputAction, EInputState.Press);
		LongPressTimerId = TimerSystem.Instance.Delay((TTimerAction)OnLongPress, 300f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnSkillButtonReleased()
	{
		InputController.Instance.InputAction(InputAction, EInputState.Release);
	}

	public override void OnInputAction(bool bForcePlayClickEffect = false)
	{
		ClickEffect?.Play();
	}
}
