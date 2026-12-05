using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAiPointOffsetConfigT
{
	public float Radius { get; set; }

	public IVectorInfoT Normal { get; set; }

	public ILevelAiPointOffsetConfigT()
	{
		Radius = 0f;
		Normal = null;
	}
}
