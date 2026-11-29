using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonEquippedItem : UiPanelBase
{
	private class ECommonEquippedItem
	{
		public const int CurrentEquippedItem = 0;

		public const int Icon = 1;

		public const int Text = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetEquipIcon(string path)
	{
		SetTextureByPath(path, GetTexture(1));
	}

	public void SetEquipText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(GetText(2), textId, args);
	}

	public void SetCurrentEquippedState(bool state)
	{
		GetItem(0).SetUIActive(state);
	}

	public void SetIconRootItemState(bool state)
	{
		RootItem.SetUIActive(state);
	}
}
