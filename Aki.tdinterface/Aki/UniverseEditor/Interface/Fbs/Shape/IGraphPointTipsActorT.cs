namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IGraphPointTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Size { get; set; }

	public byte NullMask { get; set; }

	public IGraphPointTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Size = 0f;
		NullMask = 0;
	}
}
