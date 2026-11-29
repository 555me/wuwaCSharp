using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

public class TrapDefensePhantomPointMarkView : TrapDefenseMarkView
{
	private static class EChildComponent
	{
		public const int Icon = 0;
	}

	public TrapDefensePhantomPointMarkView(int markId)
		: base(markId)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnBeforeShow()
	{
		RefreshIcon();
	}

	private void RefreshIcon()
	{
		UUISprite sprite = GetSprite(0);
		if (GetMarkData() is TrapDefensePhantomPointMarkItem trapDefensePhantomPointMarkItem && trapDefensePhantomPointMarkItem.IsActivated())
		{
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon2.SP_IconTowerDefenseMapIcon2", sprite, setSize: true, null, (bool _) =>
			{
				((UUIItem)sprite).SetUIActive(true);
			});
		}
		else
		{
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiFight/Atlas/TowerDefense/SP_IconTowerDefenseMapIcon1.SP_IconTowerDefenseMapIcon1", sprite, setSize: true, null, (bool _) =>
			{
				((UUIItem)sprite).SetUIActive(true);
			});
		}
	}

	public override void OnTowerDefenseStepUpdate(ETowerDefenseEventProcessStatus status)
	{
		if (status == ETowerDefenseEventProcessStatus.Ready)
		{
			RefreshIcon();
		}
	}
}
