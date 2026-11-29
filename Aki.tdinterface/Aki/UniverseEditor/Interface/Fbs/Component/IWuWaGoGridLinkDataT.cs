namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoGridLinkDataT
{
	public EWuWaGoGridLinkType GridLinkType { get; set; }

	public EWuWaGoGridRotationType RotationType { get; set; }

	public IWuWaGoGridLinkDataT()
	{
		GridLinkType = EWuWaGoGridLinkType.EmptyGrid;
		RotationType = EWuWaGoGridRotationType.Front;
	}
}
