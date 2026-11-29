using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisCellData
{
	public ECellType Type { get; set; }

	public int ColorId { get; set; }

	public ESealState SealState { get; set; }

	public EGemType GemType { get; set; }

	public EBombType BombType { get; set; }

	public bool IsOccupied => Type != ECellType.Empty;

	public bool CanBeCleared => Type != ECellType.Fixed;

	public void Reset()
	{
		Type = ECellType.Empty;
		ColorId = 0;
		SealState = ESealState.None;
		GemType = EGemType.None;
		BombType = EBombType.None;
	}

	public TetrisCellData Clone()
	{
		return new TetrisCellData
		{
			Type = Type,
			ColorId = ColorId,
			SealState = SealState,
			GemType = GemType,
			BombType = BombType
		};
	}

	public void Assign(TetrisCellData other)
	{
		Type = other.Type;
		ColorId = other.ColorId;
		SealState = other.SealState;
		GemType = other.GemType;
		BombType = other.BombType;
	}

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

	public string? GetLargeIconPath()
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
				text = valueOrDefault.BombLargeIconPath;
				break;
			case EBombType.SuperBomb:
				text = valueOrDefault.SuperBombLargeIconPath;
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

	public string? GetBombBgPath()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(ColorId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			string text = BombType switch
			{
				EBombType.Bomb => valueOrDefault.BombBgPath, 
				EBombType.SuperBomb => valueOrDefault.SuperBombBgPath, 
				_ => null, 
			};
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return text;
		}
		return null;
	}

	public string? GetBombDecorationColor(bool isBombCharging)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable gemConfig = ActivityTetrisConfig.Instance.GetGemConfig(ColorId);
		if (gemConfig.HasValue)
		{
			TetrisGem valueOrDefault = gemConfig.GetValueOrDefault();
			EBombType bombType = BombType;
			string text;
			if (bombType - 1 > EBombType.Bomb)
			{
				text = null;
			}
			else
			{
				text = (isBombCharging ? valueOrDefault.BombDecorationChargeColorValue : valueOrDefault.BombDecorationColorValue);
			}
			string text2 = text;
			if (string.IsNullOrWhiteSpace(text2))
			{
				return null;
			}
			return text2;
		}
		return null;
	}
}
