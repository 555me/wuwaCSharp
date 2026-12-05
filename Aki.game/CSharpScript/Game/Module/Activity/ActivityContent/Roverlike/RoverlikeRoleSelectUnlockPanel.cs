using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectUnlockPanel : UiPanelBase
{
	private class EComponents
	{
		public const int SprLock = 0;

		public const int TxtActivated = 1;

		public const int BtnFunctionA = 2;
	}

	private Action? FunctionCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickFunction));
		BtnBindInfo = list2;
	}

	public void SetFunctionCallback(Action callback)
	{
		FunctionCallback = callback;
	}

	public void SetFunctionButtonActive(bool active)
	{
		UUIButtonComponent? button = GetButton(2);
		AActor obj = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			UUIItem uIItem = ((AUIBaseActor)obj2).GetUIItem();
			if (uIItem != null)
			{
				uIItem.SetUIActive(active);
			}
		}
	}

	public void RefreshUnlockDesc(string textId)
	{
		UUIText text = GetText(1);
		if (text != null)
		{
			if (!string.IsNullOrEmpty(textId))
			{
				LguiUtil.Instance.SetLocalTextNew(text, textId);
			}
			else
			{
				text.SetText("", true);
			}
		}
	}

	private void OnClickFunction()
	{
		FunctionCallback?.Invoke();
	}
}
