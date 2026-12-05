using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Launcher.Util.Json;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class PatchManifestConverter : JsonConverter<PatchManifest>
{
	public override PatchManifest Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			throw new JsonException($"Expected StartObject, found {reader.TokenType}");
		}
		PatchManifest patchManifest = new PatchManifest();
		while (reader.Read())
		{
			if (reader.TokenType == JsonTokenType.EndObject)
			{
				return patchManifest;
			}
			if (reader.TokenType != JsonTokenType.PropertyName)
			{
				throw new JsonException($"Expected PropertyName, found {reader.TokenType}");
			}
			string text = reader.GetString();
			reader.Read();
			switch (text)
			{
			case "BaseFiles":
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					patchManifest.BaseFiles = LauncherJsonReader.Read<List<ResFileInfo>>(ref reader, options) ?? new List<ResFileInfo>();
					break;
				}
				if (reader.TokenType == JsonTokenType.Null)
				{
					patchManifest.BaseFiles = new List<ResFileInfo>();
					break;
				}
				throw new JsonException($"Expected array or null for BaseFiles, found {reader.TokenType}");
			case "PatchFiles":
				if (reader.TokenType == JsonTokenType.StartArray)
				{
					patchManifest.PatchFiles = LauncherJsonReader.Read<List<ResFileInfo>>(ref reader, options) ?? new List<ResFileInfo>();
					break;
				}
				if (reader.TokenType == JsonTokenType.Null)
				{
					patchManifest.PatchFiles = new List<ResFileInfo>();
					break;
				}
				throw new JsonException($"Expected array or null for PatchFiles, found {reader.TokenType}");
			case "BaseDiffMap":
				if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.Null)
				{
					patchManifest.BaseDiffMap = LauncherJsonReader.Read<Dictionary<string, List<PatchInfo>>>(ref reader, options) ?? new Dictionary<string, List<PatchInfo>>();
					patchManifest.BaseDiffMap.Remove("__kr_map__");
					break;
				}
				throw new JsonException($"Expected object or null for BaseDiffMap, found {reader.TokenType}");
			case "CurDiffMap":
				if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.Null)
				{
					patchManifest.CurDiffMap = LauncherJsonReader.Read<Dictionary<string, List<PatchInfo>>>(ref reader, options) ?? new Dictionary<string, List<PatchInfo>>();
					patchManifest.CurDiffMap.Remove("__kr_map__");
					break;
				}
				throw new JsonException($"Expected object or null for CurDiffMap, found {reader.TokenType}");
			case "RevertMap":
				if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.Null)
				{
					patchManifest.RevertMap = LauncherJsonReader.Read<Dictionary<string, List<PatchInfo>>>(ref reader, options) ?? new Dictionary<string, List<PatchInfo>>();
					patchManifest.RevertMap.Remove("__kr_map__");
					break;
				}
				throw new JsonException($"Expected object or null for RevertMap, found {reader.TokenType}");
			default:
				reader.Skip();
				break;
			}
		}
		throw new JsonException("Unexpected end of JSON input");
	}

	public override void Write(Utf8JsonWriter writer, PatchManifest value, JsonSerializerOptions options)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("BaseFiles");
		JsonSerializer.Serialize(writer, value.BaseFiles, options);
		writer.WritePropertyName("PatchFiles");
		JsonSerializer.Serialize(writer, value.PatchFiles, options);
		writer.WritePropertyName("BaseDiffMap");
		JsonSerializer.Serialize(writer, value.BaseDiffMap, options);
		writer.WritePropertyName("CurDiffMap");
		JsonSerializer.Serialize(writer, value.CurDiffMap, options);
		writer.WritePropertyName("RevertMap");
		JsonSerializer.Serialize(writer, value.RevertMap, options);
		writer.WriteEndObject();
	}
}
