using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SelectItem : GridProxyAbstract<InventoryDefine.ISelectItemData>
{
	private enum EItemComponent
	{
		Toggle,
		IconRoot,
		Icon,
		Sprite,
		Content
	}

	private InventoryDefine.ISelectItemData? Data;

	public Action<EToggleState, int>? CallbackClickItem;

	public Func<int, bool>? CallbackGetState;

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
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnClickedItem);
	}

	protected override void OnDestroy()
	{
		((FMulticastScriptDelegate)GetExtendToggle(0).OnStateChange).Clear();
	}

	public override void Refresh(InventoryDefine.ISelectItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshName();
		RefreshIcon();
		RefreshToggleState();
	}

	private void RefreshName()
	{
		string name = Data.Name;
		GetText(4).SetText(name, true);
	}

	private void RefreshIcon()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		string iconPath = Data.IconPath;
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

	public void RefreshToggleState()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackGetState != null)
		{
			EToggleState val = (EToggleState)(CallbackGetState(Data.Value) ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, false, false);
		}
	}

	public override object GetKey(InventoryDefine.ISelectItemData data, int displayIndex)
	{
		return Data.Value;
	}

	private void OnClickedItem(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CallbackClickItem?.Invoke(state, Data.Value);
	}
}
