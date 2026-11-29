namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientFollowShooterPlaySkillT
{
	public EClientFollowShooterLeisureInteractType Type { get; set; }

	public int SkillId { get; set; }

	public IClientFollowShooterPlaySkillT()
	{
		Type = EClientFollowShooterLeisureInteractType.PlayAnimation;
		SkillId = 0;
	}
}
