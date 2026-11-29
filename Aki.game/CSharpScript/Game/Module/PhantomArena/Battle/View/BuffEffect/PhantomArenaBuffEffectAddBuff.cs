using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.BuffEffect;

public class PhantomArenaBuffEffectAddBuff
{
	protected IBuffEffectData Data;

	protected PhantomArenaBuffEffectManager Manager;

	public PhantomArenaBuffEffectAddBuff(IBuffEffectData data, PhantomArenaBuffEffectManager manager)
	{
		Data = data;
		Manager = manager;
	}

	public void ShowBuffEffect()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in Data.Effect.PhantomBattleAddBuffEffectCtx.PhantomBattleBuffId)
		{
			PhantomBattleBuff phantomBattleBuffConfig = PhantomArenaConfig.Instance.GetPhantomBattleBuffConfig(item);
			if (phantomBattleBuffConfig.BuffShowType != 0)
			{
				Manager.Proxy.ShowAddBuffEffect((EBuffShowType)phantomBattleBuffConfig.BuffShowType, Data.SelectFightIdList);
			}
		}
	}
}
