using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class CardAttrOperation : NpcAiOperation
{
	public NpcPhantomBattleCardAttrInfo Info { get; private set; }

	public CardAttrOperation(NpcPhantomBattleCardAttrInfo info)
	{
		Info = info;
	}

	public override UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PhantomArenaBattleModel.Instance.RefreshFighterAttr(Info.CardFighterUId, new Dictionary<int, int>((IDictionary<int, int>)Info.BattleStatus));
		return UniTask.CompletedTask;
	}
}
