using System;
using System.Collections.Generic;
using System.Reflection;
using Aki.Config;

public static class BuffIdUtils
{
	[StaticVariableRuleIgnore]
	private static bool HasInitConfig = false;

	[StaticVariableRuleIgnore]
	private static HashSet<long> MechaSpecialBuffIds = new HashSet<long>();

	private static void LazyLoadConfig()
	{
		if (HasInitConfig)
		{
			return;
		}
		foreach (long item in ConfigCommonParamById.GetLong54ArrayConfig("MechaSpecialBuffs") ?? Array.Empty<long>())
		{
			MechaSpecialBuffIds.Add(item);
		}
		HasInitConfig = true;
	}

	public static bool CheckBuffInSpecialList(long checkBuffId)
	{
		LazyLoadConfig();
		if (MechaSpecialBuffIds.Contains(checkBuffId))
		{
			return true;
		}
		if (Array.IndexOf(SpecialIgnoreBuff.Values, checkBuffId) >= 0)
		{
			return true;
		}
		if (Array.IndexOf(SpecialIgnoreGaBuff.Values, checkBuffId) >= 0)
		{
			return true;
		}
		if (NoBroadCastBuff.Values.Contains(checkBuffId))
		{
			return true;
		}
		if (Array.IndexOf(new long[3] { 1900000014L, 1900000015L, 1900000017L }, checkBuffId) >= 0)
		{
			return true;
		}
		FieldInfo[] fields = typeof(BuffId).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsLiteral && !fieldInfo.IsInitOnly && Convert.ToInt64(fieldInfo.GetValue(null)) == checkBuffId)
			{
				return true;
			}
		}
		return false;
	}
}
