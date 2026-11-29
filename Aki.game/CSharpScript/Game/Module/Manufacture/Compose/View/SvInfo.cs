using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class SvInfo : UiPanelBase
{
	private class ESvInfoComponents
	{
		public const int TxtType = 0;

		public const int WeaponView = 1;

		public const int Desc = 3;

		public const int Line = 4;

		public const int DescBg = 5;

		public const int InventoryView = 6;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
	}

	public void SetTypeName(string? tag = null)
	{
		UUIText text = GetText(0);
		if (!string.IsNullOrEmpty(tag))
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(tag, true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void SetDescVisible(bool visible)
	{
		((UUIItem)GetText(3)).SetUIActive(visible);
	}

	public void SetDescBgVisible(bool visible)
	{
		((UUIItem)GetText(5)).SetUIActive(visible);
	}

	public void SetDesc(string text)
	{
		GetText(3).SetText(text, true);
	}

	public void SetDescBg(string text)
	{
		GetText(5).SetText(text, true);
	}
}
