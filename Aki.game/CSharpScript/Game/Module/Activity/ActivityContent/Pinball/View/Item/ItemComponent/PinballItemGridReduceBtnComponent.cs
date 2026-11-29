using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

public class PinballItemGridReduceBtnComponent : PinballItemGridComponentBase
{
	private enum EComponent
	{
		ReduceButton
	}

	private Action? OnClickedCallback;

	private LongPressButtonItem? LongPressButton;

	private Action<bool>? OnLongPressClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedReduceButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		LongPressButton = new LongPressButtonItem();
		LongPressButton.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetButton(0)), OnLongPressActive);
	}

	protected override string OnGetResourceId()
	{
		return "UiItem_ItemBaseChoose";
	}

	protected override void OnRefresh(params object[] args)
	{
		bool active = (bool)args[0];
		SetActive(active);
	}

	private void OnLongPressActive(bool isShortPress)
	{
		if (OnLongPressClickCallback != null)
		{
			OnLongPressClickCallback(isShortPress);
		}
	}

	public void BindReduceButtonCallback(Action onClickedReduceButton)
	{
		OnClickedCallback = onClickedReduceButton;
	}

	public void UnBindReduceButtonCallback()
	{
		OnClickedCallback = null;
	}

	private void OnClickedReduceButton()
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback();
		}
	}

	public void BindLongPressCallback(Action<bool> callback)
	{
		OnLongPressClickCallback = callback;
	}

	public void UnBindLongPressCallback()
	{
		OnLongPressClickCallback = null;
		LongPressButton.Deactivate();
	}
}
