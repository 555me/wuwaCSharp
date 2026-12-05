namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEasterEggTrackingEventT
{
	public ETrackingEventType Type { get; set; }

	public int EasterEggId { get; set; }

	public IEasterEggTrackingEventT()
	{
		Type = ETrackingEventType.EasterEgg;
		EasterEggId = 0;
	}
}
