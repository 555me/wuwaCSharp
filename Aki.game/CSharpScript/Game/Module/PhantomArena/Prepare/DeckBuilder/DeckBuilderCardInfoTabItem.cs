using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardInfoTabItem : GridProxyAbstract<DeckBuilderCardInfoTabItemData>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int NameText = 1;
	}

	private DeckBuilderCardInfoTabItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemToggleStateChange)) };
	}

	private void OnItemToggleStateChange(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetExtendToggle(0).GetToggleState() == 1)
		{
			Data.OnSelect?.Invoke(Data.TabIndex);
		}
	}

	public override void Refresh(DeckBuilderCardInfoTabItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabNameTextId);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}
}
