namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultInfo : ITrapDefenseResultInfo
{
	public int Value { get; set; }

	public ETrapDefenseResultType Type { get; set; }

	public int? Total { get; set; }

	public int? History { get; set; }
}
