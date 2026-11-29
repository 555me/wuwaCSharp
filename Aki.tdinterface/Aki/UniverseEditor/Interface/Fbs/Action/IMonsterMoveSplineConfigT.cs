namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterMoveSplineConfigT
{
	public int TargetEntityId { get; set; }

	public int SplineEntityId { get; set; }

	public bool IsStrict { get; set; }

	public byte NullMask { get; set; }

	public IMonsterMoveSplineConfigT()
	{
		TargetEntityId = 0;
		SplineEntityId = 0;
		IsStrict = false;
		NullMask = 0;
	}
}
