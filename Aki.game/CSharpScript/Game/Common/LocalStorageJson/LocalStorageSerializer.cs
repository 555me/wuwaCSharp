using System;
using System.Text.Json;

namespace CSharpScript.Game.Common.LocalStorageJson;

public static class LocalStorageSerializer
{
	public static string? Encode<T>(T value)
	{
		try
		{
			JsonSerializerOptions serializerOptions = LocalStorageJsonContext.GetSerializerOptions<T>();
			return JsonSerializer.Serialize(value, serializerOptions);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("error", ex.Message);
			buffer[2] = ("type", typeof(T).Name);
			buffer[3] = ("key", LocalStorageJsonContext.GetCurrentProcessKey());
			instance.ErrorWithStack((ELogModule)181, (ELogAuthor)31, "序列化异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
	}

	public static T? Decode<T>(string text)
	{
		try
		{
			JsonSerializerOptions serializerOptions = LocalStorageJsonContext.GetSerializerOptions<T>();
			return JsonSerializer.Deserialize<T>(text, serializerOptions);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("text", text);
			buffer[1] = ("error", ex.Message);
			buffer[2] = ("type", typeof(T).Name);
			buffer[3] = ("key", LocalStorageJsonContext.GetCurrentProcessKey());
			instance.ErrorWithStack((ELogModule)181, (ELogAuthor)31, "反序列化异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			return default;
		}
	}
}
