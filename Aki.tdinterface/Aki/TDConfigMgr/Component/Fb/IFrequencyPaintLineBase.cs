using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintLineBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintLineBase Instance;

	public virtual EFrequencyPaintLineType Type => (EFrequencyPaintLineType)Instance.Type;

	public static IFrequencyPaintLineBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintLineBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintLineBase
		{
			Instance = instance.Value
		};
	}
}
