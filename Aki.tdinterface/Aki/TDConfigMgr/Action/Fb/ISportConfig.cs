using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISportConfig Instance;

	public virtual ESportStateType Type => (ESportStateType)Instance.Type;

	public static ISportConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISportConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISportConfig
		{
			Instance = instance.Value
		};
	}
}
