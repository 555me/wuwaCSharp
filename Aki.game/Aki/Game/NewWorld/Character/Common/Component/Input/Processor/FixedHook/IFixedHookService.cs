using Cysharp.Threading.Tasks;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

public interface IFixedHookService
{
	bool TryGetTargetSnapshot(out FixedHookTargetSnapshot snapshot);

	UniTask<bool> TryBeginFromHandoffAsync(FixedHookHandoff handoff, SceneInteractInputContext inputContext, long leaseToken);
}
