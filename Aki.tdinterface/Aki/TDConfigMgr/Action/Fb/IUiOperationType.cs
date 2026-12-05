using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUiOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUiOperationType Instance;

	public virtual EUiOperationType Type => (EUiOperationType)Instance.Type;

	public static IUiOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IUiOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUiOperationType
		{
			Instance = instance.Value
		};
	}
}
