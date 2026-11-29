using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballFilterItem : UiPanelBase
{
	private enum EPinballFilterItemComponent
	{
		Name,
		Toggle,
		Icon
	}

	private FilterItemData? Data;

	private TFilterItemToggleEvent? ToggleFunction;

	private PinballFilterIconView? Icon;

	public PinballFilterItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleEvent));
		BtnBindInfo = list2;
	}

	private void ToggleEvent(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ToggleFunction?.Invoke(state, Data.FilterId, Data.Content);
	}

	private void SetContent()
	{
		string content = Data.Content;
		GetText(0).SetText(content, true);
	}

	private void SetIcon()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		string text = Data?.GetIconPath();
		Icon = new PinballFilterIconView();
		Icon.CreateThenShowByActor(((UActorComponent)GetItem(2)).GetOwner());
		if (!StringUtils.IsBlank(text))
		{
			Icon?.SetIcon(bVisible: true, text);
			Icon?.SetBgChangeColor(needChangeColor: false);
		}
		else
		{
			Icon?.SetIcon(bVisible: false);
			Icon?.SetBgChangeColor(needChangeColor: true, FColor.FromHex(Data.ChangeColor));
		}
	}

	public void SetToggleFunction(TFilterItemToggleEvent toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void SetToggleState(bool bSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public void ShowTemp(FilterItemData data, bool bSelected)
	{
		Data = data;
		SetContent();
		SetIcon();
		SetToggleState(bSelected);
	}
}
