using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleEelmentTagPanel : UiPanelBase
{
	private class ETagComponents
	{
		public const int SprTagBg = 0;

		public const int SprTypeIcon = 1;

		public const int TxtType = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(string? iconPath, string? textId)
	{
		UUISprite sprite = GetSprite(1);
		TrySetSpriteByPath(iconPath, sprite, setSize: false);
		UUIText text = GetText(2);
		LguiUtil.Instance.TrySetLocalTextNew(text, textId);
	}

	public void SetTagBgColor(FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
	}
}
