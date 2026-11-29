using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MascotCollectBookToggleItem : UiPanelBase
{
	private HonamiStoryMascotCollectBookView.EMascotCollectBookType SelectType;

	private Action<HonamiStoryMascotCollectBookView.EMascotCollectBookType>? ToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
	}

	public void SetSelectType(HonamiStoryMascotCollectBookView.EMascotCollectBookType type)
	{
		SelectType = type;
		RefreshToggleItem(SelectType);
	}

	public void BindToggleCallBack(Action<HonamiStoryMascotCollectBookView.EMascotCollectBookType> callBack)
	{
		ToggleCallBack = callBack;
	}

	public void SetRedDotVisible(bool visible)
	{
		GetItem(1).SetUIActive(visible);
	}

	public void RefreshToggleItem(HonamiStoryMascotCollectBookView.EMascotCollectBookType curSelectType)
	{
		if (curSelectType == SelectType)
		{
			OnSelected();
		}
		else
		{
			OnDeselected();
		}
	}

	private void OnToggle(EToggleState toggleState)
	{
		ToggleCallBack?.Invoke(SelectType);
	}

	private void OnSelected()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	private void OnDeselected()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
