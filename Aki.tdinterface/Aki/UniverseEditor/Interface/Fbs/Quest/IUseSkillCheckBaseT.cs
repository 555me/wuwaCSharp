namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckBaseT
{
	public EUseSkillCheckType Type { get; set; }

	public IUseSkillCheckBaseT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
	}
}
