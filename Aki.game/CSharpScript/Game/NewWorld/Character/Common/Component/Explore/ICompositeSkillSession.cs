namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public interface ICompositeSkillSession
{
	ICompositeExploreSkillConfig Config { get; set; }

	bool EnterSent { get; set; }

	double CreatedTime { get; set; }
}
