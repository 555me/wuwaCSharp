namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class INoiseBubbleTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public ENoiseBubbleColor Color { get; set; }

	public byte NullMask { get; set; }

	public INoiseBubbleTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Color = ENoiseBubbleColor.Green;
		NullMask = 0;
	}
}
