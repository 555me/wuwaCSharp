namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITargetPointTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public string Label { get; set; }

	public byte NullMask { get; set; }

	public ITargetPointTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Label = null;
		NullMask = 0;
	}
}
