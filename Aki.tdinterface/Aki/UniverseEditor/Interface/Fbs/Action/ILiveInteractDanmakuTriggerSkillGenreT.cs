namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuTriggerSkillGenreT
{
	public ELiveInteractDanmakuTriggerType Type { get; set; }

	public int SkillGenre { get; set; }

	public ILiveInteractDanmakuTriggerSkillGenreT()
	{
		Type = ELiveInteractDanmakuTriggerType.SkillGenre;
		SkillGenre = 0;
	}
}
