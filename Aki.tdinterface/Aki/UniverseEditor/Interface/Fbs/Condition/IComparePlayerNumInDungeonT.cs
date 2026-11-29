using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IComparePlayerNumInDungeonT
{
	public ECondition Type { get; set; }

	public ECompare CompareType { get; set; }

	public TVarRefUnion CompareValue { get; set; }

	public IComparePlayerNumInDungeonT()
	{
		Type = ECondition.CompareVar;
		CompareType = ECompare.Eq;
		CompareValue = null;
	}
}
