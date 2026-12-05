namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventUiT
{
	public EClientEventUiType Type { get; set; }

	public IClientEventUiT()
	{
		Type = EClientEventUiType.PlayPiano;
	}
}
