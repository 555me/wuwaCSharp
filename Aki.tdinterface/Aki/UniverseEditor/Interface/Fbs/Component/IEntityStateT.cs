namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityStateT
{
	public string Type { get; set; }

	public string State { get; set; }

	public IEntityStateT()
	{
		Type = null;
		State = null;
	}
}
