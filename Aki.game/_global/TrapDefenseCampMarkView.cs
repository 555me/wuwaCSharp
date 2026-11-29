using System;
using System.Collections.Generic;
using UnrealEngine;

public class TrapDefenseCampMarkView : TrapDefenseMarkView
{
	private static class EChildComponent
	{
		public const int Icon = 0;
	}

	public TrapDefenseCampMarkView(int markId)
		: base(markId)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnBeforeShow()
	{
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath("/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon3.SP_IconTowerDefenseMapIcon3", sprite, setSize: true, null, (bool _) =>
		{
			((UUIItem)sprite).SetUIActive(true);
		});
	}
}
