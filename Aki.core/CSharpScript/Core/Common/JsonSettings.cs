using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace CSharpScript.Core.Common;

public class JsonSettings : IStaticVariableResetter
{
	public static JsonSerializerOptions? EncodeOptions;

	public static JsonSerializerOptions? DecodeOptions;

	public static IJsonTypeInfoResolver? GameJsonTypeInfoResolver;

	public static IJsonTypeInfoResolver? TestJsonTypeInfoResolver;

	static JsonSettings()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		List<IJsonTypeInfoResolver> list = new List<IJsonTypeInfoResolver>();
		if (GameJsonTypeInfoResolver != null)
		{
			list.Add(GameJsonTypeInfoResolver);
		}
		if (TestJsonTypeInfoResolver != null)
		{
			list.Add(TestJsonTypeInfoResolver);
		}
		list.Add(new DefaultJsonTypeInfoResolver());
		IJsonTypeInfoResolver typeInfoResolver = JsonTypeInfoResolver.Combine(list.ToArray());
		EncodeOptions = new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			TypeInfoResolver = typeInfoResolver
		};
		DecodeOptions = new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			TypeInfoResolver = typeInfoResolver
		};
	}

	public static void ResetStaticDefaultValue()
	{
		EncodeOptions = null;
		DecodeOptions = null;
		GameJsonTypeInfoResolver = null;
		TestJsonTypeInfoResolver = null;
	}
}
