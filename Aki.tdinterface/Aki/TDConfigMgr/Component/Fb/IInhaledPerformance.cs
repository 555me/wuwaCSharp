using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhaledPerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhaledPerformance Instance;

	public virtual float InhaledTime => Instance.InhaledTime;

	public static IInhaledPerformance Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhaledPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhaledPerformance
		{
			Instance = instance.Value
		};
	}
}
