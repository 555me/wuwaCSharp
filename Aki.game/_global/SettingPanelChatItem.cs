using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SettingPanelChatItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText))
		};
	}

	public void RefreshSpeakerNameTextColor(int bgId)
	{
		bool flag = PhoneMsgModel.Instance.IsDefaultChatBg(bgId);
		((UUIItem)GetText(2)).SetUIActive(flag);
		UUIText? text = GetText(11);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
	}

	public void OnNameChange()
	{
		string text = FunctionModel.Instance.GetPlayerName() ?? "";
		if (!string.IsNullOrEmpty(text))
		{
			GetText(2).SetText(text, true);
			UUIText text2 = GetText(11);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}
}
