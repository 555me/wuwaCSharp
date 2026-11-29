namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicSpawnMonsterConfigT
{
	public int Id { get; set; }

	public float DelayTime { get; set; }

	public TSpawnMonsterCompleteConditionUnion CompleteCondition { get; set; }

	public ISpawnMonsterPreDependOnPrecedingT PreCondition { get; set; }

	public float Interval { get; set; }

	public IRandomPoolChooseT MonsterChooseType { get; set; }

	public ISpawnMonsterPointT PointChooseType { get; set; }

	public byte NullMask { get; set; }

	public IDynamicSpawnMonsterConfigT()
	{
		Id = 0;
		DelayTime = 0f;
		CompleteCondition = null;
		PreCondition = null;
		Interval = 0f;
		MonsterChooseType = null;
		PointChooseType = null;
		NullMask = 0;
	}
}
