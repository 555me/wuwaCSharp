namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISplineTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public int EntityId { get; set; }

	public byte NullMask { get; set; }

	public ISplineTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		EntityId = 0;
		NullMask = 0;
	}
}
