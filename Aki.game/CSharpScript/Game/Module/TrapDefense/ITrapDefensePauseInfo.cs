namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefensePauseInfo
{
	ETrapDefensePauseInfoType Type { get; set; }

	int? Value { get; set; }

	int? MaxBatch { get; set; }
}
