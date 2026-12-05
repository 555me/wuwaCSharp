using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcPerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcPerformance Instance;

	public virtual string? EffectGroupDa => Instance.EffectGroupDa;

	public static IPasserbyNpcPerformance Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcPerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcPerformance
		{
			Instance = instance.Value
		};
	}
}
