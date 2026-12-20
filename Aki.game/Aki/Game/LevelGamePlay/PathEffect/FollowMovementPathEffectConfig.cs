using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.PathEffect;

public class FollowMovementPathEffectConfig : IFollowMovementPathEffectConfig, IPathEffectLogicConfigBase
{
	public EPathEffectLogicType LogicType => EPathEffectLogicType.FollowMovement;

	public required float MaxPathLength { get; set; }

	public required float RollbackDistance { get; set; }

	public required float ResumeRadius { get; set; }

	public required float RecordMinDist { get; set; }

	public string? EffectPath { get; set; }

	public string? ResumeEffectPath { get; set; }

	public string? ResumeLoopAkEvent { get; set; }

	public string? BlockerBurstEffectPath { get; set; }

	public string? PickupEffectPath { get; set; }

	public string? BlockerMaterialPath { get; set; }

	public FName FollowSocketName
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

	public Vector? FollowSocketOffset { get; set; }

	public string? DisconnectPromptId { get; set; }

	public bool EnableDisconnectTrack { get; set; }

	public int DisconnectTrackMarkConfigId { get; set; }

	public float DisconnectTrackScreenEdgeMarginRatio { get; set; }

	public Nullable BlockerEventTag { get; set; }

	public float? ChaseDuration { get; set; }

	public FollowMovementPathEffectConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FollowSocketName = FName.NAME_None;
		base._002Ector();
	}
}
