using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenMotorRaceChallengeResultWithReturnT
{
	public ESystemType Type { get; set; }

	public TVarRefUnion Score { get; set; }

	public int RankS { get; set; }

	public int RankA { get; set; }

	public int RankB { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenMotorRaceChallengeResultWithReturnT()
	{
		Type = ESystemType.Shop;
		Score = null;
		RankS = 0;
		RankA = 0;
		RankB = 0;
		ReturnVar = null;
	}
}
