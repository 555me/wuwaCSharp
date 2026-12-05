using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

public class TrapDefenseMonsterMarkView : TrapDefenseMarkView
{
	private static class EChildComponent
	{
		public const int Icon = 0;
	}

	private ETrapDefenseEnemyType CurrentEnemyType;

	public TrapDefenseMonsterMarkView(int markId)
		: base(markId)
	{
		NeedUpdatePositionInner = true;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnStart()
	{
		GetRootItem().SetAlpha(0f);
		RefreshIcon();
	}

	private void RefreshIcon()
	{
		if (!(GetMarkData() is TrapDefenseMonsterMarkItem trapDefenseMonsterMarkItem) || trapDefenseMonsterMarkItem.EnemyType == CurrentEnemyType)
		{
			return;
		}
		CurrentEnemyType = trapDefenseMonsterMarkItem.EnemyType;
		UUISprite sprite = GetSprite(0);
		if (TowerDefenseEventController.Instance.ProcessStatus == ETowerDefenseEventProcessStatus.Ready)
		{
			SetSpriteByPath(TrapDefenseDefine.enemyResourcePreviewRecord[trapDefenseMonsterMarkItem.EnemyType], sprite, setSize: true, null, (bool _) =>
			{
				((UUIItem)sprite).SetUIActive(true);
			});
		}
		else
		{
			SetSpriteByPath(TrapDefenseDefine.enemyResourceBattleRecord[trapDefenseMonsterMarkItem.EnemyType], sprite, setSize: true, null, (bool _) =>
			{
				((UUIItem)sprite).SetUIActive(true);
			});
		}
	}

	public override void UpdatePosition(float scale, Vector2D centerOffset)
	{
		RefreshIcon();
		base.UpdatePosition(scale, centerOffset);
	}
}
