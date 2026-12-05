namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckBySkillIdT
{
	public EUseSkillCheckType Type { get; set; }

	public int SkillId { get; set; }

	public IUseSkillCheckBySkillIdT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
		SkillId = 0;
	}
}
