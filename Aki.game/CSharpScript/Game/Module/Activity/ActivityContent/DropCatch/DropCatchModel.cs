using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[Model(0)]
public class DropCatchModel : ModelBase
{
	private readonly Dictionary<int, float> GameplayScoreRecord = new Dictionary<int, float>();

	private static DropCatchModel? _Instance;

	public static DropCatchModel Instance => _Instance;

	public void AddGameplayScoreRecord(int gameplayId, float score)
	{
		if (GameplayScoreRecord.ContainsKey(gameplayId))
		{
			GameplayScoreRecord[gameplayId] = score;
		}
		else
		{
			GameplayScoreRecord.Add(gameplayId, score);
		}
	}

	public float GetGameplayScoreRecord(int gameplayId)
	{
		if (GameplayScoreRecord.TryGetValue(gameplayId, out var value))
		{
			return value;
		}
		return 0f;
	}

	protected override bool OnClear()
	{
		GameplayScoreRecord.Clear();
		return true;
	}

	public static DropCatchModel GetOrCreateInstance()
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
		_Instance = new DropCatchModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DropCatchModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
