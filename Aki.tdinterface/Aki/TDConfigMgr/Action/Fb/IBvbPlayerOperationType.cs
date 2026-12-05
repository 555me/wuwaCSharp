using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbPlayerOperationType Instance;

	public virtual EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public static IBvbPlayerOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbPlayerOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbPlayerOperationType
		{
			Instance = instance.Value
		};
	}
}
