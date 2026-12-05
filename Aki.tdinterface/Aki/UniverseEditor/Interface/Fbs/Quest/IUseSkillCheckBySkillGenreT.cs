namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckBySkillGenreT
{
	public EUseSkillCheckType Type { get; set; }

	public ESkillCategory SkillGenre { get; set; }

	public IUseSkillCheckBySkillGenreT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
		SkillGenre = ESkillCategory.Normal;
	}
}
