using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.BattleUi;

public class MergeHeadStateInfo
{
	public int Id;

	public long? TreeId;

	public int NodeId;

	public string? MonsterGroupName;

	public IMonsterMergedHpBarSettings? MonsterMergedHpBarSettings;

	public bool IsVisible;

	public float TotalHp;

	public float TotalHpMax;

	public Dictionary<int, MergeHeadStateMonsterInfo> MonsterInfos = new Dictionary<int, MergeHeadStateMonsterInfo>();
}
