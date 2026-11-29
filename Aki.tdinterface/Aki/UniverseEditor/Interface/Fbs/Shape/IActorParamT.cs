namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IActorParamT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public byte NullMask { get; set; }

	public IActorParamT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		NullMask = 0;
	}
}
