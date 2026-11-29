using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRoleInhalation : IInhalationPerformanceType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRoleInhalation Instance;

	public override EInhalationPerformanceType Type => (EInhalationPerformanceType)Instance.Type;

	public static IRoleInhalation Create(Aki.UniverseEditor.Interface.Fbs.Component.IRoleInhalation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleInhalation
		{
			Instance = instance.Value
		};
	}
}
