using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Ai;

public abstract class NpcAiOperation
{
	public abstract UniTask ExecuteAiOperation(PhantomArenaBattleProxy proxy);
}
