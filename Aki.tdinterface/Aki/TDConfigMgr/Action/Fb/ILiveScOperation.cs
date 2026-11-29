using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveScOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveScOperation Instance;

	public virtual ELiveScOperationType Type => (ELiveScOperationType)Instance.Type;

	public static ILiveScOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveScOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveScOperation
		{
			Instance = instance.Value
		};
	}
}
