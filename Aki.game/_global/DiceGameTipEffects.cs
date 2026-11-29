using System;
using System.Text;
using Aki.Config;
using Aki.Protocol;

internal static class DiceGameTipEffects
{
	internal static string Build(DiceGameEntityDataComponent? entityData)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (entityData == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DiceGameMatchEffect effect2 in entityData.Effects)
		{
			Nullable effect = DiceGameConfig.Instance.GetEffect(effect2.ConfId);
			object obj;
			if (!effect.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameEffect valueOrDefault = effect.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null);
			if (!string.IsNullOrEmpty(localTextNew))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(localTextNew);
			}
		}
		DiceGameBadgeMarkInfo badgeMarkInfo = entityData.GetBadgeMarkInfo();
		if (badgeMarkInfo != null)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.Append((badgeMarkInfo.MaxCount > 0) ? StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FateDice_Library_DiceSuitCount", (string)null) ?? string.Empty, new string[2]
			{
				badgeMarkInfo.Count.ToString(),
				badgeMarkInfo.MaxCount.ToString()
			}) : badgeMarkInfo.Count.ToString());
		}
		return stringBuilder.ToString();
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
