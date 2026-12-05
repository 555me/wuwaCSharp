using System;
using System.Collections.Generic;
using Aki.Protocol;

public class GachaResult
{
	public GachaReward? Proto_GachaReward;

	public IReadOnlyList<GachaReward> Proto_ExtraRewards = Array.Empty<GachaReward>();

	public bool IsNew = true;

	public IReadOnlyList<GachaReward> Proto_TransformRewards = Array.Empty<GachaReward>();

	public GachaReward? Proto_BottomExtraReward;
}
