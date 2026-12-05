using System;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class XiaKongQteSkillItem : BattleSkillItem
{
	private int InputType;

	private Action<int>? OnPressCallback;

	private bool Enable;

	public void SetPressCallback(Action<int> onPressCallback)
	{
		OnPressCallback = onPressCallback;
	}

	public void RefreshType(int inputType)
	{
		InputType = inputType;
		RefreshOnInputControllerMainTypeChange();
	}

	public void RefreshOnInputControllerMainTypeChange()
	{
		string actionNameByInputType = GetActionNameByInputType(InputType);
		if (!string.IsNullOrEmpty(actionNameByInputType))
		{
			RefreshKeyByActionName(actionNameByInputType);
		}
	}

	private string? GetActionNameByInputType(int inputType)
	{
		if (Info.Instance.IsInTouch())
		{
			return null;
		}
		return inputType switch
		{
			1 => "向右移动", 
			2 => "向左移动", 
			4 => "大招", 
			_ => null, 
		};
	}

	private void RefreshKeyByActionName(string actionName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 2 && !(KeyActionName == actionName))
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
		ClickEffect?.Play();
		OnPressCallback?.Invoke(InputType);
	}

	public void SetEnable(bool enable)
	{
		Enable = enable;
		RefreshEnable();
		RefreshDynamicEffect();
	}

	public override void RefreshEnable(bool bForce = false)
	{
		SetSkillItemEnable(Enable, bForce);
	}

	public override void RefreshDynamicEffect()
	{
		SetDynamicEffectVisible(Enable);
	}

	public void SetSkillIconName(string skillIconName)
	{
		LguiUtil.Instance.SetLocalTextNew(SkillNameText, skillIconName);
		((UUIItem)SkillNameText).SetUIActive(true);
	}
}
