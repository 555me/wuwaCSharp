internal class BigRewardSlot
{
	public EBigRewardSlotKind Kind = EBigRewardSlotKind.None;

	public GachaAccumulateRewardData? Reward;

	public static BigRewardSlot MakeBig(GachaAccumulateRewardData reward)
	{
		return new BigRewardSlot
		{
			Kind = EBigRewardSlotKind.Big,
			Reward = reward
		};
	}

	public static BigRewardSlot MakeCyclic()
	{
		return new BigRewardSlot
		{
			Kind = EBigRewardSlotKind.Cyclic
		};
	}

	public static BigRewardSlot MakeNone()
	{
		return new BigRewardSlot();
	}
}
