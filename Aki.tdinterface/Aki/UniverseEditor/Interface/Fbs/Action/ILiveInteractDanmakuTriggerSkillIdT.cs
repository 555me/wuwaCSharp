namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuTriggerSkillIdT
{
	public ELiveInteractDanmakuTriggerType Type { get; set; }

	public int SkillId { get; set; }

	public ILiveInteractDanmakuTriggerSkillIdT()
	{
		Type = ELiveInteractDanmakuTriggerType.SkillGenre;
		SkillId = 0;
	}
}
