using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityProgressComponents : UiPanelBase
{
	private class EComponents
	{
		public const int SpriteProgress = 0;

		public const int TextProgress = 1;

		public const int Title = 2;

		public const int TextDescription = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetProgressPercent(float progress)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(progress);
		}
	}

	public void SetProgressTextByText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetTitleByTextId(string textId, params string[]? args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, args);
	}

	public void SetTitleByText(string text)
	{
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	public void SetDescriptionByTextId(string textId, params string[]? args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId, args);
	}

	public void SetDescriptionByText(string text)
	{
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
