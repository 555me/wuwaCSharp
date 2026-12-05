using System;
using Aki.Config;

[Model(0)]
public class SignalDecodeModel : ModelBase
{
	public string CurrentGameplayId = "";

	public ESignalGameplayType CurrentGameplayType = ESignalGameplayType.Catch;

	public string CurrentMorseCode = "";

	public int CurrentDifficulty;

	public int TargetCompletion = 100;

	public float Speed = 100f;

	public int StartDecisionSize;

	public int EndDecisionSize;

	private static SignalDecodeModel? _Instance;

	public static SignalDecodeModel Instance => _Instance;

	public void GameplayStart(string id)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		CurrentGameplayId = id;
		Nullable gameplayConfig = SignalDecodeConfig.Instance.GetGameplayConfig(id);
		if (gameplayConfig.HasValue)
		{
			CatchSignalGameplay value = gameplayConfig.Value;
			CurrentGameplayType = (ESignalGameplayType)value.Type;
			value = gameplayConfig.Value;
			CurrentMorseCode = value.MorseCode ?? "";
			value = gameplayConfig.Value;
			CurrentDifficulty = value.Difficulty;
			SignalDecodeConfig instance = SignalDecodeConfig.Instance;
			value = gameplayConfig.Value;
			Nullable difficultyConfig = instance.GetDifficultyConfig(value.Difficulty);
			if (difficultyConfig.HasValue)
			{
				CatchSignalDifficulty value2 = difficultyConfig.Value;
				TargetCompletion = value2.TargetCompletion;
				value2 = difficultyConfig.Value;
				Speed = value2.SpeedRate * 100f;
				value2 = difficultyConfig.Value;
				StartDecisionSize = value2.PressTimeWindow;
				value2 = difficultyConfig.Value;
				EndDecisionSize = value2.ReleaseTimeWindow;
			}
		}
	}

	public static SignalDecodeModel GetOrCreateInstance()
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
		_Instance = new SignalDecodeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SignalDecodeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
