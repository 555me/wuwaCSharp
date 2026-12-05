namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddGuestCharacterT
{
	public int GuestCharacterId { get; set; }

	public IActiveRangeT ActiveRange { get; set; }

	public IAddGuestCharacterT()
	{
		GuestCharacterId = 0;
		ActiveRange = null;
	}
}
