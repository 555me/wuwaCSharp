using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeShopSubTabItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int Name = 0;

		public const int Toggle = 1;

		public const int Reddot = 2;
	}

	private int ShopId;

	private int TabId;

	private Action<int>? OnToggle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public void SetShopId(int shopId)
	{
		ShopId = shopId;
	}

	public void SetOnToggle(Action<int> callback)
	{
		OnToggle = callback;
	}

	public override void Refresh(int dataId, bool isSelected, int gridIndex)
	{
		TabId = dataId;
		PayShopTabData payShopTabDataByPayShopIdAndTabId = PayShopModel.Instance.GetPayShopTabDataByPayShopIdAndTabId((PayShopDefine.EPayShopTabType)ShopId, dataId);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText((payShopTabDataByPayShopIdAndTabId != null) ? payShopTabDataByPayShopIdAndTabId.Name : "", true);
		}
	}

	public void SetToggleState(bool bSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnToggle?.Invoke(TabId);
		}
	}
}
