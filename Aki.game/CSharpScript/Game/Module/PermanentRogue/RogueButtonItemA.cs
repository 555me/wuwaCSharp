using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueButtonItemA : UiPanelBase
{
	private Action OnClickCall = () =>
	{
	};

	private ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	public void BindRedDot(ERedDotName redDotName, int? uid = null)
	{
		RedDotName = redDotName;
		UUIItem item = GetItem(3);
		RedDotController.Instance.BindRedDot(redDotName, item, null, uid.GetValueOrDefault());
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(3);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item);
		}
	}

	public void SetNameById(string name)
	{
		string text = TextConfig.Instance?.GetTextById(name);
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetName(string name)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(name, true);
		}
	}

	public void SetNum(string num)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(num, true);
		}
	}

	public void SetLimitTime(string time)
	{
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(time, true);
		}
	}

	public void SetOnClickCall(Action cb)
	{
		OnClickCall = cb;
	}

	private void OnClick()
	{
		OnClickCall();
	}
}
