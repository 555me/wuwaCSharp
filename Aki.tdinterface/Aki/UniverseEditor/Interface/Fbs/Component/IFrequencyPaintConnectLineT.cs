namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintConnectLineT
{
	public EFrequencyPaintLineType Type { get; set; }

	public int EntityTarget { get; set; }

	public string EntityState { get; set; }

	public IFrequencyPaintConnectLineT()
	{
		Type = EFrequencyPaintLineType.Straight;
		EntityTarget = 0;
		EntityState = null;
	}
}
