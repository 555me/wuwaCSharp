namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseBdProgressInfo
{
	TrapDefenseBdData BdData { get; }

	bool IsActive { get; }

	bool IsShowQualityArrow { get; }

	ETrapDefenseResKey QualityArrowRes { get; }
}
