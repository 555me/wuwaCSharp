namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdProgressInfo : ITrapDefenseBdProgressInfo
{
	public TrapDefenseBdData BdData { get; set; }

	public bool IsActive { get; set; }

	public bool IsShowQualityArrow { get; set; }

	public ETrapDefenseResKey QualityArrowRes { get; set; }
}
