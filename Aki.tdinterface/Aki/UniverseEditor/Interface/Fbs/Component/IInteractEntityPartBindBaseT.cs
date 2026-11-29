namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractEntityPartBindBaseT
{
	public EInteractEntityPartBindType Type { get; set; }

	public IInteractEntityPartBindBaseT()
	{
		Type = EInteractEntityPartBindType.Prefab;
	}
}
