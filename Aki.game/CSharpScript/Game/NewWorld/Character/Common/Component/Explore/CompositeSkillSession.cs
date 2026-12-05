namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class CompositeSkillSession : ICompositeSkillSession
{
	public required ICompositeExploreSkillConfig Config { get; set; }

	public required bool EnterSent { get; set; }

	public required double CreatedTime { get; set; }
}
