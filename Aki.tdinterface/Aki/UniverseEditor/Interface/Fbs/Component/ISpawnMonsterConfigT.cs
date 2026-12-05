using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterConfigT
{
	public int Id { get; set; }

	public float DelayTime { get; set; }

	public List<int> TargetsToAwake { get; set; }

	public TSpawnMonsterCompleteConditionUnion CompleteCondition { get; set; }

	public ISpawnMonsterPreDependOnPrecedingT PreCondition { get; set; }

	public byte NullMask { get; set; }

	public ISpawnMonsterConfigT()
	{
		Id = 0;
		DelayTime = 0f;
		TargetsToAwake = null;
		CompleteCondition = null;
		PreCondition = null;
		NullMask = 0;
	}
}
