namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintEncloseLineT
{
	public EFrequencyPaintLineType Type { get; set; }

	public IFrequencyPaintEncloseLineT()
	{
		Type = EFrequencyPaintLineType.Straight;
	}
}
