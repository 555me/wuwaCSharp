using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingRewardTargetTabItem : GridProxyAbstract<FishingRewardTargetTabData>
{
	private class EComponentDefine
	{
		public const int Name = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;
	}

	private FishingRewardTargetTabData? TabData;

	private int TabIndex = -1;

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
		span2[num] = (1, new Action<EToggleState>(OnTabToggle));
		BtnBindInfo = list2;
	}

	public void SetToggleState(bool bSelect, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelect ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, bFire, false, false);
		}
	}

	private void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void RefreshRedDot()
	{
		bool valueOrDefault = TabData?.RefreshRedDot?.Invoke(TabIndex + 1) == true;
		SetRedDotVisible(valueOrDefault);
	}

	public override void Refresh(FishingRewardTargetTabData data, bool isSelected, int gridIndex)
	{
		TabData = data;
		TabIndex = data.Index;
		if (!StringUtils.IsEmpty(data.NameTextId))
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(data.NameTextId);
			}
		}
		RefreshRedDot();
	}

	private void OnTabToggle(EToggleState _)
	{
		TabData?.ClickedCallback?.Invoke(TabIndex);
	}
}
