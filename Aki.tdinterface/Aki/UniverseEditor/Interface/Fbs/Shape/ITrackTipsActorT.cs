namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITrackTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public int EntityId { get; set; }

	public float Width { get; set; }

	public byte NullMask { get; set; }

	public ITrackTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		EntityId = 0;
		Width = 0f;
		NullMask = 0;
	}
}
