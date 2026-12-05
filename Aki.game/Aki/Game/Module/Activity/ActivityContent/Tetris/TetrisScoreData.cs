using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisScoreData
{
	private const int MaxScore = 999999;

	private int CurrentScore;

	private int LastClearTurn = -999;

	private int ComboCount;

	private int MaxComboCount;

	public void Reset()
	{
		CurrentScore = 0;
		LastClearTurn = -999;
		ComboCount = 0;
		MaxComboCount = 0;
	}

	public int Calculate(TetrisClearInfo clearInfo, int currentTurn)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (!clearInfo.IsBombExplosion)
		{
			if (clearInfo.Lines <= 0)
			{
				if (currentTurn - LastClearTurn >= 2)
				{
					ComboCount = 0;
				}
				return 0;
			}
			TetrisSetting value = ActivityTetrisConfig.Instance.GetSetting("BasicScore").Value;
			if (clearInfo.Lines > value.BasicScoreLength)
			{
				Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "消除行数没有对应的分数", new ReadOnlySpan<(string, object)>(("行数", (object)clearInfo.Lines)));
				return 0;
			}
			num = value.BasicScore(clearInfo.Lines - 1);
			TetrisSetting value2;
			if (clearInfo.IsBoardAllCleared)
			{
				int num2 = num;
				value2 = ActivityTetrisConfig.Instance.GetSetting("AllClear").Value;
				num = num2 + value2.AllClear;
			}
			if (currentTurn - LastClearTurn < 2)
			{
				ComboCount++;
			}
			else
			{
				ComboCount = 1;
			}
			value2 = ActivityTetrisConfig.Instance.GetSetting("ComboAddation").Value;
			ComboCount = Math.Min(value2.ComboAddationLength, ComboCount);
			if (ComboCount > MaxComboCount)
			{
				MaxComboCount = ComboCount;
			}
			value2 = ActivityTetrisConfig.Instance.GetSetting("ComboAddation").Value;
			int num3 = 100 + value2.ComboAddation(ComboCount - 1);
			num = num * num3 / 100;
			LastClearTurn = currentTurn;
		}
		else
		{
			Nullable setting = ActivityTetrisConfig.Instance.GetSetting("BombScore");
			if (setting.HasValue)
			{
				TetrisSetting valueOrDefault = setting.GetValueOrDefault();
				num = 0;
				for (int i = Math.Max(clearInfo.CumulateBombCount - clearInfo.BombCount, 0); i < clearInfo.CumulateBombCount; i++)
				{
					num += valueOrDefault.BombScore(Math.Min(i, valueOrDefault.BombScoreLength - 1));
				}
				num += clearInfo.ClearedPositions.Length * 25;
				if (clearInfo.IsBoardAllCleared)
				{
					setting = ActivityTetrisConfig.Instance.GetSetting("AllClear");
					if (setting.HasValue)
					{
						TetrisSetting valueOrDefault2 = setting.GetValueOrDefault();
						num += valueOrDefault2.AllClear;
					}
				}
			}
			else
			{
				num = 0;
			}
		}
		int currentScore = CurrentScore;
		CurrentScore = Math.Clamp(CurrentScore + num, 0, 999999);
		return CurrentScore - currentScore;
	}

	public int GetScore()
	{
		return CurrentScore;
	}

	public void AddScore(int score)
	{
		CurrentScore = Math.Clamp(CurrentScore + score, 0, 999999);
	}

	public int GetComboCount()
	{
		return ComboCount;
	}

	public void SetComboCount(int count, int roundIndex)
	{
		ComboCount = count;
		LastClearTurn = roundIndex;
		if (ComboCount > MaxComboCount)
		{
			MaxComboCount = ComboCount;
		}
	}

	public int GetMaxComboCount()
	{
		return MaxComboCount;
	}

	public TetrisScoreSnapshot CreateSnapshot()
	{
		return new TetrisScoreSnapshot
		{
			CurrentScore = CurrentScore,
			LastClearTurn = LastClearTurn,
			ComboCount = ComboCount,
			MaxComboCount = MaxComboCount
		};
	}

	public void RestoreFromSnapshot(in TetrisScoreSnapshot snapshot)
	{
		CurrentScore = Math.Min(snapshot.CurrentScore, 999999);
		LastClearTurn = snapshot.LastClearTurn;
		ComboCount = snapshot.ComboCount;
		MaxComboCount = snapshot.MaxComboCount;
	}
}
