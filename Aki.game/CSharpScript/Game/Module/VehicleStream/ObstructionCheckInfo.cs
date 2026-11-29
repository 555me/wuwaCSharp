using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.VehicleStream;

public class ObstructionCheckInfo
{
	public bool HitChanged;

	public EObstructionCheckResult CheckResultType;

	public float HitDistance;

	public long HitEntityCreatureDataId;

	public Nullable HitEntityType;

	public float DistanceToKeep = 3f;

	public bool IsPlayer;

	public float PlayerHitDistance;

	public void Reset()
	{
		HitChanged = false;
		CheckResultType = EObstructionCheckResult.None;
		HitDistance = float.MaxValue;
		HitEntityCreatureDataId = 0L;
		DistanceToKeep = 0f;
		HitEntityType = null;
		IsPlayer = false;
		PlayerHitDistance = 0f;
	}

	public void DeepCopy(ObstructionCheckInfo info)
	{
		CheckResultType = info.CheckResultType;
		HitDistance = info.HitDistance;
		HitChanged = info.HitChanged;
		HitEntityCreatureDataId = info.HitEntityCreatureDataId;
		HitEntityType = info.HitEntityType;
		DistanceToKeep = info.DistanceToKeep;
		IsPlayer = info.IsPlayer;
		PlayerHitDistance = info.PlayerHitDistance;
	}

	public bool IsHitTargetChanged(ObstructionCheckInfo info)
	{
		if (CheckResultType != info.CheckResultType)
		{
			return true;
		}
		return HitEntityCreatureDataId != info.HitEntityCreatureDataId;
	}

	public void TryUpdateHitDistance(EObstructionCheckResult checkResult, long hitEntityCreatureDataId, EEntityType hitEntityType, float hitDistance, bool bPlayer = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!(hitDistance >= HitDistance))
		{
			CheckResultType = checkResult;
			HitEntityCreatureDataId = hitEntityCreatureDataId;
			HitEntityType = hitEntityType;
			HitDistance = hitDistance;
			IsPlayer = bPlayer;
			switch (checkResult)
			{
			case EObstructionCheckResult.TraceBlock:
				DistanceToKeep = (bPlayer ? 5f : 3f);
				break;
			case EObstructionCheckResult.CheckPlayerBlock:
				DistanceToKeep = 5f;
				break;
			case EObstructionCheckResult.SameRoadwayVehicleBlock:
				DistanceToKeep = 3f;
				break;
			case EObstructionCheckResult.NextRoadwayVehicleBlock:
				DistanceToKeep = 6f;
				break;
			}
		}
	}
}
