using System;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.PathEffect;

public interface IFollowMovementPathEffectConfig : IPathEffectLogicConfigBase
{
	float MaxPathLength { get; set; }

	float RollbackDistance { get; set; }

	float ResumeRadius { get; set; }

	float RecordMinDist { get; set; }

	string? EffectPath { get; set; }

	string? ResumeEffectPath { get; set; }

	string? ResumeLoopAkEvent { get; set; }

	string? BlockerBurstEffectPath { get; set; }

	string? PickupEffectPath { get; set; }

	string? BlockerMaterialPath { get; set; }

	FName FollowSocketName { get; set; }

	Vector? FollowSocketOffset { get; set; }

	string? DisconnectPromptId { get; set; }

	bool EnableDisconnectTrack { get; set; }

	int DisconnectTrackMarkConfigId { get; set; }

	float DisconnectTrackScreenEdgeMarginRatio { get; set; }

	Nullable BlockerEventTag { get; set; }

	float? ChaseDuration { get; set; }
}
