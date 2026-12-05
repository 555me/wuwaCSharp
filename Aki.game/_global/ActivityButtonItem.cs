using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityButtonItem : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int RedDot = 2;
	}

	private ERedDotName? RedDotName;

	private int RedDotUid;

	private readonly HashSet<Action> ExtraButtonFunctionSet = new HashSet<Action>();

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
		ExtraButtonFunctionSet.Clear();
		UnBindGivenUid(RedDotUid);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		UUIItem[] array = new UUIItem[2];
		Nullable val2 = val;
		array[0] = (val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null);
		val2 = val;
		array[1] = (val2.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val2.GetValueOrDefault()) : null);
		return array;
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
		((UUISelectableComponent)GetButton(0)).AllowEventBubbleUp = value;
	}

	public void SetText(string text)
	{
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetShowText(string text)
	{
		GetText(1).ShowTextNew(text);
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
		GetItem(2).SetUIActive(bVisible);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			RedDotName = redDotName;
			RedDotUid = uId;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, item, null, uId);
			}
		}
	}

	public void UnBindGivenUid(int uId)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2), uId);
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
