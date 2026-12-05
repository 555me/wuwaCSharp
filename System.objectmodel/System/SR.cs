using System.Resources;
using FxResources.System.ObjectModel;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.ObjectModel.SR)));

	internal static string ArgumentOutOfRange_InvalidThreshold => GetResourceString("ArgumentOutOfRange_InvalidThreshold");

	internal static string Argument_ItemNotExist => GetResourceString("Argument_ItemNotExist");

	internal static string Argument_AddingDuplicate => GetResourceString("Argument_AddingDuplicate");

	internal static string Arg_NonZeroLowerBound => GetResourceString("Arg_NonZeroLowerBound");

	internal static string Arg_ArrayPlusOffTooSmall => GetResourceString("Arg_ArrayPlusOffTooSmall");

	internal static string NotSupported_ReadOnlyCollection => GetResourceString("NotSupported_ReadOnlyCollection");

	internal static string ObservableCollectionReentrancyNotAllowed => GetResourceString("ObservableCollectionReentrancyNotAllowed");

	internal static string WrongActionForCtor => GetResourceString("WrongActionForCtor");

	internal static string MustBeResetAddOrRemoveActionForCtor => GetResourceString("MustBeResetAddOrRemoveActionForCtor");

	internal static string ResetActionRequiresNullItem => GetResourceString("ResetActionRequiresNullItem");

	internal static string ResetActionRequiresIndexMinus1 => GetResourceString("ResetActionRequiresIndexMinus1");

	internal static string Arg_RankMultiDimNotSupported => GetResourceString("Arg_RankMultiDimNotSupported");

	internal static string Arg_KeyNotFoundWithKey => GetResourceString("Arg_KeyNotFoundWithKey");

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

	internal static string Format(string resourceFormat, object p1)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray2<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1);
	}
}
