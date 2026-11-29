using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class Paragraph : UiPanelBase
{
	private enum EParagraphComponents
	{
		Image,
		Text
	}

	public Paragraph(AActor? commonItemActor = null)
	{
		if (commonItemActor != null)
		{
			CreateThenShowByActor(commonItemActor);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(HelpText helpTextConfig)
	{
		if (helpTextConfig.Picture == string.Empty)
		{
			((UUIItem)GetTexture(0)).SetUIActive(false);
		}
		else
		{
			SetTextureByPath(helpTextConfig.Picture, GetTexture(0));
		}
		if (string.IsNullOrEmpty(helpTextConfig.Content))
		{
			((UUIItem)GetText(1)).SetUIActive(false);
		}
		else
		{
			GetText(1).ShowTextNew(helpTextConfig.Content);
		}
	}
}
