namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefensePauseInfo : ITrapDefensePauseInfo
{
	public ETrapDefensePauseInfoType Type { get; set; }

	public int? Value { get; set; }

	public int? MaxBatch { get; set; }
}
