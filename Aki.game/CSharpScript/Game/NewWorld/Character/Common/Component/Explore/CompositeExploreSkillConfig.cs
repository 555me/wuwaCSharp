namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class CompositeExploreSkillConfig : ICompositeExploreSkillConfig
{
	public required string Name { get; set; }

	public required int EntrySkillId { get; set; }

	public required int ExitSkillId { get; set; }
}
