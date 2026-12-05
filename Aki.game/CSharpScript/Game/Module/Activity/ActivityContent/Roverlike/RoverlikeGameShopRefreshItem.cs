using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopRefreshItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnRefresh = 0;

		public const int TxtRefresh = 1;

		public const int TxtRefreshCount = 2;

		public const int TextureIcon = 3;
	}

	private Action? OnRefresh;

	public void BindOnRefresh(Action cb)
	{
		OnRefresh = cb;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnRefresh));
		BtnBindInfo = list2;
	}

	private void OnClickBtnRefresh()
	{
		OnRefresh?.Invoke();
	}

	public void Refresh(int nextRefreshCost, int refreshCount, int maxRefreshCount, int insideCurrencyItemId, int currencyCount)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, "RoverRogue_RefreshCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { refreshCount, maxRefreshCount }));
		bool flag = currencyCount < nextRefreshCost;
		bool flag2 = flag;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag2, ref val);
		LguiUtil.Instance.SetLocalTextNew(text2, "RoverRogue_RefreshCost", new _003C_003Ez__ReadOnlySingleElementList<object>(nextRefreshCost));
		UUITexture texture = GetTexture(3);
		SetItemIcon(texture, insideCurrencyItemId);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(refreshCount < maxRefreshCount);
	}
}
