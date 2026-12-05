using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MapTravelSubViewButton : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int TxtName = 1;

		public const int TxtProgress = 2;

		public const int TexBg = 3;

		public const int TexIcon1 = 4;

		public const int TexIcon2 = 5;

		public const int RedDot = 6;

		public const int ItemDone = 7;

		public const int ItemNew = 8;
	}

	private Action<EMapTravelSubType>? ClickedFunc;

	private EMapTravelSubType Type;

	public MapTravelSubViewButton(EMapTravelSubType type)
	{
		Type = type;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	public void SetNameTextId(string textId)
	{
		GetText(1).ShowTextNew(textId);
	}

	public void SetItemDone(bool bVisible)
	{
		GetItem(7).SetUIActive(bVisible);
	}

	public void SetItemNew(bool bVisible)
	{
		GetItem(8).SetUIActive(bVisible);
	}

	public void SetProgressText(string text)
	{
		GetText(2).SetText(text, true);
	}

	public void SetProgressTextChangeColor(bool bChange)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		bool flag = bChange;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	public void RefreshRedDot(bool bVisible)
	{
		GetItem(6).SetUIActive(bVisible);
	}

	public UUIItem GetIconItem()
	{
		return GetItem(4);
	}

	public void SetFunction(Action<EMapTravelSubType> func)
	{
		ClickedFunc = func;
	}

	private void OnClickedButton()
	{
		ClickedFunc?.Invoke(Type);
	}
}
