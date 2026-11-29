namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPostAkEventTargetedT
{
	public EPostAkEvent Type { get; set; }

	public int EntityId { get; set; }

	public string AkEvent { get; set; }

	public IPostAkEventTargetedT()
	{
		Type = EPostAkEvent.Global;
		EntityId = 0;
		AkEvent = null;
	}
}
