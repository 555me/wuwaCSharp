namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAssistCharacterPosT
{
	public int Id { get; set; }

	public IPosAT Pos { get; set; }

	public ISetAssistCharacterPosT()
	{
		Id = 0;
		Pos = null;
	}
}
