using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FilterItem : UiPanelBase
{
	private enum EFilterItemDefine
	{
		Toggle,
		IconRoot,
		Icon,
		Sprite,
		Content
	}

	private FilterItemData? Data;

	private TFilterItemToggleEvent? ToggleFunction;

	public FilterItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleEvent));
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
		GetText(4).SetText(content, true);
	}

	private void SetIcon()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		string iconPath = Data.GetIconPath();
		UUIItem item = GetItem(1);
		if (StringUtils.IsBlank(iconPath))
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		bool flag = iconPath.Contains("Atlas");
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetUIActive(!flag);
		UUISprite sprite = GetSprite(3);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(iconPath, sprite, setSize: false);
			bool needChangeColor = Data.NeedChangeColor;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(needChangeColor, ref val);
		}
		else
		{
			SetTextureByPath(iconPath, texture);
			bool needChangeColor2 = Data.NeedChangeColor;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(needChangeColor2, ref val);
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
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public void ShowTemp(FilterItemData data, bool bSelected)
	{
		Data = data;
		SetContent();
		SetIcon();
		SetToggleState(bSelected);
	}
}
