using System;
using System.Text.Json;
using CSharpScript.Launcher.Util.Json;

namespace CSharpScript.Launcher.Util;

public static class LauncherJson
{
	public static string? Stringify(object? value, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = LauncherJsonSettings.GetSerializerOptions<object>();
			}
			return JsonSerializer.Serialize(value, options);
		}
		catch (Exception error)
		{
			LauncherLog.Instance.ErrorWithStack("序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return null;
		}
	}

	public static T? Parse<T>(string text, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = LauncherJsonSettings.GetSerializerOptions<T>();
			}
			return JsonSerializer.Deserialize<T>(text, options);
		}
		catch (Exception error)
		{
			LauncherLog.Instance.ErrorWithStack("反序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return default;
		}
	}

	public static T? Parse<T>(JsonElement jsonElement, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = LauncherJsonSettings.GetSerializerOptions<T>();
			}
			return jsonElement.Deserialize<T>(options);
		}
		catch (Exception error)
		{
			LauncherLog.Instance.ErrorWithStack("反序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return default;
		}
	}
}
