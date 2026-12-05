using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareGameDifficultyT
{
	public ECondition Type { get; set; }

	public EVarCompare CompareType { get; set; }

	public EGameDifficultyType Difficulty { get; set; }

	public ICompareGameDifficultyT()
	{
		Type = ECondition.CompareVar;
		CompareType = EVarCompare.Eq;
		Difficulty = EGameDifficultyType.None;
	}
}
