using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAutoConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAutoConfig Instance;

	public virtual bool IsCircle => Instance.IsCircle;

	public virtual int Interval => Instance.Interval;

	public static IAutoConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAutoConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAutoConfig
		{
			Instance = instance.Value
		};
	}
}
