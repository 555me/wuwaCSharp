using System.Resources;
using FxResources.System.Memory;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Memory.SR)));

	internal static string EndPositionNotReached => GetResourceString("EndPositionNotReached");

	internal static string BufferWriterAdvancedTooFar => GetResourceString("BufferWriterAdvancedTooFar");

	internal static string BufferMaximumSizeExceeded => GetResourceString("BufferMaximumSizeExceeded");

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
