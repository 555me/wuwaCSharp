namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtPlayerDataT
{
	public ECharacterLookAt Type { get; set; }

	public ICharacterLookAtPlayerDataT()
	{
		Type = ECharacterLookAt.Empty;
	}
}
