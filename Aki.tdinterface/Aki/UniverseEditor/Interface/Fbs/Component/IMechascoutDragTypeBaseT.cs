namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechascoutDragTypeBaseT
{
	public EMechascoutDragType Type { get; set; }

	public IMechascoutDragTypeBaseT()
	{
		Type = EMechascoutDragType.Instant;
	}
}
