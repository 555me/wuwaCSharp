using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.View;

public class GiantNodeScaleItem : UiPanelBase, IGridProxy<IGiantNodeScaleData>
{
	private IGiantNodeScaleData? CurrentData;

	public IScrollViewDelegate<IGridProxy<IGiantNodeScaleData>, IGiantNodeScaleData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
			extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)((EToggleState state) =>
			{
				OnClick();
			}));
		}
	}

	public void Refresh(IGiantNodeScaleData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		EGiantNodeScaleState state = data.State;
		bool isGot = data.IsGot;
		bool uIActive = !isGot && state == EGiantNodeScaleState.Current && data.CanClaim;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!isGot && state switch
			{
				EGiantNodeScaleState.Current => !data.CanClaim, 
				EGiantNodeScaleState.Expired => true, 
				_ => false, 
			});
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		bool flag = !isGot && state == EGiantNodeScaleState.Lock;
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(isGot);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.ShowCurrentMark);
		}
		string text = data.Value.ToString();
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!flag);
		}
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			text3.SetText(text, true);
		}
		UUIText? text4 = GetText(7);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(flag);
		}
		UUIText? text5 = GetText(7);
		if (text5 != null)
		{
			text5.SetText(text, true);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(data.CanClaim);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnClick()
	{
		IGiantNodeScaleData currentData = CurrentData;
		currentData?.OnClick(currentData.NodeIndex, currentData.CanClaim, GetRootItem());
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public object GetKey(IGiantNodeScaleData data, int gridIndex)
	{
		return gridIndex;
	}
}
