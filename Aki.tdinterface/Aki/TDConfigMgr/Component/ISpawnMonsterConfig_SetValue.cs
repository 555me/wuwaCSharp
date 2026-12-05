using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterConfig_SetValue
{
	public int Id;

	public float DelayTime;

	public List<int>? TargetsToAwake;

	public ISpawnMonsterCompleteCondition CompleteCondition;

	public ISpawnMonsterPreDependOnPreceding PreCondition;
}
