namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableConnectorComponentT
{
	public bool Disabled { get; set; }

	public ICircuitConnectT Gameplay { get; set; }

	public byte NullMask { get; set; }

	public ITurntableConnectorComponentT()
	{
		Disabled = false;
		Gameplay = null;
		NullMask = 0;
	}
}
