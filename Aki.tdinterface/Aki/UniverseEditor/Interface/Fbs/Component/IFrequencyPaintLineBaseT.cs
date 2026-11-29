namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintLineBaseT
{
	public EFrequencyPaintLineType Type { get; set; }

	public IFrequencyPaintLineBaseT()
	{
		Type = EFrequencyPaintLineType.Straight;
	}
}
