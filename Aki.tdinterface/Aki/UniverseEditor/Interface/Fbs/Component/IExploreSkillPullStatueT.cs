namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillPullStatueT
{
	public EExploreSkillInteractType Type { get; set; }

	public ICategoryMatchingConditionT Condition { get; set; }

	public int StatueInteractPointId { get; set; }

	public IExploreSkillPullStatueT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		Condition = null;
		StatueInteractPointId = 0;
	}
}
