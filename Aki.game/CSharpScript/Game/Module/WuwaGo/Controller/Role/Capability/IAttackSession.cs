using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public interface IAttackSession
{
	UniTask HitOrFinished { get; }

	UniTask Finished { get; }
}
