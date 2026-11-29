namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddEntityDecorationT
{
	public EEntityDecorationType Type { get; set; }

	public string DecorationId { get; set; }

	public IAddEntityDecorationT()
	{
		Type = EEntityDecorationType.Add;
		DecorationId = null;
	}
}
