using System.Resources;
using FxResources.System.Net.Primitives;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys = true;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(FxResources.System.Net.Primitives.SR)));

	internal static string net_MethodNotImplementedException => GetResourceString("net_MethodNotImplementedException");

	internal static string net_PropertyNotImplementedException => GetResourceString("net_PropertyNotImplementedException");

	internal static string net_InvalidAddressFamily => GetResourceString("net_InvalidAddressFamily");

	internal static string net_InvalidSocketAddressSize => GetResourceString("net_InvalidSocketAddressSize");

	internal static string net_sockets_invalid_optionValue_all => GetResourceString("net_sockets_invalid_optionValue_all");

	internal static string net_emptystringcall => GetResourceString("net_emptystringcall");

	internal static string dns_bad_ip_address => GetResourceString("dns_bad_ip_address");

	internal static string net_bad_ip_network => GetResourceString("net_bad_ip_network");

	internal static string net_bad_ip_network_invalid_baseaddress => GetResourceString("net_bad_ip_network_invalid_baseaddress");

	internal static string net_container_add_cookie => GetResourceString("net_container_add_cookie");

	internal static string net_cookie_size => GetResourceString("net_cookie_size");

	internal static string net_cookie_parse_header => GetResourceString("net_cookie_parse_header");

	internal static string net_cookie_attribute => GetResourceString("net_cookie_attribute");

	internal static string net_cookie_format => GetResourceString("net_cookie_format");

	internal static string net_cookie_capacity_range => GetResourceString("net_cookie_capacity_range");

	internal static string net_collection_readonly => GetResourceString("net_collection_readonly");

	internal static string net_nodefaultcreds => GetResourceString("net_nodefaultcreds");

	internal static string InvalidOperation_EnumFailedVersion => GetResourceString("InvalidOperation_EnumFailedVersion");

	internal static string InvalidOperation_EnumOpCantHappen => GetResourceString("InvalidOperation_EnumOpCantHappen");

	internal static string bad_endpoint_string => GetResourceString("bad_endpoint_string");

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

	internal static string Format(string resourceFormat, object p1, object p2, object p3)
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
}
