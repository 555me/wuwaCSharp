using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Interaction;

public class InteractionGuide : UiPanelBase
{
	internal class EChildType
	{
		public const int GuideItem = 0;

		public const int GuideText = 1;
	}

	private const int INTERACT_GUIDE_MAX_TEXT_WIDTH = 760;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void Refresh(string textId)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalText(text, textId);
		LguiUtil.Instance.ReplaceWildCard(text);
		SetActive(visibility: true);
	}

	public void RefreshTextWidth()
	{
		UUIText text = GetText(1);
		if (text != null && ((UnrealObject)text).IsValid() && ((UUIItem)text).GetWidth() > 760f)
		{
			((UUIItem)text).SetWidth(760f);
			text.SetOverflowType((UITextOverflowType)1);
		}
	}
}
