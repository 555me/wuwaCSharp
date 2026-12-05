namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPathAdvanceVisualT
{
	public EConnectorPathAdvanceVisualType Type { get; set; }

	public IConnectorPathAdvanceVisualT()
	{
		Type = EConnectorPathAdvanceVisualType.VasePlant;
	}
}
