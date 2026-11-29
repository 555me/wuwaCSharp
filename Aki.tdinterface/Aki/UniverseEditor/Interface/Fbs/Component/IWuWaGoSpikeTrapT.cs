namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoSpikeTrapT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public IWuWaGoSpikeTrapT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
	}
}
