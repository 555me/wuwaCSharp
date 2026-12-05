using System;

[Model(0)]
public class ScoreModel : ModelBase
{
	private int CurrentScore;

	private int TargetScore;

	private static ScoreModel? _Instance;

	public static ScoreModel Instance => _Instance;

	public int GetCurrentScore()
	{
		return CurrentScore;
	}

	public int GetTargetScore()
	{
		return TargetScore;
	}

	public void SetCurrentScore(int score)
	{
		CurrentScore = score;
	}

	public void SetTargetScore(int score)
	{
		TargetScore = score;
	}

	public void SetScore(int currentScore, int targetScore)
	{
		CurrentScore = currentScore;
		TargetScore = targetScore;
	}

	public void Reset()
	{
		CurrentScore = 0;
		TargetScore = 0;
	}

	public static ScoreModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ScoreModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ScoreModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
