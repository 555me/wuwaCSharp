namespace Aki.TDConfigMgr.Component;

public class IDynamicSpawnMonsterConfig_SetValue
{
	public int Id;

	public float DelayTime;

	public ISpawnMonsterCompleteCondition CompleteCondition;

	public ISpawnMonsterPreDependOnPreceding PreCondition;

	public float? Interval;

	public IRandomPoolChoose MonsterChooseType;

	public ISpawnMonsterPoint PointChooseType;
}
