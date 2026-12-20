using System;
using System.Collections.Generic;

namespace Aki.Game.Module.Chronicle;

public class ChronicleFunFactData
{
	public int FunFactId;

	public int ContentId;

	public int ZoneId;

	public IReadOnlyList<int> UnlockFinishedConditionIds = Array.Empty<int>();

	public IReadOnlyList<int> JumpFinishedConditionGroupIds = Array.Empty<int>();

	public ChronicleFunFactState State = ChronicleFunFactState.Lock;

	public Nullable GetFunFactConfig()
	{
		return ChronicleConfig.Instance.GetFunFactById(FunFactId);
	}

	public Nullable GetContentConfig()
	{
		return ChronicleConfig.Instance.GetContentById(ContentId);
	}

	public bool IsUnlockConditionIdFinished(int conditionId)
	{
		return NoLinq.Contains<int>((IEnumerable<int>)UnlockFinishedConditionIds, conditionId);
	}

	public bool IsJumpConditionGroupFinished(int groupId)
	{
		return true;
	}
}
