namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseResultInfo
{
	int Value { get; set; }

	ETrapDefenseResultType Type { get; set; }

	int? Total { get; set; }

	int? History { get; set; }
}
