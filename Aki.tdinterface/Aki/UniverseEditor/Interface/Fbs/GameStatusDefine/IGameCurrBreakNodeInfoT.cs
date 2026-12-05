using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IGameCurrBreakNodeInfoT
{
	public int Id { get; set; }

	public ENodeBreakMoment BreakMoment { get; set; }

	public List<IGameCurrBreakNodeInfo_RefVarsT> RefVars { get; set; }

	public IGameCurrBreakNodeInfoT()
	{
		Id = 0;
		BreakMoment = ENodeBreakMoment.Null;
		RefVars = null;
	}
}
