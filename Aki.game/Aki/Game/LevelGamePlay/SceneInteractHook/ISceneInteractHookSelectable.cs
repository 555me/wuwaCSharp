using Aki.Game.LevelGamePlay.SceneInteract.Point;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public interface ISceneInteractHookSelectable : IEntitySceneInteractPoint, ISceneInteractPoint
{
	GrapplingHookPointComponent? GetCompatibilityBackend();

	HookInteractionRuntimeState? GetRuntimeState();

	bool CheckCondition();

	bool CheckRoleMatch(EntityHandle role);

	bool IsDisabled();

	bool IsInCooldown();

	bool IsInInvalidSceneItemState();

	bool WasRecentlyRenderedOnScreen();

	bool IsInRange(Vector roleLocation);

	bool IsInSectorAngle(Vector roleLocation);
}
