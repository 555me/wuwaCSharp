namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseLevelTargetInfo
{
	ETrapDefenseLevelTarget TargetType { get; }

	string NameKey { get; }

	string IconKey { get; }
}
