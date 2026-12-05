namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintStrokeLineT
{
	public EFrequencyPaintLineType Type { get; set; }

	public IFrequencyPaintStrokeLineT()
	{
		Type = EFrequencyPaintLineType.Straight;
	}
}
