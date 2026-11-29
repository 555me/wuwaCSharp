using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveDanmakuOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuOperation Instance;

	public virtual ELiveDanmakuOperationType Type => (ELiveDanmakuOperationType)Instance.Type;

	public static ILiveDanmakuOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveDanmakuOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveDanmakuOperation
		{
			Instance = instance.Value
		};
	}
}
