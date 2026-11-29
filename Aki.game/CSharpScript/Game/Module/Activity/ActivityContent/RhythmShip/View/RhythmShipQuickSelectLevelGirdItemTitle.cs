using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipQuickSelectLevelGirdItemTitle : SyncGridProxyAbstract<RhythmShipQuickSelectLevelData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void Refresh(RhythmShipQuickSelectLevelData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleText);
	}
}
