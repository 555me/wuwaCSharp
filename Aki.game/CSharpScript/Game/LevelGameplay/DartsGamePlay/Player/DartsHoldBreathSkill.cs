using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Player;

public sealed class DartsHoldBreathSkill
{
	private const int PERCENTAGE_MAXIMUM = 100;

	public const float NORMAL_QTE_SPEED_SCALE = 1f;

	private int ActiveRound = -1;

	private int AffectedThrowIndex = -1;

	private float ActiveQteSpeedScale = 1f;

	private bool BubbleTriggered;

	public int CurrentAffectedThrowIndex => AffectedThrowIndex;

	public void BeginPlayerTurn(int round, int throwCount, DartsHoldBreathRuntimeConfig? config, IDartsRandomSource random)
	{
		if (round <= 0)
		{
			throw new ArgumentOutOfRangeException("round");
		}
		if (throwCount <= 0)
		{
			throw new ArgumentOutOfRangeException("throwCount");
		}
		ActiveRound = round;
		ActiveQteSpeedScale = 1f;
		BubbleTriggered = false;
		if (config == null || config.ProbabilityPercent <= 0 || random.NextInt(100) >= config.ProbabilityPercent)
		{
			AffectedThrowIndex = -1;
			return;
		}
		AffectedThrowIndex = random.NextInt(throwCount);
		ActiveQteSpeedScale = config.QteSpeedScale;
	}

	public float GetQteSpeedScale(int round, int throwIndex)
	{
		if (round != ActiveRound || throwIndex != AffectedThrowIndex)
		{
			return 1f;
		}
		return ActiveQteSpeedScale;
	}

	public bool IsActiveForThrow(int round, int throwIndex)
	{
		return GetQteSpeedScale(round, throwIndex) < 1f;
	}

	public bool TryActivateBubbleForThrow(int round, int throwIndex)
	{
		if (BubbleTriggered || !IsActiveForThrow(round, throwIndex))
		{
			return false;
		}
		BubbleTriggered = true;
		return true;
	}

	public void EndPlayerTurn()
	{
		ActiveRound = -1;
		AffectedThrowIndex = -1;
		ActiveQteSpeedScale = 1f;
		BubbleTriggered = false;
	}
}
