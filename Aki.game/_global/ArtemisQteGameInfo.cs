public class ArtemisQteGameInfo
{
	private ArtemisQteRingInfo? RingInfo;

	private EArtemisQteStage GameStage;

	public int CurrentScore;

	public int CurrentRound;

	public int MaxRound;

	public float CursorSpeed;

	public float RingSpeed;

	public float PerfectAppearRate;

	public void CreateRingInfo(EArrowDirection arrowDirection)
	{
		RingInfo = new ArtemisQteRingInfo(arrowDirection);
	}

	public ArtemisQteRingInfo GetRingInfo()
	{
		return RingInfo;
	}

	public void Clear()
	{
		RingInfo?.Clear();
		RingInfo = null;
		GameStage = EArtemisQteStage.None;
		CurrentScore = 0;
		CurrentRound = 0;
		MaxRound = 0;
	}

	public void SetGameStage(EArtemisQteStage stage)
	{
		GameStage = stage;
	}

	public EArtemisQteStage GetGameStage()
	{
		return GameStage;
	}

	public bool IsGamePause()
	{
		return GameStage != EArtemisQteStage.OnGoing;
	}

	public bool IsGameEnd()
	{
		return GameStage >= EArtemisQteStage.End;
	}
}
