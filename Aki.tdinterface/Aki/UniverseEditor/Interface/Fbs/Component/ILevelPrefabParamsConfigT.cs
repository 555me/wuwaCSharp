using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelPrefabParamsConfigT
{
	public string ReferenceActorKey { get; set; }

	public TParamsPresetUnion Params { get; set; }

	public ILevelPrefabParamsConfigT()
	{
		ReferenceActorKey = null;
		Params = null;
	}
}
