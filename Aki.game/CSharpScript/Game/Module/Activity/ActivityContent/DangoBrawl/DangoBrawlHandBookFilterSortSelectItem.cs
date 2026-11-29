using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

internal class DangoBrawlHandBookFilterSortSelectItem : GridProxyAbstract<int>
{
	private enum EItemComponent
	{
		TxtTog,
		TogSort,
		TexBuff,
		SprSuggest
	}

	public Action<int>? OnClickSortSelect;

	public Func<int, bool>? IsSelectedCheck;

	private int ItemId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		ItemId = data;
		Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(ItemId);
		if (occupationConfigById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			DangoBrawlOccupation value = occupationConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = occupationConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
		}
		Func<int, bool>? isSelectedCheck = IsSelectedCheck;
		EToggleState val = (EToggleState)((isSelectedCheck != null && isSelectedCheck(ItemId)) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickSortSelect?.Invoke(ItemId);
	}
}
