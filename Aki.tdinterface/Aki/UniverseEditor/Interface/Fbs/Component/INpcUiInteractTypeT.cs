namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractTypeT
{
	public ENpcUiInteractType Type { get; set; }

	public INpcUiInteractTypeT()
	{
		Type = ENpcUiInteractType.HandInItem;
	}
}
