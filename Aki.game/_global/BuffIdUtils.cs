using System;
using System.Reflection;

public static class BuffIdUtils
{
	public static bool CheckBuffInSpecialList(long checkBuffId)
	{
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
