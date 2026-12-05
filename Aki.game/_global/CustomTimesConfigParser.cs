using System;
using Aki.Protocol;

public static class CustomTimesConfigParser
{
	private const int CUSTOM_TIMES_PARAM_COUNT = 6;

	public static CustomTimesConfig?[] ParseConfigs(string[]? grow3Params, long buffId)
	{
		string[] array = grow3Params ?? Array.Empty<string>();
		CustomTimesConfig[] array2 = new CustomTimesConfig[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string[] array3 = text?.Split('#');
			if (array3 != null && array3.Length != 0 && int.TryParse(array3[0], out var result) && result == 1)
			{
				array2[i] = ParseConfig(text, buffId);
			}
			else
			{
				array2[i] = null;
			}
		}
		return array2;
	}

	private static CustomTimesConfig? ParseConfig(string? config, long buffId)
	{
		if (string.IsNullOrEmpty(config))
		{
			return null;
		}
		string[] array = config.Split('#');
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i].Trim();
		}
		if (array2.Length < 6)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("config", config);
			instance.Error((ELogModule)35, (ELogAuthor)103, "自定义Times(Buff配置的ExtraEffectParametersGrow3)参数个数错误", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int num = 0;
		if (!int.TryParse(array2[num++], out var result) || !int.TryParse(array2[num++], out var result2) || !int.TryParse(array2[num++], out var result3) || !int.TryParse(array2[num++], out var result4) || !float.TryParse(array2[num++], out var result5) || !float.TryParse(array2[num++], out var result6))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("buffId", buffId);
			buffer2[1] = ("config", config);
			instance2.Error((ELogModule)35, (ELogAuthor)103, "自定义Times(Buff配置的ExtraEffectParametersGrow3)存在无法解析为数字的字段", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return new CustomTimesConfig
		{
			CalcType = (ECustomTimesCalcType)result,
			AttributeId = result2,
			ValueTarget = (ECustomTimesValueTarget)result3,
			ValueType = (ECustomTimesValueType)result4,
			Rate = result5,
			Limit = result6
		};
	}

	public static float CalcCustomTimes(CustomTimesConfig config, BaseAttributeComponent attrComp)
	{
		return Math.Min((float)Math.Floor(((config.ValueType == ECustomTimesValueType.CurrentValue) ? attrComp.GetCurrentValue((EAttributeType)config.AttributeId) : attrComp.GetBaseValue((EAttributeType)config.AttributeId)) * config.Rate), config.Limit);
	}
}
