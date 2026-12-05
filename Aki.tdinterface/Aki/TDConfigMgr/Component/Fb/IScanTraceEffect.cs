using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IScanTraceEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IScanTraceEffect Instance;

	public virtual string Effect => Instance.Effect;

	public virtual int Target => Instance.Target;

	public static IScanTraceEffect Create(Aki.UniverseEditor.Interface.Fbs.Component.IScanTraceEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IScanTraceEffect
		{
			Instance = instance.Value
		};
	}
}
