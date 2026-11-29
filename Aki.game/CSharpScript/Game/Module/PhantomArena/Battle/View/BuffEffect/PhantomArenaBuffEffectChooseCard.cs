using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.BuffEffect;

public class PhantomArenaBuffEffectChooseCard
{
	protected IBuffEffectData Data;

	protected PhantomArenaBuffEffectManager Manager;

	public PhantomArenaBuffEffectChooseCard(IBuffEffectData data, PhantomArenaBuffEffectManager manager)
	{
		Data = data;
		Manager = manager;
	}

	public void ShowChooseCard()
	{
		PhantomBattleCardSelectEffectCtx phantomBattleCardSelectEffectCtx = Data.Effect.PhantomBattleCardSelectEffectCtx;
		Manager.Proxy.ServerActionQueue.PushChooseCardAction(phantomBattleCardSelectEffectCtx);
	}
}
