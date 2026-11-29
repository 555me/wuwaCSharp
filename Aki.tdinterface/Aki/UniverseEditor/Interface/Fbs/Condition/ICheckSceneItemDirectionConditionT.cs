using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSceneItemDirectionConditionT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public string RotatePoint { get; set; }

	public IVectorInfoT Direction { get; set; }

	public float AngleInterval { get; set; }

	public ICheckSceneItemDirectionConditionT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		RotatePoint = null;
		Direction = null;
		AngleInterval = 0f;
	}
}
