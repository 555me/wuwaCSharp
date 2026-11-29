using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INightmareSettlementSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<INightmareSettlementSystemVarT> SystemVars { get; set; }

	public INightmareSettlementSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		SystemVars = null;
	}
}
