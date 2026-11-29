using System;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ExecutionItem : BattleSkillItem
{
	private Action? Callback;

	public void Init(Action callback)
	{
		Callback = callback;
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
		Callback?.Invoke();
	}

	public override void OnInputAction(bool bForcePlayClickEffect = false)
	{
		ClickEffect?.Play();
	}
}
