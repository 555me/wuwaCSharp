using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class SetItem : GridProxyAbstract<ISetItemData>
{
	private ISetItemData? Data;

	public Action<ISetItemData>? CallbackClickItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItemToggle)) };
	}

	public override void Refresh(ISetItemData data, bool isSelected, int gridIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickItemToggle(EToggleState toggleState)
	{
		if (Data != null && CallbackClickItem != null)
		{
			CallbackClickItem(Data);
		}
	}
}
