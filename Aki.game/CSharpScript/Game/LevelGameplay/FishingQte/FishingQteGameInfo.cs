using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteGameInfo
{
	private FishingQteRingInfo? RingInfo;

	private EFishingQteStage GameStage;

	public float CurrentScore;

	public int CurrentRound;

	public int MaxRound;

	public float CursorSpeed;

	public float RingSpeed;

	public float PerfectAppearRate;

	public void CreateRingInfo(EArrowDirection arrowDirection)
	{
		RingInfo = new FishingQteRingInfo(arrowDirection);
	}

	public FishingQteRingInfo GetRingInfo()
	{
		return RingInfo;
	}

	public void Clear()
	{
		RingInfo?.Clear();
		RingInfo = null;
		GameStage = EFishingQteStage.None;
		CurrentScore = 0f;
		CurrentRound = 0;
		MaxRound = 0;
	}

	public void SetGameStage(EFishingQteStage stage)
	{
		GameStage = stage;
		EventSystem.Instance.Emit(EEventName.OnFishingQteStageUpdate, GameStage);
	}

	public EFishingQteStage GetGameStage()
	{
		return GameStage;
	}

	public bool IsGamePause()
	{
		return GameStage != EFishingQteStage.OnGoing;
	}

	public bool IsGameEnd()
	{
		return GameStage >= EFishingQteStage.End;
	}
}
