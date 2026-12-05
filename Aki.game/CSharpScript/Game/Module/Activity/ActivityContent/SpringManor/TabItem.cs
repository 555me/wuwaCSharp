using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class TabItem : GridProxyAbstract<int>
{
	private int TabIndex = -1;

	private Action<int>? OnTabClickCallBack;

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
		span2[num] = (1, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TabIndex = data;
		Nullable rewardTabConfigById = SpringManorConfig.Instance.GetRewardTabConfigById(data);
		UUIText? text = GetText(0);
		if (text != null)
		{
			SpringFestivalRewardTab value = rewardTabConfigById.Value;
			text.ShowTextNew(value.Name);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(SpringManorModel.Instance.ActivityData.IsTabHasAnyClaimable(data));
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		OnTabClickCallBack?.Invoke(TabIndex);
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
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}
}
