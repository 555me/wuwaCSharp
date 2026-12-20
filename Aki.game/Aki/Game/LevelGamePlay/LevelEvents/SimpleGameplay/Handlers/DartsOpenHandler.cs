using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using Cysharp.Threading.Tasks;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay.Handlers;

[SimpleGameplayOpenRequire(ESimpleGameplayOpenRequirement.BindCreatureData | ESimpleGameplayOpenRequirement.BindSelfEvents)]
public class DartsOpenHandler : ISimpleGameplayOpenHandler<IDartGameplay>, ISimpleGameplayOpenHandler, ISimpleGameplayHandlerBase
{
	public ESimpleGameplayType Type => (ESimpleGameplayType)29;

	public void Open(IDartGameplay config, OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DartsController.Instance.EnterGameplay(config, host.ContextEntityId.Value, host.FinishWithResultCallback));
	}
}
