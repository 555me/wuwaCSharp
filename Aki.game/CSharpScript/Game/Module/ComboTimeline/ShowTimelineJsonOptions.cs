using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ShowTimelineJsonOptions : IStaticVariableResetter
{
	private static JsonSerializerOptions? CachedOptions;

	public static JsonSerializerOptions Options
	{
		get
		{
			if (CachedOptions != null)
			{
				return CachedOptions;
			}
			JsonSerializerOptions encodeOptions = JsonSettings.EncodeOptions;
			JsonSerializerOptions jsonSerializerOptions = ((encodeOptions != null) ? new JsonSerializerOptions(encodeOptions) : new JsonSerializerOptions
			{
				IncludeFields = true,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			});
			jsonSerializerOptions.Converters.Add(new IShowTimelineBaseConverter());
			jsonSerializerOptions.Converters.Add(new IShowTimelineActionOptionBaseConverter());
			jsonSerializerOptions.Converters.Add(new ICheckpointDisplayConverter());
			CachedOptions = jsonSerializerOptions;
			return jsonSerializerOptions;
		}
	}

	static ShowTimelineJsonOptions()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CachedOptions = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CachedOptions = null;
	}
}
