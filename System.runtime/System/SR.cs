using System.Resources;
using FxResources.System.Runtime.Numerics;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Runtime.Numerics.SR)));

	internal static string Arg_HexStyleNotSupported => GetResourceString("Arg_HexStyleNotSupported");

	internal static string Argument_BadFormatSpecifier => GetResourceString("Argument_BadFormatSpecifier");

	internal static string Argument_InvalidNumberStyles => GetResourceString("Argument_InvalidNumberStyles");

	internal static string Argument_InvalidHexStyle => GetResourceString("Argument_InvalidHexStyle");

	internal static string Argument_MinMaxValue => GetResourceString("Argument_MinMaxValue");

	internal static string Argument_MustBeBigInt => GetResourceString("Argument_MustBeBigInt");

	internal static string ArgumentOutOfRange_NeedNonNegNum => GetResourceString("ArgumentOutOfRange_NeedNonNegNum");

	internal static string Format_TooLarge => GetResourceString("Format_TooLarge");

	internal static string Overflow_BigIntInfinity => GetResourceString("Overflow_BigIntInfinity");

	internal static string Overflow_NotANumber => GetResourceString("Overflow_NotANumber");

	internal static string Overflow_ParseBigInteger => GetResourceString("Overflow_ParseBigInteger");

	internal static string Overflow_Int32 => GetResourceString("Overflow_Int32");

	internal static string Overflow_Int64 => GetResourceString("Overflow_Int64");

	internal static string Overflow_Int128 => GetResourceString("Overflow_Int128");

	internal static string Overflow_UInt32 => GetResourceString("Overflow_UInt32");

	internal static string Overflow_UInt64 => GetResourceString("Overflow_UInt64");

	internal static string Overflow_UInt128 => GetResourceString("Overflow_UInt128");

	internal static string Overflow_Decimal => GetResourceString("Overflow_Decimal");

	internal static string Overflow_Negative_Unsigned => GetResourceString("Overflow_Negative_Unsigned");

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

	internal static string Format(string resourceFormat, object? p1)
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

	internal static string Format(string resourceFormat, object? p1, object? p2)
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

	internal static string Format(string resourceFormat, object? p1, object? p2, object? p3)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray4<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			buffer[3] = p3;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(resourceFormat, p1, p2, p3);
	}

	internal static string Format(string resourceFormat, params object?[]? args)
	{
		if (args != null)
		{
			if (UsingResourceKeys())
			{
				return resourceFormat + ", " + string.Join(", ", args);
			}
			return string.Format(resourceFormat, args);
		}
		return resourceFormat;
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, object? p1)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray2<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(provider, resourceFormat, p1);
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray3<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(provider, resourceFormat, p1, p2);
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2, object? p3)
	{
		if (UsingResourceKeys())
		{
			_003C_003Ey__InlineArray4<object> buffer = default;
			buffer[0] = resourceFormat;
			buffer[1] = p1;
			buffer[2] = p2;
			buffer[3] = p3;
			return string.Join(", ", (ReadOnlySpan<object?>)buffer);
		}
		return string.Format(provider, resourceFormat, p1, p2, p3);
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, params object?[]? args)
	{
		if (args != null)
		{
			if (UsingResourceKeys())
			{
				return resourceFormat + ", " + string.Join(", ", args);
			}
			return string.Format(provider, resourceFormat, args);
		}
		return resourceFormat;
	}
}
