using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveStopInteractDanmakuConfig : ILiveDanmakuOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveStopInteractDanmakuConfig Instance;

	public override ELiveDanmakuOperationType Type => (ELiveDanmakuOperationType)Instance.Type;

	public virtual ELiveDanmakuClearType ClearType => (ELiveDanmakuClearType)Instance.ClearType;

	public static ILiveStopInteractDanmakuConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveStopInteractDanmakuConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveStopInteractDanmakuConfig
		{
			Instance = instance.Value
		};
	}
}
