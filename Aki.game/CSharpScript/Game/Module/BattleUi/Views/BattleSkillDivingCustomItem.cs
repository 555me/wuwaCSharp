using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillDivingCustomItem
{
	public UUIItem? Item;

	public InputMultiKeyItem? KeyItem;

	public GamepadCustomButtonData? ButtonData;

	private string? KeyActionName;

	private Nullable KeyOperationType;

	private bool ExtEnable = true;

	public void Refresh(GamepadCustomButtonData? buttonData)
	{
		ButtonData = buttonData;
		RefreshKeyItem();
		RefreshVisible();
		RefreshEnable();
	}

	public void RefreshKeyItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (ButtonData == null)
		{
			return;
		}
		EOperationType operationType = Info.Instance.OperationType;
		if ((int)operationType != 2)
		{
			return;
		}
		string actionName = ButtonData.GetActionName();
		if (!(KeyActionName == actionName) || KeyOperationType != (Nullable)operationType)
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

	public void RefreshVisible()
	{
		bool uIActive = ButtonData?.IsVisible() ?? false;
		UUIItem? item = Item;
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public void RefreshEnable()
	{
		bool flag = ExtEnable && (ButtonData?.IsEnable() ?? false);
		UUIItem? item = Item;
		if (item != null)
		{
			item.SetAlpha(flag ? 1f : 0.3f);
		}
	}

	public void SetExtEnable(bool value)
	{
		ExtEnable = value;
		RefreshEnable();
	}
}
