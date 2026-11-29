using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridReduceButtonComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int ReduceButton = 0;
	}

	private Action? OnClickedCallback;

	private LongPressButtonItem? LongPressButton;

	private Action<bool>? OnLongPressClickCallback;

	private LongPressButtonItem.ELongPressConfigId? LongPressConfigId;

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

	protected override string GetResourceId()
	{
		return "UiItem_ItemBtnReduce";
	}

	protected override void OnInitialize()
	{
		LongPressButton = new LongPressButtonItem();
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(0);
		LongPressButton?.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(button), OnLongPressActive);
	}

	protected override void OnDeactivate()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		}
		LongPressButton?.Clear();
		LongPressButton = null;
		LongPressConfigId = null;
		OnClickedCallback = null;
	}

	protected override void OnRefresh(object? data)
	{
		if (data is LongPressButton { IsVisible: var isVisible, LongPressConfigId: var longPressConfigId })
		{
			LongPressConfigId = longPressConfigId;
			SetActive(isVisible == true);
			if (LongPressConfigId.HasValue && LongPressButton != null && !LongPressButton.IsActivate())
			{
				LongPressButton.Activate(LongPressConfigId.Value);
			}
		}
	}

	private void OnLongPressActive(bool isShortPress)
	{
		OnLongPressClickCallback?.Invoke(isShortPress);
	}

	public void BindReduceButtonCallback(Action onClickedReduceButton)
	{
		OnClickedCallback = onClickedReduceButton;
	}

	public void UnBindReduceButtonCallback()
	{
		OnClickedCallback = null;
	}

	public void BindLongPressCallback(Action<bool> callback)
	{
		OnLongPressClickCallback = callback;
	}

	public void UnBindLongPressCallback()
	{
		OnLongPressClickCallback = null;
		LongPressButton?.Deactivate();
	}

	private void OnClickedReduceButton()
	{
		OnClickedCallback?.Invoke();
	}

	public UUIButtonComponent? GetReduceButton()
	{
		return GetButton(0);
	}
}
