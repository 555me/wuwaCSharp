using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhoneMsgPhraseItem : GridProxyAbstract<string>
{
	private enum ETogPhraseComponent
	{
		TogPhrase,
		TxtPhrase
	}

	protected string? Data;

	public Action<int>? OnClickDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIText? text = GetText(1);
		text.bGameRichText = true;
		text.richText = true;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnClickToggle);
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public override void Refresh(string contentText, bool isSelected, int gridIndex)
	{
		Data = contentText;
		GetText(1).SetText(contentText, true);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickDelegate?.Invoke(GridIndex);
	}

	private bool CanExecuteChange()
	{
		return false;
	}
}
