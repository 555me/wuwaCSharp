using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhoneMsgEmojiItem : GridProxyAbstract<int>
{
	private enum ETogEmojiComponent
	{
		TogEmoji,
		TexEmoji
	}

	protected int Data;

	public Action<int>? OnClickDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnClickToggle);
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public override void Refresh(int emojiId, bool isSelected, int gridIndex)
	{
		Data = emojiId;
		UUITexture texture = GetTexture(1);
		string emojiTexturePathByEmojiId = PhoneMsgModel.Instance.GetEmojiTexturePathByEmojiId(emojiId);
		SetTextureByPath(emojiTexturePathByEmojiId, texture);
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
