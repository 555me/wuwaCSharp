using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISpecificMonsterDeadPositionT
{
	public ESpecificDeadMonsterType MonsterType { get; set; }

	public TVarRefUnion Var { get; set; }

	public bool IsIgnoreRot { get; set; }

	public byte NullMask { get; set; }

	public ISpecificMonsterDeadPositionT()
	{
		MonsterType = ESpecificDeadMonsterType.LastDead;
		Var = null;
		IsIgnoreRot = false;
		NullMask = 0;
	}
}
