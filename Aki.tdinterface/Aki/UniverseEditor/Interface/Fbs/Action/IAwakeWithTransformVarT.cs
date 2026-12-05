using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAwakeWithTransformVarT
{
	public EAwakePosType Type { get; set; }

	public TVarRefUnion TransformVar { get; set; }

	public IAwakeWithTransformVarT()
	{
		Type = EAwakePosType.TransformVar;
		TransformVar = null;
	}
}
