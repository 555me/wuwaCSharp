namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelTargetInfo : ITrapDefenseLevelTargetInfo
{
	public ETrapDefenseLevelTarget TargetType { get; set; }

	public string NameKey { get; set; } = "";

	public string IconKey { get; set; } = "";
}
