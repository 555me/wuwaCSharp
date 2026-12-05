using System;
using System.Collections.Generic;
using CSharpScript.Core.Utils.StaticVariableReset;
using UnrealEngine;

[StaticVariablePriority(100)]
public class FNameUtil : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	public static readonly FName EMPTY;

	[StaticVariableRuleIgnore]
	public static readonly FName NONE;

	private static Dictionary<string, FName>? _cacheNameMap;

	private static Dictionary<string, FName> CacheNameMap => _cacheNameMap;

	static FNameUtil()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EMPTY = new FName("");
		NONE = FName.NAME_None;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static Nullable GetDynamicFName(string? key)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		if (!CacheNameMap.TryGetValue(key, out var value))
		{
			value = new FName(key);
			CacheNameMap[key] = value;
		}
		return value;
	}

	public static FName GetCheckDynamicFName(string key)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = GetDynamicFName(key);
		if (!dynamicFName.HasValue)
		{
			return FName.NAME_None;
		}
		return dynamicFName.Value;
	}

	public static bool IsEmpty(Nullable content)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (content.HasValue)
		{
			Nullable val = content;
			FName eMPTY = EMPTY;
			if (!val.HasValue)
			{
				return false;
			}
			return val.GetValueOrDefault() == eMPTY;
		}
		return true;
	}

	public static bool IsNothing(Nullable content)
	{
		return IsEmpty(content);
	}

	public static bool IsNothing(FName content)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return content == NONE;
	}

	public static void CreateStaticDefaultValue()
	{
		_cacheNameMap = new Dictionary<string, FName>();
	}

	public static void ResetStaticDefaultValue()
	{
		_cacheNameMap = null;
	}
}
