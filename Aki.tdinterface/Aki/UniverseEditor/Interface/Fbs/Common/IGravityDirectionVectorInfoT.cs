using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionVectorInfoT
{
	public EGravityDirectionType Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public IGravityDirectionVectorInfoT()
	{
		Type = EGravityDirectionType.SelfRotation;
		Direction = null;
	}
}
