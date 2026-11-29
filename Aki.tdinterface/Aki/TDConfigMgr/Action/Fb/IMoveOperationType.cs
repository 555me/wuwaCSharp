using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoveOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoveOperationType Instance;

	public virtual EMoveOperationType Type => (EMoveOperationType)Instance.Type;

	public static IMoveOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoveOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoveOperationType
		{
			Instance = instance.Value
		};
	}
}
