using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record CellInstance
{
	public int ColorId { get; init; }

	public EGemType GemType { get; init; }

	public EBombType BombType { get; init; }

	public string? GetBgPath()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(ColorId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			if (string.IsNullOrWhiteSpace(valueOrDefault.BgPath))
			{
				return null;
			}
			return valueOrDefault.BgPath;
		}
		return null;
	}

	public string? GetSmallIconPath()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(ColorId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			string text;
			switch (BombType)
			{
			case EBombType.None:
			{
				string text2 = ((GemType != EGemType.None) ? valueOrDefault.GemPath : valueOrDefault.IconPath);
				text = text2;
				break;
			}
			case EBombType.Bomb:
				text = valueOrDefault.BombSmallIconPath;
				break;
			case EBombType.SuperBomb:
				text = valueOrDefault.SuperBombSmallIconPath;
				break;
			default:
				text = null;
				break;
			}
			string text3 = text;
			if (string.IsNullOrWhiteSpace(text3))
			{
				return null;
			}
			return text3;
		}
		return null;
	}
}
