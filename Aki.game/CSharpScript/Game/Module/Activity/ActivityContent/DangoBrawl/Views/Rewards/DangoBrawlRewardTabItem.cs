using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards;

internal class DangoBrawlRewardTabItem : GridProxyAbstract<DangoBrawlRewardTabData>
{
	private enum ETab
	{
		Toggle,
		Name,
		RedPoint
	}

	private int TabIndex = -1;

	private Action<int>? OnTabClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(DangoBrawlRewardTabData data, bool isSelected, int gridIndex)
	{
		TabIndex = gridIndex;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetRedDotVisible(data.CanReceive);
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			SetToggleSelect(isSelected: true, fireEvent: false);
		}
		else
		{
			OnTabClickCallBack?.Invoke(TabIndex);
		}
	}

	public void SetTabClickCallback(Action<int> callback)
	{
		OnTabClickCallBack = callback;
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(isSelected: false, fireEvent: false);
	}

	public void SetToggleSelect(bool isSelected, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}
}
