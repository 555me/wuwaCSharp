namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleDragActorPlayTypeT
{
	public EToggleDragActorPlayType Type { get; set; }

	public IToggleDragActorPlayTypeT()
	{
		Type = EToggleDragActorPlayType.Enable;
	}
}
