using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractDanmakuTriggerSkillGenre : ILiveInteractDanmakuTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerSkillGenre Instance;

	public override ELiveInteractDanmakuTriggerType Type => (ELiveInteractDanmakuTriggerType)Instance.Type;

	public virtual int SkillGenre => Instance.SkillGenre;

	public static ILiveInteractDanmakuTriggerSkillGenre Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTriggerSkillGenre? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractDanmakuTriggerSkillGenre
		{
			Instance = instance.Value
		};
	}
}
