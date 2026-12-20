using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using UnrealEngine;

public class SpawnTemplateEntityConfigHelper : IStaticVariableResetter
{
	private static string[]? CachedEntries;

	private static ulong CachedTemplateHash;

	private static ulong CachedBlueprintHash;

	private static string[]? CachedIndexEntries;

	static SpawnTemplateEntityConfigHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CachedEntries = null;
		CachedTemplateHash = 0uL;
		CachedBlueprintHash = 0uL;
		CachedIndexEntries = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CachedEntries = null;
		CachedTemplateHash = 0uL;
		CachedBlueprintHash = 0uL;
		CachedIndexEntries = null;
	}

	public static string[]? GetEntityStrings()
	{
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/Template.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/Template.json");
		}
		string configPath2 = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Blueprint.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath2 = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Blueprint.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath) || !UBlueprintPathsLibrary.FileExists(configPath2))
		{
			return null;
		}
		TArray<byte> val = new TArray<byte>();
		UKuroStaticLibrary.LoadFileToArray(configPath, ref val);
		TArray<byte> val2 = new TArray<byte>();
		UKuroStaticLibrary.LoadFileToArray(configPath2, ref val2);
		Span<byte> span = TArrayExtensions.AsSpan<byte>(val);
		Span<byte> span2 = TArrayExtensions.AsSpan<byte>(val2);
		ulong num = Fnv1a64(span);
		ulong num2 = Fnv1a64(span2);
		string[] cachedEntries = CachedEntries;
		if (cachedEntries != null && num == CachedTemplateHash && num2 == CachedBlueprintHash)
		{
			return cachedEntries;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Utf8JsonReader utf8JsonReader = new Utf8JsonReader(span);
		while (utf8JsonReader.Read())
		{
			if (utf8JsonReader.TokenType != JsonTokenType.PropertyName || !utf8JsonReader.ValueTextEquals("Templates"u8))
			{
				continue;
			}
			utf8JsonReader.Read();
			while (utf8JsonReader.Read() && utf8JsonReader.TokenType != JsonTokenType.EndArray)
			{
				if (utf8JsonReader.TokenType != JsonTokenType.StartObject)
				{
					continue;
				}
				string text = null;
				int value = 0;
				while (utf8JsonReader.Read() && utf8JsonReader.TokenType != JsonTokenType.EndObject)
				{
					if (utf8JsonReader.TokenType == JsonTokenType.PropertyName)
					{
						if (utf8JsonReader.ValueTextEquals("BlueprintType"u8))
						{
							utf8JsonReader.Read();
							text = utf8JsonReader.GetString();
						}
						else if (utf8JsonReader.ValueTextEquals("Id"u8))
						{
							utf8JsonReader.Read();
							value = utf8JsonReader.GetInt32();
						}
						else
						{
							utf8JsonReader.TrySkip();
						}
					}
				}
				dictionary[text ?? ""] = value;
			}
			break;
		}
		List<string> list = new List<string>();
		Utf8JsonReader utf8JsonReader2 = new Utf8JsonReader(span2);
		while (utf8JsonReader2.Read())
		{
			if (utf8JsonReader2.TokenType != JsonTokenType.PropertyName || !utf8JsonReader2.ValueTextEquals("BlueprintConfig"u8))
			{
				continue;
			}
			utf8JsonReader2.Read();
			while (utf8JsonReader2.Read() && utf8JsonReader2.TokenType != JsonTokenType.EndObject)
			{
				if (utf8JsonReader2.TokenType != JsonTokenType.PropertyName)
				{
					continue;
				}
				string key = utf8JsonReader2.GetString();
				utf8JsonReader2.Read();
				string text2 = null;
				while (utf8JsonReader2.Read() && utf8JsonReader2.TokenType != JsonTokenType.EndObject)
				{
					if (utf8JsonReader2.TokenType == JsonTokenType.PropertyName)
					{
						if (utf8JsonReader2.ValueTextEquals("Name"u8))
						{
							utf8JsonReader2.Read();
							text2 = utf8JsonReader2.GetString();
						}
						else
						{
							utf8JsonReader2.TrySkip();
						}
					}
				}
				if (dictionary.TryGetValue(key, out var value2))
				{
					list.Add($"{text2}|{value2}");
				}
				else
				{
					list.Add(text2 + "|undefined");
				}
			}
			break;
		}
		string[]? result = (CachedEntries = list.ToArray());
		CachedTemplateHash = num;
		CachedBlueprintHash = num2;
		return result;
	}

	public static string[]? GetEntityStringsFromIndex()
	{
		if (CachedIndexEntries != null)
		{
			return CachedIndexEntries;
		}
		string text = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/TemplateIndex.bytes";
		if (!UBlueprintPathsLibrary.FileExists(text))
		{
			return null;
		}
		TArray<byte> val = new TArray<byte>();
		UKuroStaticLibrary.LoadFileToArray(text, ref val);
		Span<byte> span = TArrayExtensions.AsSpan<byte>(val);
		if (span.Length < 4)
		{
			return null;
		}
		int num = BinaryPrimitives.ReadInt32LittleEndian(span);
		if (num <= 0)
		{
			return null;
		}
		string[] array = new string[num];
		int num2 = 4;
		for (int i = 0; i < num; i++)
		{
			if (num2 + 4 > span.Length)
			{
				return null;
			}
			int num3 = BinaryPrimitives.ReadInt32LittleEndian(span.Slice(num2));
			num2 += 4;
			if (num3 < 0 || num2 + num3 > span.Length)
			{
				return null;
			}
			array[i] = Encoding.UTF8.GetString(span.Slice(num2, num3));
			num2 += num3;
		}
		CachedIndexEntries = array;
		return array;
	}

	private static ulong Fnv1a64(ReadOnlySpan<byte> data)
	{
		ulong num = 14695981039346656037uL;
		int length = data.Length;
		int i;
		for (i = 0; i + 8 <= length; i += 8)
		{
			ulong num2 = data[i] | ((ulong)data[i + 1] << 8) | ((ulong)data[i + 2] << 16) | ((ulong)data[i + 3] << 24) | ((ulong)data[i + 4] << 32) | ((ulong)data[i + 5] << 40) | ((ulong)data[i + 6] << 48) | ((ulong)data[i + 7] << 56);
			num ^= num2;
			num *= 1099511628211L;
		}
		for (; i < length; i++)
		{
			num ^= data[i];
			num *= 1099511628211L;
		}
		return num;
	}
}
