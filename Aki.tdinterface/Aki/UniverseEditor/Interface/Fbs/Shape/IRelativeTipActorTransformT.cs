using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IRelativeTipActorTransformT
{
	public ETipsActorTransformType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public int RelativeEntityId { get; set; }

	public IRelativeTipActorTransformT()
	{
		Type = ETipsActorTransformType.Absolute;
		Pos = null;
		Rot = null;
		RelativeEntityId = 0;
	}
}
