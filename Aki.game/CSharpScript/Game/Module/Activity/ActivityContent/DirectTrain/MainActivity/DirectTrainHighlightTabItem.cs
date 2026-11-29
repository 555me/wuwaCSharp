using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class DirectTrainHighlightTabItem : GridProxyAbstract<IHighlightTabData>
{
	private enum EHighlightTabComponents
	{
		Toggle,
		Text
	}

	private IHighlightTabData? Data;

	private Action<IHighlightTabData>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public void SetOnSelectCallback(Action<IHighlightTabData> callback)
	{
		OnSelectCallback = callback;
	}

	public override void Refresh(IHighlightTabData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabTitle);
		RefreshToggleState(isSelected);
	}

	public override object GetKey(IHighlightTabData data, int displayIndex)
	{
		return data.Id;
	}

	public override void OnSelected(bool fireEvent)
	{
		RefreshToggleState(isSelected: true);
		if (fireEvent && Data != null)
		{
			OnSelectCallback?.Invoke(Data);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		RefreshToggleState(isSelected: false);
	}

	public void RefreshToggleState(bool isSelected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnToggleClick(EToggleState _)
	{
		if (Data != null)
		{
			OnSelectCallback?.Invoke(Data);
		}
	}
}
