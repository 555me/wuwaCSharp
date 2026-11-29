using System;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public interface ITeleportContext
{
	string ClientReason { get; }

	FVectorDouble TargetPosition { get; }

	ETeleportMode? TeleportMode { get; }

	IRotator? TargetRotation { get; }

	IVector? TargetGravityDirect { get; }

	IVector? TargetSpeed { get; }

	Nullable ServerReason { get; }

	TransitionOptionPb? Option { get; }

	int? TransitionConfigId { get; }

	bool? NeedRestoreCamera { get; }

	GameCtxPb? GameCtx { get; }

	Entity? ElevatorEntity { get; }

	bool? DisableAutoFade { get; }

	bool? IsBanMapSound { get; }

	int? TeleportCfgId { get; }

	bool? NeedRequestToServer { get; }

	bool? NeedWaitStreaming { get; }

	bool? KeepCameraRelativeRotation { get; }

	bool? KeepSpeedRelativeRotation { get; }
}
