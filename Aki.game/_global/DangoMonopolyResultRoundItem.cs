using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoMonopolyResultRoundItem : GridProxyAbstract<DangoMonopolyBoardData>
{
	private enum EChildType
	{
		ToggleSelf,
		TxtIndex
	}

	private DangoMonopolyBoardData ItemData;

	public Action<DangoMonopolyBoardData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(DangoMonopolyBoardData data, bool isSelected, int gridIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(ItemData.GetPosition().ToString(), true);
		}
		UUIExtendToggle selfToggle = GetSelfToggle();
		if (selfToggle != null)
		{
			selfToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle selfToggle = GetSelfToggle();
		if (selfToggle != null)
		{
			selfToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		ClickCallBack?.Invoke(ItemData);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle selfToggle = GetSelfToggle();
		if (selfToggle != null)
		{
			selfToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public UUIExtendToggle GetSelfToggle()
	{
		return GetExtendToggle(0);
	}
}
