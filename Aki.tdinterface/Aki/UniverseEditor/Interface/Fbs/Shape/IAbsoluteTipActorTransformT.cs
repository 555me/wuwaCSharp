using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IAbsoluteTipActorTransformT
{
	public ETipsActorTransformType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IAbsoluteTipActorTransformT()
	{
		Type = ETipsActorTransformType.Absolute;
		Pos = null;
		Rot = null;
	}
}
