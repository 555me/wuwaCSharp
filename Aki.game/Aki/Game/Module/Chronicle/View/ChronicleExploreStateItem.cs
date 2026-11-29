using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleExploreStateItem : CommonTabItemBase, ITabViewRegister
{
	private enum EComponents
	{
		SwitchToggle,
		Name,
		RedDot
	}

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
		span2[num] = (0, new Action<EToggleState>(OnExtendToggleToggle));
		BtnBindInfo = list2;
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}

	private void OnExtendToggleToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(GridIndex);
		}
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, bFire, false, false);
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		if (data.Data != null)
		{
			UpdateTabIcon(data.Data.GetIcon());
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public void UpdateView(ExploreStateData stateData)
	{
		GetText(1).ShowTextNew(stateData.StateNameKey);
		RootItem.SetUIActive(!stateData.IsNoneState);
		UpdateTabRedDot(stateData);
	}

	public void UpdateTabRedDot(ExploreStateData stateData)
	{
		if (!stateData.IsNoneState)
		{
			bool uIActive = stateData.HasCanTakeStageReward();
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}
}
