namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechascoutDragLongPressT
{
	public EMechascoutDragType Type { get; set; }

	public float LongPressDuration { get; set; }

	public IMechascoutDragLongPressT()
	{
		Type = EMechascoutDragType.Instant;
		LongPressDuration = 0f;
	}
}
