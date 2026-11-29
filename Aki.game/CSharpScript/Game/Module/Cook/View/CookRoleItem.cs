using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookRoleItem : GridProxyAbstract<ICookRoleItemData>
{
	public enum ECookRoleItemDefine
	{
		CookRoleExtendToggle,
		RoleNameText,
		CookInfoText,
		ItemGridItem
	}

	private ICookRoleItemData? ItemData;

	private Action<int>? OnClickedCallback;

	private SmallItemGrid? ItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(3)).GetOwner());
	}

	public override void Refresh(ICookRoleItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.RoleId,
			IsCookUp = data.IsBuff
		};
		ItemGrid.Apply(parameters);
		SetName();
		SetCookInfoText();
		Selected(isSelected, fire: false);
		GetText(2).OnSelfLanguageChange.Bind((Action)OnLanguageChange);
	}

	public override void Clear()
	{
		((FScriptDelegate)GetText(2).OnSelfLanguageChange).Unbind();
	}

	protected override void OnBeforeDestroy()
	{
		ItemGrid.Destroy();
		ItemGrid = null;
	}

	private void SetCookInfoText()
	{
		if (CookController.Instance.CheckIsBuff(ItemData.RoleId, ItemData.ItemId))
		{
			string cookInfoText = CookController.Instance.GetCookInfoText(ItemData.RoleId);
			GetText(2).SetText(cookInfoText, true);
		}
		else
		{
			string textById = TextConfig.Instance.GetTextById("DefaultHelperText");
			GetText(2).SetText(textById, true);
		}
	}

	private void SetName()
	{
		GetText(1).SetText(ItemData.RoleName, true);
	}

	private void OnLanguageChange()
	{
		SetCookInfoText();
	}

	public void BindOnClickedCallback(Action<int> onItemButtonClicked)
	{
		OnClickedCallback = onItemButtonClicked;
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected(bSelected: false);
	}

	private void Selected(bool bSelected, bool fire = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, fire, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnClick(EToggleState state)
	{
		if (OnClickedCallback != null)
		{
			OnClickedCallback(ItemData.RoleId);
		}
	}
}
