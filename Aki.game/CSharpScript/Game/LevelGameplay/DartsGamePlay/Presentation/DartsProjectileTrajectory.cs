using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public readonly struct DartsProjectileTrajectory
{
	private const float MIN_DURATION_SECONDS = 0.0001f;

	private const float PARABOLIC_TANGENT_SCALE = 2f;

	public FVector Start
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public FVector Target
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public FVector UpAxis
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public float DurationSeconds { get; }

	public float EndParameter { get; }

	private FVector HorizontalDelta
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	private float VerticalDistance { get; }

	public DartsProjectileTrajectory(in FVector start, in FVector target, in FVector upAxis, float durationSeconds, float minimumHeightAboveTargetCm, float missContinueSeconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Target = target;
		UpAxis = upAxis;
		DurationSeconds = MathF.Max(0.0001f, durationSeconds);
		EndParameter = 1f + MathF.Max(0f, missContinueSeconds) / DurationSeconds;
		Start = ResolveStart(in start, in target, in upAxis, minimumHeightAboveTargetCm);
		float num = target.X - Start.X;
		float num2 = target.Y - Start.Y;
		float num3 = target.Z - Start.Z;
		VerticalDistance = num * upAxis.X + num2 * upAxis.Y + num3 * upAxis.Z;
		HorizontalDelta = new FVector(num - upAxis.X * VerticalDistance, num2 - upAxis.Y * VerticalDistance, num3 - upAxis.Z * VerticalDistance);
	}

	public static FVector ResolveStart(in FVector start, in FVector target, in FVector upAxis, float minimumHeightAboveTargetCm)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		float num = target.X - start.X;
		float num2 = target.Y - start.Y;
		float num3 = target.Z - start.Z;
		float num4 = num * upAxis.X + num2 * upAxis.Y + num3 * upAxis.Z;
		if (num4 <= 0f)
		{
			return start;
		}
		float num5 = num4 + MathF.Max(0f, minimumHeightAboveTargetCm);
		return new FVector(start.X + upAxis.X * num5, start.Y + upAxis.Y * num5, start.Z + upAxis.Z * num5);
	}

	public FVector Evaluate(float parameter)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		float num = parameter * parameter;
		return new FVector(Start.X + HorizontalDelta.X * parameter + UpAxis.X * VerticalDistance * num, Start.Y + HorizontalDelta.Y * parameter + UpAxis.Y * VerticalDistance * num, Start.Z + HorizontalDelta.Z * parameter + UpAxis.Z * VerticalDistance * num);
	}

	public FVector EvaluateTangent(float parameter)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		float num = 2f * VerticalDistance * parameter;
		return new FVector(HorizontalDelta.X + UpAxis.X * num, HorizontalDelta.Y + UpAxis.Y * num, HorizontalDelta.Z + UpAxis.Z * num);
	}
}
