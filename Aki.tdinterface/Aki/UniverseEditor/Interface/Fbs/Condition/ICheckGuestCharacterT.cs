namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGuestCharacterT
{
	public ECondition Type { get; set; }

	public int GuestCharacterId { get; set; }

	public ICheckGuestCharacterT()
	{
		Type = ECondition.CompareVar;
		GuestCharacterId = 0;
	}
}
