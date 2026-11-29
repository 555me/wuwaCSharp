using System;
using System.Text.Json;

namespace CSharpScript.Core.Common;

public static class Json
{
	public static string? Encode(object value, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = JsonSettings.EncodeOptions;
			}
			return JsonSerializer.Serialize(value, options);
		}
		catch (Exception error)
		{
			Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)1, "序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return null;
		}
	}

	public static string? Stringify(object? value, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = JsonSettings.EncodeOptions;
			}
			return JsonSerializer.Serialize(value, options);
		}
		catch (Exception error)
		{
			Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)1, "序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return null;
		}
	}

	public static T? Parse<T>(string text, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = JsonSettings.DecodeOptions;
			}
			return JsonSerializer.Deserialize<T>(text, options);
		}
		catch (Exception error)
		{
			Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)1, "反序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return default;
		}
	}

	public static T? Parse<T>(ReadOnlySpan<byte> utf8Json, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = JsonSettings.DecodeOptions;
			}
			return JsonSerializer.Deserialize<T>(utf8Json, options);
		}
		catch (Exception error)
		{
			Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)1, "反序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return default;
		}
	}

	public static T? Decode<T>(string text, JsonSerializerOptions? options = null)
	{
		try
		{
			if (options == null)
			{
				options = JsonSettings.DecodeOptions;
			}
			return JsonSerializer.Deserialize<T>(text, options);
		}
		catch (Exception error)
		{
			Log.Instance.ErrorWithStack((ELogModule)11, (ELogAuthor)1, "反序列化异常", error, default(ReadOnlySpan<(string, object)>));
			return default;
		}
	}
}
