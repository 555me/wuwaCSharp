using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPrefabCompTransformItemT
{
	public bool IsAbsolute { get; set; }

	public IVectorInfoT Value { get; set; }

	public IPrefabCompTransformItemT()
	{
		IsAbsolute = false;
		Value = null;
	}
}
