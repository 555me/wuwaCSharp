namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtDataT
{
	public ECharacterLookAt Type { get; set; }

	public ICharacterLookAtDataT()
	{
		Type = ECharacterLookAt.Empty;
	}
}
