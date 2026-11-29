using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class ActivityTipsButton : UiPanelBase
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int Sprite = 1;

		public const int Text = 2;
	}

	private int? PermanentActivityHelpId;

	private Action? ButtonFunction;

	public ActivityTipsButton()
	{
		PermanentActivityHelpId = ConfigCommonParamById.GetIntConfig("PermanentActivityHelpId");
		ButtonFunction = PermanentActivityHelp;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void PermanentActivityHelp()
	{
		if (PermanentActivityHelpId.HasValue)
		{
			HelpController.Instance.OpenHelpById(PermanentActivityHelpId.Value);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ButtonFunction = null;
	}

	private void ButtonClick()
	{
		ButtonFunction?.Invoke();
	}

	public void SetFunction(Action buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}

	public void SetDefaultFunction()
	{
		ButtonFunction = PermanentActivityHelp;
	}

	public void SetText(string text)
	{
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetLocalTextNew(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
	}
}
