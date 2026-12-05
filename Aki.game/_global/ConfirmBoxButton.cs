using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ConfirmBoxButton : UiPanelBase
{
	private class EConfirmBoxButtonDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;
	}

	protected TimerHandle? Timer;

	protected int DelayTime;

	protected Action? ClickFunction;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		CloseView();
	}

	protected void CloseView()
	{
		if (ClickFunction != null)
		{
			ClickFunction();
		}
	}

	public void SetTextById(string textId)
	{
		GetText(1).SetText(ConfirmBoxConfig.Instance.GetButtonText(textId), true);
	}

	public void SetText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetBtnCanClick(bool value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		UUIInteractionGroup val = (UUIInteractionGroup)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		if (val != null)
		{
			val.SetInteractable(value);
		}
	}

	public void SetTimer(string textId, int delayTime, bool canClickDuringTimer)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (!canClickDuringTimer)
		{
			SetBtnCanClick(canClickDuringTimer);
		}
		DelayTime = delayTime;
		SetTimerText(textId);
		Timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			DelayTime--;
			SetTimerText(textId);
			if (DelayTime <= 0)
			{
				if (canClickDuringTimer)
				{
					CloseView();
				}
				else
				{
					SetBtnCanClick(value: true);
				}
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void SetTimerText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, new _003C_003Ez__ReadOnlySingleElementList<object>((DelayTime > 0) ? DelayTime.ToString() : ""));
	}

	public void SetClickFunction(Action clickFunction)
	{
		ClickFunction = clickFunction;
	}

	protected override void OnBeforeDestroy()
	{
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
			Timer = null;
		}
	}
}
