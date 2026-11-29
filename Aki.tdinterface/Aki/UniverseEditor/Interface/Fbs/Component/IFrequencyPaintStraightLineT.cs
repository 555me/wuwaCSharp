namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintStraightLineT
{
	public EFrequencyPaintLineType Type { get; set; }

	public IFrequencyPaintStraightLineT()
	{
		Type = EFrequencyPaintLineType.Straight;
	}
}
