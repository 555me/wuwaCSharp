namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IBottomAlignSemiBoxTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float X { get; set; }

	public float Y { get; set; }

	public float Z { get; set; }

	public byte NullMask { get; set; }

	public IBottomAlignSemiBoxTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		X = 0f;
		Y = 0f;
		Z = 0f;
		NullMask = 0;
	}
}
