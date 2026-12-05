using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpawnEntityT
{
	public int EntityDataId { get; set; }

	public ITransformT Transform { get; set; }

	public TVarRefUnion Save { get; set; }

	public ISpawnEntityT()
	{
		EntityDataId = 0;
		Transform = null;
		Save = null;
	}
}
