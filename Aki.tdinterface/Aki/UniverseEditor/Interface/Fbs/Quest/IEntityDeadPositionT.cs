using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEntityDeadPositionT
{
	public int EntityId { get; set; }

	public TVarRefUnion Var { get; set; }

	public bool IsIgnoreRot { get; set; }

	public byte NullMask { get; set; }

	public IEntityDeadPositionT()
	{
		EntityId = 0;
		Var = null;
		IsIgnoreRot = false;
		NullMask = 0;
	}
}
