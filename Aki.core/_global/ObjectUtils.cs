using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnrealEngine;

public static class ObjectUtils
{
	public static void CopyValue(object copyObj, object obj)
	{
	}

	public static bool IsValid([NotNullWhen(true)] UObject? obj)
	{
		if (obj == null)
		{
			return false;
		}
		return ((UnrealObject)obj).IsValid();
	}

	public static bool SoftObjectPathIsValid(FSoftObjectPath? objPath)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)objPath == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		return !FNameUtil.IsNothing(objPath.AssetPathName);
	}

	public static bool SoftObjectReferenceValid<T>(TSoftObjectPtr<T> objRef) where T : UnrealUObject
	{
		string text = ((FSoftObjectPtr)objRef).ToAssetPathName();
		if (text != null && text.Length > 0)
		{
			return text != "None";
		}
		return false;
	}

	public static List<FGameplayTag> GetGameplayTags(IReadOnlyList<string> tagNames)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<FGameplayTag> list = new List<FGameplayTag>();
		foreach (string tagName in tagNames)
		{
			Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(tagName);
			if (gameplayTagByName.HasValue)
			{
				list.Add(gameplayTagByName.Value);
			}
		}
		return list;
	}

	public static T? GetRandomArrayItem<T>(IList<T> array)
	{
		int count = array.Count;
		if (count > 0)
		{
			int num = 0;
			if (count > 1)
			{
				num = (int)MathUtils.Instance.GetRandomRange(0.0, count);
				if (num == count)
				{
					num--;
				}
			}
			return array[num];
		}
		return default;
	}

	public static T? GetRandomStructArrayItem<T>(IList<T> array) where T : struct
	{
		if (array.Count > 0)
		{
			return GetRandomArrayItem(array);
		}
		return null;
	}

	public static IList<T> ueArrayToArray<T>(TArray<T> array)
	{
		int num = array.Num();
		List<T> list = new List<T>();
		for (int i = 0; i < num; i++)
		{
			list.Add(array.Get(i));
		}
		return list;
	}
}
