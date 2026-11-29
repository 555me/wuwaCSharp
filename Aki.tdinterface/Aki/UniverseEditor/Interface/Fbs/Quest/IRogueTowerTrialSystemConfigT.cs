using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRogueTowerTrialSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IRogueTowerTrialSystemVarT> Vars { get; set; }

	public IRogueTowerTrialSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
