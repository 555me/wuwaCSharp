using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEntityDirectionT
{
	public int EntityId { get; set; }

	public IVectorInfoT GravityDirection { get; set; }

	public IEntityDirectionT()
	{
		EntityId = 0;
		GravityDirection = null;
	}
}
