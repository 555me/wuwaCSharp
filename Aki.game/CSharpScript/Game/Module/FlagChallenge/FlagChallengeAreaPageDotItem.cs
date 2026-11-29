using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaPageDotItem : GridProxyAbstract<IFlagChallengeAreaPageDotItemData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIExtendToggle)) };
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(false);
	}

	public override void Refresh(IFlagChallengeAreaPageDotItemData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		EToggleState val = (EToggleState)(data.IsHighlight ? 1 : 0);
		extendToggle.SetToggleStateForce(val, false, false, false);
	}
}
