using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlagChallengeSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IFlagChallengeSystemVarT> Vars { get; set; }

	public IFlagChallengeSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
