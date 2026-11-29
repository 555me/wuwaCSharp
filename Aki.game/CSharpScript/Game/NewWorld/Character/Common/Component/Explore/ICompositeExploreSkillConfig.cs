namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public interface ICompositeExploreSkillConfig
{
	string Name { get; set; }

	int EntrySkillId { get; set; }

	int ExitSkillId { get; set; }
}
