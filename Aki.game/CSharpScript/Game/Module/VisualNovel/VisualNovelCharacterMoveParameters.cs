using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterMoveParameters
{
	public VisualNovelCharacterState TargetState { get; }

	public float Duration { get; }

	public LTweenEase Ease
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public UCurveFloat? Curve { get; }

	public VisualNovelCharacterMoveParameters(VisualNovelCharacterState targetState, float duration, LTweenEase ease, UCurveFloat? curve)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TargetState = targetState;
		Duration = duration;
		Ease = ease;
		Curve = curve;
	}
}
