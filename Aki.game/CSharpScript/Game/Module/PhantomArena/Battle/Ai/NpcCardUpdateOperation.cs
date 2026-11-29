using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class NpcCardUpdateOperation : NpcAiOperation
{
	public PhantomBattleNpcCardUpdateInfo Info { get; private set; }

	public NpcCardUpdateOperation(PhantomBattleNpcCardUpdateInfo info)
	{
		Info = info;
	}

	public override UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardDataByFightId = PhantomArenaBattleModel.Instance.OpponentData.GetCardDataByFightId(Info.CardUId);
		if (cardDataByFightId == null)
		{
			return UniTask.CompletedTask;
		}
		cardDataByFightId.NotifyRefreshCardData(new Dictionary<int, int>((IDictionary<int, int>)Info.Factors), (IEnumerable<int>)Info.LockFactor, Info.CanUnlimitedEvolve);
		return UniTask.CompletedTask;
	}
}
