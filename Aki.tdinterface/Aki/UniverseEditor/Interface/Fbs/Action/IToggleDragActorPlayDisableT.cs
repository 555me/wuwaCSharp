namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleDragActorPlayDisableT
{
	public EToggleDragActorPlayType Type { get; set; }

	public IToggleDragActorPlayDisableT()
	{
		Type = EToggleDragActorPlayType.Enable;
	}
}
