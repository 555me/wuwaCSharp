namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITurntableConnectorUiGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public int EntityId { get; set; }

	public ITurntableConnectorUiGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		EntityId = 0;
	}
}
