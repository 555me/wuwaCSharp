namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterInteractPointT
{
	public EExploreSkillInteractType Type { get; set; }

	public IThrowFollowShooterInteractConfigT ThrowInteractConfig { get; set; }

	public IFollowShooterInteractPointT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		ThrowInteractConfig = null;
	}
}
