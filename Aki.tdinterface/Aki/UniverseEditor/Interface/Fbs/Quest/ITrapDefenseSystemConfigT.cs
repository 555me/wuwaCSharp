using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public int TrapDefenseId { get; set; }

	public List<ITrapDefenseSystemVarT> Vars { get; set; }

	public ITrapDefenseSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		TrapDefenseId = 0;
		Vars = null;
	}
}
