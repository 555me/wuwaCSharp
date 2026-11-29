using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IKurotatoSystemVarT> Vars { get; set; }

	public IKurotatoSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
