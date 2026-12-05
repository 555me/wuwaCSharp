using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhalationPerformanceType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhalationPerformanceType Instance;

	public virtual EInhalationPerformanceType Type => (EInhalationPerformanceType)Instance.Type;

	public static IInhalationPerformanceType Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhalationPerformanceType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhalationPerformanceType
		{
			Instance = instance.Value
		};
	}
}
