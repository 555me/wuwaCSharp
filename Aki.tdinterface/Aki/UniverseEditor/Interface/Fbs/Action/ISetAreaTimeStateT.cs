namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaTimeStateT
{
	public TSetAreaTimeTypeUnion SetAreaTimeConfig { get; set; }

	public ISetAreaTimeStateT()
	{
		SetAreaTimeConfig = null;
	}
}
