using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintStrokeLine : IFrequencyPaintLineBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintStrokeLine Instance;

	public override EFrequencyPaintLineType Type => (EFrequencyPaintLineType)Instance.Type;

	public static IFrequencyPaintStrokeLine Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintStrokeLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintStrokeLine
		{
			Instance = instance.Value
		};
	}
}
