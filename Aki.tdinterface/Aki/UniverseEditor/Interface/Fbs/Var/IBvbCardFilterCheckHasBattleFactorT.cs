using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterCheckHasBattleFactorT
{
	public EBvbCardFilterType Type { get; set; }

	public List<int> BattleFactorList { get; set; }

	public IBvbCardFilterCheckHasBattleFactorT()
	{
		Type = EBvbCardFilterType.CompareCost;
		BattleFactorList = null;
	}
}
