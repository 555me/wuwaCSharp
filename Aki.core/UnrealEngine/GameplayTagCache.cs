using System;
using System.Collections.Generic;
using CSharpScript.Typing;

namespace UnrealEngine;

public class GameplayTagCache : IStaticVariableResetter
{
	private static Dictionary<FName, int>? TagIdCache;

	private static Dictionary<FName, FName>? OriginalTagNameCache;

	static GameplayTagCache()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TagIdCache = new Dictionary<FName, int>();
		OriginalTagNameCache = new Dictionary<FName, FName>();
	}

	public static void ResetStaticDefaultValue()
	{
		TagIdCache = null;
		OriginalTagNameCache = null;
	}

	public static int GetOrCreateTagId(FName tagName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!TagIdCache.TryGetValue(tagName, out var value))
		{
			value = UGASBPLibrary.FnvHash(((object)tagName/*cast due to constrained. prefix*/).ToString());
			TagIdCache[tagName] = value;
		}
		return value;
	}

	public static FName GetOrCreateOriginalTagName(FName tagName)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!OriginalTagNameCache.TryGetValue(tagName, out var value))
		{
			value = FName.op_Implicit(GameplayTagsManager.GetOriginalTag(in tagName));
			OriginalTagNameCache[tagName] = value;
		}
		return value;
	}
}
