using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.SplineOrbitFollow;

public sealed class SplineOrbitFollowConfig
{
	public required Entity Target { get; init; }

	public int SplineId { get; init; }

	public required IReadOnlyList<SplineOrbitFollowPoint> Points { get; init; }

	public Func<bool>? CanContinue { get; init; }

	public EMovementMode MovementMode
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public byte CustomMovementMode { get; init; }

	public EMovementMode ExitMovementMode
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public byte ExitCustomMovementMode { get; init; }

	public Action<ELevelEventState>? Callback { get; init; }

	public Action<int>? SplinePointChanged { get; init; }

	public Action? Stopped { get; init; }

	public SplineOrbitFollowConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		MovementMode = (EMovementMode)5;
		ExitMovementMode = (EMovementMode)3;
		base._002Ector();
	}
}
