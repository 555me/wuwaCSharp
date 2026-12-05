using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamReflectionConfigT
{
	public IVectorInfoT NormalVector { get; set; }

	public IBeamReflectionConfigT()
	{
		NormalVector = null;
	}
}
