using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityAttachTargetT
{
	public EAttachType Type { get; set; }

	public int EntityId { get; set; }

	public string AttachPoint { get; set; }

	public IVectorInfoT PosOffset { get; set; }

	public IEntityAttachTargetT()
	{
		Type = EAttachType.Actor;
		EntityId = 0;
		AttachPoint = null;
		PosOffset = null;
	}
}
