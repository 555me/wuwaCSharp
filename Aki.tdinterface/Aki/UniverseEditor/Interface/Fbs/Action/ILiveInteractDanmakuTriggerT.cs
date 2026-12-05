namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuTriggerT
{
	public ELiveInteractDanmakuTriggerType Type { get; set; }

	public ILiveInteractDanmakuTriggerT()
	{
		Type = ELiveInteractDanmakuTriggerType.SkillGenre;
	}
}
