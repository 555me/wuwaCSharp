namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckByFollowShooterSkillIdT
{
	public EUseSkillCheckType Type { get; set; }

	public int SkillId { get; set; }

	public IUseSkillCheckByFollowShooterSkillIdT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
		SkillId = 0;
	}
}
