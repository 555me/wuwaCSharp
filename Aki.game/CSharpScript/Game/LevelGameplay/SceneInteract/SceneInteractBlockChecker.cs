using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public abstract class SceneInteractBlockChecker
{
	public abstract bool IsBlocked(Vector destLocation, ISceneInteractSearchParams @params, bool useAscendSegment, Func<bool, UTraceBaseElement, bool> filterTraceResult, bool debugDraw, AActor? describeIgnoreActor = null);

	public virtual void Dispose()
	{
	}
}
