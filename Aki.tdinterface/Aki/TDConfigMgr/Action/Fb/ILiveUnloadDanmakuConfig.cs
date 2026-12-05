using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUnloadDanmakuConfig : ILiveDanmakuOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUnloadDanmakuConfig Instance;

	public override ELiveDanmakuOperationType Type => (ELiveDanmakuOperationType)Instance.Type;

	public virtual ELiveDanmakuClearType ClearType => (ELiveDanmakuClearType)Instance.ClearType;

	public static ILiveUnloadDanmakuConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUnloadDanmakuConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUnloadDanmakuConfig
		{
			Instance = instance.Value
		};
	}
}
