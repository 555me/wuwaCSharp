using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointAttachTargetT
{
	public EAttachType Type { get; set; }

	public IVectorInfoT RelativePoint { get; set; }

	public IPointAttachTargetT()
	{
		Type = EAttachType.Actor;
		RelativePoint = null;
	}
}
