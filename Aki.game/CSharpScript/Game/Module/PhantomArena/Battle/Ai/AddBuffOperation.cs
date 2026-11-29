using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public class AddBuffOperation : NpcAiOperation
{
	public PhantomBattleBuffTriggerInfo Info { get; private set; }

	public AddBuffOperation(PhantomBattleBuffTriggerInfo info)
	{
		Info = info;
	}

	public override UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
