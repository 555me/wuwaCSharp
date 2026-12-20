using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class ITeleportContextParam : ITeleportContext
{
	public required string ClientReason { get; set; }

	public FVectorDouble TargetPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public ETeleportMode? TeleportMode { get; set; }

	public IRotator? TargetRotation { get; set; }

	public IVector? TargetGravityDirect { get; set; }

	public IVector? TargetSpeed { get; set; }

	public Nullable ServerReason { get; set; }

	public TransitionOptionPb? Option { get; set; }

	public int? TransitionConfigId { get; set; }

	public bool? NeedRestoreCamera { get; set; }

	public GameCtxPb? GameCtx { get; set; }

	public Entity? ElevatorEntity { get; set; }

	public bool? DisableAutoFade { get; set; }

	public bool? IsBanMapSound { get; set; }

	public int? TeleportCfgId { get; set; }

	public bool? NeedRequestToServer { get; set; }

	public bool? NeedWaitStreaming { get; set; }

	public bool? KeepCameraRelativeRotation { get; set; }

	public bool? KeepSpeedRelativeRotation { get; set; }
}
