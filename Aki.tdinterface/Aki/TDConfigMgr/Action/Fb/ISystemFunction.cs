using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISystemFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISystemFunction Instance;

	public virtual ESystemFunction Type => (ESystemFunction)Instance.Type;

	public static ISystemFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.ISystemFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISystemFunction
		{
			Instance = instance.Value
		};
	}
}
