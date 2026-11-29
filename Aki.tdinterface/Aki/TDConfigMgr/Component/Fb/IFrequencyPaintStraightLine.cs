using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintStraightLine : IFrequencyPaintLineBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintStraightLine Instance;

	public override EFrequencyPaintLineType Type => (EFrequencyPaintLineType)Instance.Type;

	public static IFrequencyPaintStraightLine Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintStraightLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintStraightLine
		{
			Instance = instance.Value
		};
	}
}
