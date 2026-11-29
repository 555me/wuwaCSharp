namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPathAdvanceReceiverT
{
	public string ConnectedState { get; set; }

	public string DisconnectedState { get; set; }

	public IConnectorPathAdvanceReceiverT()
	{
		ConnectedState = null;
		DisconnectedState = null;
	}
}
