using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDeleteFilterItem : GridProxyAbstract<IDeckBuilderCardDeleteFilterItemData>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int IconRootItem = 1;

		public const int IconTexture = 2;

		public const int IconSprite = 3;

		public const int NameText = 4;
	}

	protected IDeckBuilderCardDeleteFilterItemData? Data;

	public Action<int, EToggleState>? OnItemToggleStateChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemToggleClickInternal)) };
	}

	public override void Refresh(IDeckBuilderCardDeleteFilterItemData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig((int)data.Element);
		SetTextureByPath(phantomBattleElementConfig.DeleteFilterIcon, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), phantomBattleElementConfig.Name);
		if (data.Enabled)
		{
			EToggleState val = (EToggleState)(data.Selected ? 1 : 0);
			GetExtendToggle(0).SetToggleState(val, false, false, false);
		}
		else
		{
			GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
		}
	}

	private void OnItemToggleClickInternal(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState2 = GetExtendToggle(0).GetToggleState();
		OnItemToggleStateChange?.Invoke(GridIndex, toggleState2);
	}
}
