using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDirectionConditionT
{
	public ECondition Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public int AngleInterval { get; set; }

	public ICheckDirectionConditionT()
	{
		Type = ECondition.CompareVar;
		Direction = null;
		AngleInterval = 0;
	}
}
