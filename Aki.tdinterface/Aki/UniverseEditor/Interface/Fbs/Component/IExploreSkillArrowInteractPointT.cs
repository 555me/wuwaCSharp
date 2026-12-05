namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillArrowInteractPointT
{
	public EExploreSkillInteractType Type { get; set; }

	public float MinDistance { get; set; }

	public float InteractWaitTime { get; set; }

	public float ShootWaitTime { get; set; }

	public IExploreSkillArrowInteractPointT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		MinDistance = 0f;
		InteractWaitTime = 0f;
		ShootWaitTime = 0f;
	}
}
