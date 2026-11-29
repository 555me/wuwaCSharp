using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RougeBattleAttributeFetterItem : GridProxyAbstract<IRogueBattleMapAttrFettersInfo>
{
	private int BondId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(IRogueBattleMapAttrFettersInfo data, bool isSelected, int gridIndex)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		BondId = data.ConfigId;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"Lv.{data.Level}", true);
		}
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(data.ConfigId);
		RogueResBond value = rogueResBond.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RogueBattleModel.Instance.CurrentMapSummaryBond = BondId;
		RogueBattleModel.Instance.IsMapSummaryBondJumping = true;
		EventSystem.Instance.Emit(EEventName.RogueResMapSummaryTeamToBondUpdate);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
