namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtUnlockDataT
{
	public ECharacterLookAt Type { get; set; }

	public ICharacterLookAtUnlockDataT()
	{
		Type = ECharacterLookAt.Empty;
	}
}
