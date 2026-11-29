using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IGraphLineTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public IVectorInfoT Start { get; set; }

	public IVectorInfoT End { get; set; }

	public float Thickness { get; set; }

	public byte NullMask { get; set; }

	public IGraphLineTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Start = null;
		End = null;
		Thickness = 0f;
		NullMask = 0;
	}
}
