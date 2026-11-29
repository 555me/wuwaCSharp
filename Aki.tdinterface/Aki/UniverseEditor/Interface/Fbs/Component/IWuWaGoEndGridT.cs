namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoEndGridT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public IWuWaGoEndGridT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
	}
}
