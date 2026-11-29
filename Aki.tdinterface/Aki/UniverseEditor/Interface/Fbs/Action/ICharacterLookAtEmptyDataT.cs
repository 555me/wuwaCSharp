namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtEmptyDataT
{
	public ECharacterLookAt Type { get; set; }

	public ICharacterLookAtEmptyDataT()
	{
		Type = ECharacterLookAt.Empty;
	}
}
