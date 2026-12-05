namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseLevelTargetItemData
{
	ITrapDefenseLevelTargetInfo Info { get; }

	int TargetValue { get; }

	int TargetStar { get; }

	bool IsFinish { get; }
}
