using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public class PhantomArenaTweenLogic
{
	public Action? StartCallback;

	public required Action CompleteCallback;

	public required UCurveFloat LocationCurveX;

	public required UCurveFloat LocationCurveY;

	public float? DurationTime;
}
