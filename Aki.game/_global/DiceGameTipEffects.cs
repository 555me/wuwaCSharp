using Aki.Config;
using Aki.Protocol;

internal static class DiceGameTipEffects
{
	internal static string Build(DiceGameEntityDataComponent? entityData)
	{
		DiceGameBadgeMarkInfo val = entityData?.GetBadgeMarkInfo();
		if (val == null)
		{
			return string.Empty;
		}
		if (val.MaxCount <= 0)
		{
			return val.Count.ToString();
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FateDice_Library_DiceSuitCount", (string)null) ?? string.Empty, new string[2]
		{
			val.Count.ToString(),
			val.MaxCount.ToString()
		});
	}

	internal static string Append(string description, DiceGameEntityDataComponent? entityData)
	{
		string text = Build(entityData);
		if (string.IsNullOrEmpty(text))
		{
			return description;
		}
		if (!string.IsNullOrEmpty(description))
		{
			return description + "\n" + text;
		}
		return text;
	}
}
