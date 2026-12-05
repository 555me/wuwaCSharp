using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractDanmakuTriggerBattleEvent : ILiveInteractDanmakuTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerBattleEvent Instance;

	public override ELiveInteractDanmakuTriggerType Type => (ELiveInteractDanmakuTriggerType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual int BattleEventId => Instance.BattleEventId;

	public static ILiveInteractDanmakuTriggerBattleEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerBattleEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerBattleEvent
		{
			Instance = instance.Value
		};
	}
}
