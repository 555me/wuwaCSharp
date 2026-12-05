using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItemTabItem : GridProxyAbstract<DangoBrawlHandBookItemTabData>
{
	private enum EItemComponent
	{
		TexIcon,
		TxtName,
		SprLine,
		RedDotItem,
		TogItem
	}

	private const string ALL_ICON_PATH = "T_DangoBrawl_HandBook_All";

	private const string ALL_NAME = "Text_FilterTextAll_Text";

	public Action<int, DangoBrawlHandBookItemTabData>? OnClickToggleBack;

	private DangoBrawlHandBookItemTabData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
		SetToggleState(state: false, fireEvent: false);
	}

	public override void Refresh(DangoBrawlHandBookItemTabData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		EDangoBrawlHandBookItemType itemType = data.ItemType;
		if (itemType == EDangoBrawlHandBookItemType.All)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_HandBook_All");
			SetTextureByPath(resourcePath, GetTexture(0));
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_FilterTextAll_Text");
		}
		else
		{
			Nullable itemTypeConfigById = DangoBrawlConfig.Instance.GetItemTypeConfigById((int)itemType);
			if (itemTypeConfigById.HasValue)
			{
				DangoBrawlItemType value = itemTypeConfigById.Value;
				SetTextureByPath(value.Icon, GetTexture(0));
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(1);
				value = itemTypeConfigById.Value;
				instance.SetLocalTextNew(text, value.Name);
			}
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.IsShowLine);
		}
		SetRedDotVisible(data.HasNew);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false, fireEvent);
	}

	private void SetToggleState(bool state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			return (int)extendToggle.GetToggleState() != 1;
		}
		return true;
	}

	private void OnToggleClick(EToggleState state)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(GridIndex, Data);
		}
	}
}
