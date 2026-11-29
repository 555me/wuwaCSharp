using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.TDConfigMgr.Component;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public sealed class HookInteractionCapability(ESceneInteractType interactType, IClientHookActionConfig? clientActions)
{
	public ESceneInteractType InteractType { get; } = interactType;

	public IClientHookActionConfig? ClientActions { get; } = clientActions;

	public EHookInteractorForm RequiredForm => HookInteractionTypeTraits.GetRequiredForm(InteractType);

	public ESceneInteractPointType PointType => HookInteractionTypeTraits.GetPointType(InteractType);

	public ESceneInteractSearchStrategyType SearchStrategyType => HookInteractionTypeTraits.GetSearchStrategyType(InteractType);
}
