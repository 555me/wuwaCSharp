namespace UnrealEngine;

public static class GameplayTagExtensions
{
	public static int TagId(this FGameplayTag tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GameplayTagCache.GetOrCreateTagId(tag.TagName);
	}

	public static FName OriginalTagName(this FGameplayTag tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GameplayTagCache.GetOrCreateOriginalTagName(tag.TagName);
	}
}
