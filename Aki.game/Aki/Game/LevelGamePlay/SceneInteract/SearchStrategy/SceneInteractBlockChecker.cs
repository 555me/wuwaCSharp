using System;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public abstract class SceneInteractBlockChecker
{
	public abstract bool IsBlocked(Vector destLocation, ISceneInteractSearchParams @params, bool useAscendSegment, Func<bool, UTraceBaseElement, bool> filterTraceResult, bool debugDraw, AActor? describeIgnoreActor = null, Vector? startLocation = null, string? debugTargetLabel = null);

	public virtual void Dispose()
	{
	}
}
