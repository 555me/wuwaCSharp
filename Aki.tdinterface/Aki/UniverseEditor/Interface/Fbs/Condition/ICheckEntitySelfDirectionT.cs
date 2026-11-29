using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntitySelfDirectionT
{
	public ECondition Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public float Tolerance { get; set; }

	public ICheckEntitySelfDirectionT()
	{
		Type = ECondition.CompareVar;
		Direction = null;
		Tolerance = 0f;
	}
}
