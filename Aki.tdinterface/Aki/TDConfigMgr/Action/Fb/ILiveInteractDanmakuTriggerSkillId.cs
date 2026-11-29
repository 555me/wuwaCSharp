using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractDanmakuTriggerSkillId : ILiveInteractDanmakuTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerSkillId Instance;

	public override ELiveInteractDanmakuTriggerType Type => (ELiveInteractDanmakuTriggerType)Instance.Type;

	public virtual int SkillId => Instance.SkillId;

	public static ILiveInteractDanmakuTriggerSkillId Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerSkillId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillId
		{
			Instance = instance.Value
		};
	}
}
