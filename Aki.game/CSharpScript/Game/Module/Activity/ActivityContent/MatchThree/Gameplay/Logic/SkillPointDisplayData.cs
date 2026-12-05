namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public readonly struct SkillPointDisplayData(int energyNode, string? icon, bool charged, bool released)
{
	public readonly int EnergyNode = energyNode;

	public readonly string? Icon = icon;

	public readonly bool Charged = charged;

	public readonly bool Released = released;
}
