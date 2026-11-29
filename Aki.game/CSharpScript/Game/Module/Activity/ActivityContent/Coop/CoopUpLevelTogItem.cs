using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopUpLevelTogItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUIArtText)),
			(6, typeof(UUIArtText))
		};
	}

	public void RefreshView(CoopLevelData levelData)
	{
		ECoopLevelStatus state = levelData.State;
		GetItem(3).SetUIActive(state == ECoopLevelStatus.Doing);
		GetItem(0).SetUIActive(state == ECoopLevelStatus.Doing);
		GetItem(1).SetUIActive(state == ECoopLevelStatus.Lock);
		GetItem(2).SetUIActive(state >= ECoopLevelStatus.Reward);
		SetRomaNumArtTxt(levelData.Level);
	}

	public void SetRomaNumArtTxt(int num)
	{
		GetArtText(5).SetText(num.ToString());
		GetArtText(6).SetText(num.ToString());
		GetArtText(4).SetText(num.ToString());
	}
}
