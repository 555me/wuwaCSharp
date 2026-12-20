using System.Resources;
using FxResources.System.Collections.NonGeneric;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Collections.NonGeneric.SR)));

	internal static string Argument_AddingDuplicate_OldAndNewKeys => GetResourceString("Argument_AddingDuplicate_OldAndNewKeys");

	internal static string Arg_ArrayPlusOffTooSmall => GetResourceString("Arg_ArrayPlusOffTooSmall");

	internal static string Arg_RankMultiDimNotSupported => GetResourceString("Arg_RankMultiDimNotSupported");

	internal static string Arg_RemoveArgNotFound => GetResourceString("Arg_RemoveArgNotFound");

	internal static string Argument_InvalidOffLen => GetResourceString("Argument_InvalidOffLen");

	internal static string ArgumentOutOfRange_IndexMustBeLess => GetResourceString("ArgumentOutOfRange_IndexMustBeLess");

	internal static string ArgumentOutOfRange_IndexMustBeLessOrEqual => GetResourceString("ArgumentOutOfRange_IndexMustBeLessOrEqual");

	internal static string ArgumentOutOfRange_SmallCapacity => GetResourceString("ArgumentOutOfRange_SmallCapacity");

	internal static string InvalidOperation_EmptyQueue => GetResourceString("InvalidOperation_EmptyQueue");

	internal static string InvalidOperation_EmptyStack => GetResourceString("InvalidOperation_EmptyStack");

	internal static string InvalidOperation_EnumEnded => GetResourceString("InvalidOperation_EnumEnded");

	internal static string InvalidOperation_EnumFailedVersion => GetResourceString("InvalidOperation_EnumFailedVersion");

	internal static string InvalidOperation_EnumNotStarted => GetResourceString("InvalidOperation_EnumNotStarted");

	internal static string InvalidOperation_EnumOpCantHappen => GetResourceString("InvalidOperation_EnumOpCantHappen");

	internal static string NotSupported_KeyCollectionSet => GetResourceString("NotSupported_KeyCollectionSet");

	internal static string NotSupported_SortedListNestedWrite => GetResourceString("NotSupported_SortedListNestedWrite");

	internal static bool UsingResourceKeys()
	{
		return s_usingResourceKeys;
	}

	private static string GetResourceString(string resourceKey)
	{
		if (UsingResourceKeys())
		{
			return resourceKey;
		}
		string result = null;
		try
		{
			result = ResourceManager.GetString(resourceKey);
		}
		catch (MissingManifestResourceException)
		{
		}
		return result;
	}

	internal static string Format(string resourceFormat, object p1, object p2)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray3<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1, p2);
	}
}
