using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveInteractDanmakuTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTrigger Instance;

	public virtual ELiveInteractDanmakuTriggerType Type => (ELiveInteractDanmakuTriggerType)Instance.Type;

	public static ILiveInteractDanmakuTrigger Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveInteractDanmakuTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveInteractDanmakuTrigger
		{
			Instance = instance.Value
		};
	}
}
