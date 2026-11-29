using System;
using CSharpScript.Core.Extension;

public static class EventArgsUtils
{
	public static void CastFail(Type except, Delegate handle, Enum name)
	{
		Log.Instance.Error((ELogModule)10, (ELogAuthor)3, $"Handle转Action失败，委托类型不匹配\n期望: {except}\n实际: {DelegateExtensions.GetDelegateInfo(handle)}", ("EventName", (object)name));
	}

	public static void CastFail(Type except, Delegate handle, long name)
	{
		Log.Instance.Error((ELogModule)10, (ELogAuthor)3, $"Handle转Action失败，委托类型不匹配\n期望: {except}\n实际: {DelegateExtensions.GetDelegateInfo(handle)}", ("EventName", (object)name));
	}
}
