using System;

namespace CSharpScript.Game.Module.Plot;

public sealed class EntityControlRuntimeOptions
{
	public bool IsEnabled { get; init; }

	public Nullable CameraMode { get; init; }

	public bool HandlePlayer { get; init; }

	public bool HideSkipButton { get; init; }

	public bool UseSequenceCamera
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return CameraMode == (Nullable)0;
		}
	}

	public bool FollowSequencePlayer
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			return (int)CameraMode.GetValueOrDefault() == 1;
		}
	}
}
