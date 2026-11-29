using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFrequencyPaintEncloseLine : IFrequencyPaintLineBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintEncloseLine Instance;

	public override EFrequencyPaintLineType Type => (EFrequencyPaintLineType)Instance.Type;

	public static IFrequencyPaintEncloseLine Create(Aki.UniverseEditor.Interface.Fbs.Component.IFrequencyPaintEncloseLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaintEncloseLine
		{
			Instance = instance.Value
		};
	}
}
