using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameSettlementInfoPanel : UiPanelBase, IGridProxy<DiceGameSettlementInfoData>
{
	private enum EComponents
	{
		NameText,
		ValueText
	}

	public IScrollViewDelegate<IGridProxy<DiceGameSettlementInfoData>, DiceGameSettlementInfoData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(DiceGameSettlementInfoData data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameTextKey);
		GetText(1).SetText(data.Value, true);
	}

	public void Clear()
	{
		GetText(0).SetText(string.Empty, true);
		GetText(1).SetText(string.Empty, true);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DiceGameSettlementInfoData data, int gridIndex)
	{
		return data.NameTextKey;
	}
}
