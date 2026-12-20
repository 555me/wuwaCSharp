using System;
using System.Collections.Generic;
using Aki.Config;

internal static class DiceGamePresentationConfig
{
	private const int CoreBadgeItemIconLevel = 1;

	internal static int? GetNpcMinimumBet(int npcId, int instanceId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDiceGameNpcById.GetConfig(npcId, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			DiceGameNpc valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.MinCash;
		}
		int? num2 = num;
		if (!(num2 >= 0))
		{
			return null;
		}
		return num2;
	}

	internal static IReadOnlyList<DiceGameEmoteConfig> GetEmotes()
	{
		return Array.Empty<DiceGameEmoteConfig>();
	}

	internal static string? GetEffectSequence(int effectId)
	{
		return null;
	}

	internal static bool IsValidAssetPath(string? path)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			return !string.Equals(path.Trim(), "0", StringComparison.Ordinal);
		}
		return false;
	}

	internal static string GetItemIcon(int id, int level = 0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (DiceGameConfig.IsCoreBadgeId(id))
		{
			return GetCoreBadgeIcon(id, level);
		}
		Nullable badge = DiceGameConfig.Instance.GetBadge(id);
		object obj;
		if (!badge.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
			obj = valueOrDefault.BadgeIcon;
		}
		string text = (string)obj;
		if (!IsValidAssetPath(text))
		{
			return string.Empty;
		}
		return text;
	}

	internal static string GetBadgeAssemblyIcon(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable badge = DiceGameConfig.Instance.GetBadge(id);
		object obj;
		if (!badge.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
			obj = valueOrDefault.AssemblyIcon;
		}
		string text = (string)obj;
		if (!IsValidAssetPath(text))
		{
			return string.Empty;
		}
		return text;
	}

	internal static string GetCoreBadgeIcon(int coreBadgeId, int level)
	{
		return GetCoreBadgeLevelIcon(coreBadgeId, level, (DiceGameCoreBadgeLevel row) => row.CoreBadgeIcon);
	}

	internal static string GetCoreBadgeItemIcon(int coreBadgeId)
	{
		return GetCoreBadgeLevelIcon(coreBadgeId, 1, (DiceGameCoreBadgeLevel row) => row.ItemIcon);
	}

	private static string GetCoreBadgeLevelIcon(int coreBadgeId, int level, Func<DiceGameCoreBadgeLevel, string?> selector)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!DiceGameConfig.IsCoreBadgeId(coreBadgeId))
		{
			return string.Empty;
		}
		string text = null;
		string text2 = null;
		int num = int.MaxValue;
		foreach (DiceGameCoreBadgeLevel item in ConfigDiceGameCoreBadgeLevelByCoreBadgeId.GetConfigList(coreBadgeId, true) ?? new List<DiceGameCoreBadgeLevel>())
		{
			DiceGameCoreBadgeLevel current = item;
			string text3 = selector(current);
			if (IsValidAssetPath(text3))
			{
				if (current.Level == level)
				{
					text = text3;
				}
				if (current.Level < num)
				{
					num = current.Level;
					text2 = text3;
				}
			}
		}
		return text ?? text2 ?? string.Empty;
	}

	internal static string GetDiceSprite(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dice = DiceGameConfig.Instance.GetDice(id);
		object obj;
		if (!dice.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameDice valueOrDefault = dice.GetValueOrDefault();
			obj = valueOrDefault.DiceIcon;
		}
		string text = (string)obj;
		if (!IsValidAssetPath(text))
		{
			return string.Empty;
		}
		return text;
	}

	internal static string GetDiceDetailedIcon(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dice = DiceGameConfig.Instance.GetDice(id);
		object obj;
		if (!dice.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameDice valueOrDefault = dice.GetValueOrDefault();
			obj = valueOrDefault.DiceIconDetailed;
		}
		string text = (string)obj;
		if (!IsValidAssetPath(text))
		{
			return string.Empty;
		}
		return text;
	}
}
