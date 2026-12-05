using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsButtonItem : UiPanelBase
{
	private enum EButtonItemDefine
	{
		Button,
		RedDot
	}

	private ERedDotName? RedDotName;

	private int RedDotUid;

	private readonly HashSet<Action> ExtraButtonFunctionSet = new HashSet<Action>();

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(ButtonClick)) };
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
		ExtraButtonFunctionSet.Clear();
		UnBindGivenUid(RedDotUid);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
		foreach (Action item in ExtraButtonFunctionSet)
		{
			item();
		}
	}

	public void SetButtonAllowEventBubbleUp(bool value)
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).AllowEventBubbleUp = value;
		}
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetExtraFunction(Action buttonFunction)
	{
		ExtraButtonFunctionSet.Add(buttonFunction);
	}

	public void DeleteExtraFunction(Action buttonFunction)
	{
		ExtraButtonFunctionSet.Remove(buttonFunction);
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UUIItem item = GetItem(1);
		if (item != null)
		{
			RedDotName = redDotName;
			RedDotUid = uId;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(RedDotName.Value, item, null, uId);
			}
		}
	}

	public void UnBindGivenUid(int uId)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(1), uId);
			RedDotName = null;
			RedDotUid = 0;
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
			RedDotUid = 0;
		}
	}
}
