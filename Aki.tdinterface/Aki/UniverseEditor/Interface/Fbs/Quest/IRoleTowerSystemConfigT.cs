using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IRoleTowerSystemVarT> Vars { get; set; }

	public IRoleTowerSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
