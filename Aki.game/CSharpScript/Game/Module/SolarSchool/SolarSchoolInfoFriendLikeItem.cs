using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoFriendLikeItem : GridProxyAbstract<SolarSchoolItem>
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int Icon = 1;
	}

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(SolarSchoolItem data, bool isSelected, int gridIndex)
	{
		ItemId = data.Id;
		string text = data.Icon ?? string.Empty;
		bool flag = !string.IsNullOrEmpty(text);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureShowUntilLoaded(text, GetTexture(1));
		}
		SetToggleState();
	}

	public override void Clear()
	{
		ItemId = 0;
	}

	private void OnClickToggle(EToggleState _)
	{
		SetToggleState();
		if (ItemId != 0)
		{
			SolarSchoolUtils.ShowItemDetailPopup(ItemId);
		}
	}

	private void SetToggleState()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}
}
