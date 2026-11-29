using System;

namespace Cysharp.Threading.Tasks.Internal;

internal static class RuntimeHelpersAbstraction
{
	private static class WellKnownNoReferenceContainsType<T>
	{
		public static readonly bool IsWellKnownType;

		static WellKnownNoReferenceContainsType()
		{
			IsWellKnownType = WellKnownNoReferenceContainsTypeInitialize(typeof(T));
		}
	}

	public static bool IsWellKnownNoReferenceContainsType<T>()
	{
		return WellKnownNoReferenceContainsType<T>.IsWellKnownType;
	}

	private static bool WellKnownNoReferenceContainsTypeInitialize(Type t)
	{
		if (t.IsPrimitive)
		{
			return true;
		}
		if (t.IsEnum)
		{
			return true;
		}
		if (t == typeof(DateTime))
		{
			return true;
		}
		if (t == typeof(DateTimeOffset))
		{
			return true;
		}
		if (t == typeof(Guid))
		{
			return true;
		}
		if (t == typeof(decimal))
		{
			return true;
		}
		if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return WellKnownNoReferenceContainsTypeInitialize(t.GetGenericArguments()[0]);
		}
		return false;
	}
}
