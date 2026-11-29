namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopTabData : ITrapDefenseBuildingDevelopTabData
{
	public ETrapDefenseBuildingDevelopTab TabType { get; set; }

	public string Icon { get; set; } = "";

	public string TabName { get; set; } = "";

	public ERedDotName? RedDot { get; set; }
}
