using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

public class SpecialTagConfig
{
	private SpecialTagListener? TagListenerInfo;

	public void Init(BaseTagComponent? tagComp = null, BP_SpecialTagConfig_C? asset = null, Func<double, bool>? check = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (asset != null && tagComp != null)
		{
			int tag = GameplayTagExtensions.TagId(asset.SpecialTagListener.SpecialTagListener);
			List<int> list = new List<int>();
			TArray<FGameplayTag> gameplayTags = asset.SpecialTagListener.ForbidTagList.GameplayTags;
			for (int i = 0; i < gameplayTags.Num(); i++)
			{
				list.Add(GameplayTagExtensions.TagId(gameplayTags.Get(i)));
			}
			List<int> list2 = new List<int>();
			TArray<FGameplayTag> gameplayTags2 = asset.SpecialTagListener.TargetTagList.GameplayTags;
			for (int j = 0; j < gameplayTags2.Num(); j++)
			{
				list2.Add(GameplayTagExtensions.TagId(gameplayTags2.Get(j)));
			}
			TagListenerInfo = new SpecialTagListener();
			TagListenerInfo.InitTagListener(tagComp, tag, list, list2, check);
		}
	}

	public void Clear()
	{
		TagListenerInfo?.ClearTagListener();
	}

	public void UpdateCondition(double delta)
	{
		TagListenerInfo?.UpdateCondition(delta);
	}
}
