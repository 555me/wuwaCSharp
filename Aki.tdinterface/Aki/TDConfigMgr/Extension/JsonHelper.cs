using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Aki.TDConfigMgr.Extension;

public static class JsonHelper
{
	public static T ParseObject<T>(string json, Func<JsonElement, T> factory)
	{
		JsonDocument jsonDocument = JsonDocument.Parse(json);
		return factory(jsonDocument.RootElement);
	}

	public static List<T> ParseArray<T>(string json, Func<JsonElement, T> factory)
	{
		JsonElement rootElement = JsonDocument.Parse(json).RootElement;
		List<T> list = new List<T>();
		foreach (JsonElement item in rootElement.EnumerateArray())
		{
			list.Add(factory(item.Clone()));
		}
		return list;
	}

	public static List<T> ParseArray<T>(string json, Func<JsonElement, T> factory, string rootPropertyName)
	{
		JsonElement property = JsonDocument.Parse(json).RootElement.GetProperty(rootPropertyName);
		List<T> list = new List<T>();
		foreach (JsonElement item in property.EnumerateArray())
		{
			list.Add(factory(item.Clone()));
		}
		return list;
	}

	public static List<T> ParseEnums<T>(string json, Func<JsonElement, T> factory, string rootPropertyName = "") where T : Enum
	{
		JsonDocument jsonDocument = JsonDocument.Parse(json);
		List<T> list = new List<T>();
		foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
		{
			list.Add(factory(item));
		}
		return list;
	}
}
