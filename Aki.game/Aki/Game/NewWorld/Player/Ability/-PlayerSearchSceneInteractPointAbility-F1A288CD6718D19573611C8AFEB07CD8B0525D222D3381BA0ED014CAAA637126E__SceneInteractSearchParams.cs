using System;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

namespace Aki.Game.NewWorld.Player.Ability;

internal class _003CPlayerSearchSceneInteractPointAbility_003EF1A288CD6718D19573611C8AFEB07CD8B0525D222D3381BA0ED014CAAA637126E__SceneInteractSearchParams : ISceneInteractSearchParams
{
	public Vector CameraLocation { get; set; }

	public Vector CameraForward { get; set; }

	public Vector CurrentRoleLocation { get; set; }

	public EntityHandle? CurrentRoleEntityHandle { get; set; }

	public Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; }
}
