using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<ISurvivorsRougeSystemVarT> Vars { get; set; }

	public ISurvivorsRougeSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
