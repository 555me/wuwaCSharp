using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientModifyEntityPrefabParamsT
{
	public EClientExecEntityPrefabOption Type { get; set; }

	public int EntityId { get; set; }

	public string ReferenceActorKey { get; set; }

	public TParamsPresetUnion Params { get; set; }

	public IClientModifyEntityPrefabParamsT()
	{
		Type = EClientExecEntityPrefabOption.ModifyPrefabParams;
		EntityId = 0;
		ReferenceActorKey = null;
		Params = null;
	}
}
