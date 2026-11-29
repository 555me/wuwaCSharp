using Aki.Config;

internal static class DiceGameTipsText
{
	internal static string FormatDescription(string? key, string?[] arguments)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(key, (string)null) ?? string.Empty, arguments);
	}

	internal static string BuildCoreLevelDescription(DiceGameCoreBadgeLevel level)
	{
		string[] array = new string[level.ProperValLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = level.ProperVal(i);
		}
		return FormatDescription(level.EffectDesc, array);
	}
}
