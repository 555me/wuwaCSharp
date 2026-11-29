using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class GamerStatusOperation : NpcAiOperation
{
	public NpcPhantomBattleGamerStatusInfo Info { get; private set; }

	public GamerStatusOperation(NpcPhantomBattleGamerStatusInfo info)
	{
		Info = info;
	}

	public override UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Info.GamerIndex == 0)
		{
			PhantomArenaBattleModel.Instance.OpponentData.RefreshBattleStatus(new Dictionary<int, int>((IDictionary<int, int>)Info.BattleStatus));
		}
		else if (Info.GamerIndex == 1)
		{
			PhantomArenaBattleModel.Instance.OwnData.RefreshBattleStatus(new Dictionary<int, int>((IDictionary<int, int>)Info.BattleStatus));
		}
		return UniTask.CompletedTask;
	}
}
