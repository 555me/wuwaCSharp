namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterGroupNewT
{
	public int CharacterId { get; set; }

	public bool IsAiCharacter { get; set; }

	public ICharacterGroupNewT()
	{
		CharacterId = 0;
		IsAiCharacter = false;
	}
}
