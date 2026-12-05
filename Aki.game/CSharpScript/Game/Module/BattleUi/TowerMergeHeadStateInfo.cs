using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class TowerMergeHeadStateInfo
{
	public int MainMonsterInfoId;

	public bool IsVisible;

	public float TotalHp;

	public float TotalHpMax;

	public Dictionary<int, TowerMergeHeadStateMonsterInfo> MonsterInfos = new Dictionary<int, TowerMergeHeadStateMonsterInfo>();
}
