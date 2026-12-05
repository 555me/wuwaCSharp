using System;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class TsAnimNotifyUtils
{
	public static bool CheckTags(bool needAnyTag, TMap<FGameplayTag, bool> playNeedTags, Func<int, bool> tagCheckFunc)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int num = playNeedTags.Num();
		if (needAnyTag)
		{
			for (int i = 0; i < num; i++)
			{
				FGameplayTag key = playNeedTags.GetKey(i);
				bool flag = playNeedTags.Get(key);
				if (tagCheckFunc(GameplayTagExtensions.TagId(key)) == flag)
				{
					return true;
				}
			}
			return false;
		}
		for (int j = 0; j < num; j++)
		{
			FGameplayTag key2 = playNeedTags.GetKey(j);
			bool flag2 = playNeedTags.Get(key2);
			if (tagCheckFunc(GameplayTagExtensions.TagId(key2)) != flag2)
			{
				return false;
			}
		}
		return true;
	}
}
