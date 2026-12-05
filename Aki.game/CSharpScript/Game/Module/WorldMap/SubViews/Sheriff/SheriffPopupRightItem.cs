using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Sheriff;

public class SheriffPopupRightItem : PopupTypeRightItem
{
	private static class EComponent
	{
		public const int Content = 0;

		public const int BackBtn = 1;

		public const int SprIcon = 2;

		public const int TextName = 3;

		public const int BtnClose = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	public override UUIItem GetAttachParent()
	{
		return GetItem(0);
	}

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
	}

	public void SetTitleIcon(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		TrySetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
	}

	public void SetTitleIconByPath(string? path)
	{
		TrySetSpriteByPath(path, GetSprite(2), setSize: false);
	}

	public override void SetTitleText(string txt)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}
}
