using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DangoAbyssBattleTreasureItem : UiPanelBase
{
	private enum ERewardTreasureItemComponent
	{
		LightSprite
	}

	public float NeedPercentage;

	public int RewardId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void RefreshByCurrentPercentage(float currentPercentage)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(NeedPercentage <= currentPercentage);
		}
	}
}
