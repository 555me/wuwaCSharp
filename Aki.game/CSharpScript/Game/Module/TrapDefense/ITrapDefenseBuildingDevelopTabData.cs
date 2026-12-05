namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseBuildingDevelopTabData
{
	ETrapDefenseBuildingDevelopTab TabType { get; set; }

	string Icon { get; set; }

	string TabName { get; set; }

	ERedDotName? RedDot { get; set; }
}
