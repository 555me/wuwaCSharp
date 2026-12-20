public static class MonsterDefine
{
	public static readonly int LevitationPitchTrackingTagId = GameplayTagDefine.EGameplayTagId["GameplayCue.Monster.Common.俯仰角追踪开启"];

	internal static readonly int InitialWaterBubbleTagId = GameplayTagDefine.EGameplayTagId["怪物.水下初始.水泡"];

	internal static readonly int InitialWaterBottomTagId = GameplayTagDefine.EGameplayTagId["怪物.水下初始.水底"];

	internal static readonly int InitialWaterMiddleTagId = GameplayTagDefine.EGameplayTagId["怪物.水下初始.水中"];

	public static readonly int WaterTagId = GameplayTagDefine.EGameplayTagId["怪物.水下"];

	public static readonly int WaterBubbleTagId = GameplayTagDefine.EGameplayTagId["怪物.水下.水泡"];

	public static readonly int WaterBottomTagId = GameplayTagDefine.EGameplayTagId["怪物.水下.水底"];

	public static readonly int WaterMiddleTagId = GameplayTagDefine.EGameplayTagId["怪物.水下.水中"];

	internal static int GetInitialWaterRuntimeTagId(BaseTagComponent tags)
	{
		if (tags.HasExactTag(InitialWaterBubbleTagId))
		{
			return WaterBubbleTagId;
		}
		if (tags.HasExactTag(InitialWaterBottomTagId))
		{
			return WaterBottomTagId;
		}
		if (!tags.HasExactTag(InitialWaterMiddleTagId))
		{
			return 0;
		}
		return WaterMiddleTagId;
	}
}
