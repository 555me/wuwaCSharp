namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuTriggerBattleEventT
{
	public ELiveInteractDanmakuTriggerType Type { get; set; }

	public int EntityId { get; set; }

	public int BattleEventId { get; set; }

	public ILiveInteractDanmakuTriggerBattleEventT()
	{
		Type = ELiveInteractDanmakuTriggerType.SkillGenre;
		EntityId = 0;
		BattleEventId = 0;
	}
}
