using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookInfoTextItem : UiPanelBase
{
	private class EHandBookInfoTextItemDefine
	{
		public const int TitleText = 0;
	}

	public string Content;

	public HandBookInfoTextItem(string content, UUIItem uiItem)
	{
		Content = content;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(Content, true);
		}
	}
}
