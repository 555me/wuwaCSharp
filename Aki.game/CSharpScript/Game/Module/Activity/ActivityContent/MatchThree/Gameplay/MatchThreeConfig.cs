using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

[Config(0)]
public class MatchThreeConfig : ConfigBase
{
	private ScoreComment[]? ScoreComments;

	private static MatchThreeConfig? _Instance;

	public int ScoreGradeCount => EnsureScoreComments().Length;

	public static MatchThreeConfig Instance => _Instance;

	public Nullable GetPieceConfig(int id)
	{
		return ConfigMatchThreePieceById.GetConfig(id, true);
	}

	public Nullable GetEliminateConfig(int id)
	{
		return ConfigMatchThreeEliminateById.GetConfig(id, true);
	}

	public Nullable GetComponentConfig(int id)
	{
		return ConfigMatchThreeComponentById.GetConfig(id, true);
	}

	public Nullable GetGameplayConfig(int id)
	{
		return ConfigMatchThreeGameplayById.GetConfig(id, true);
	}

	public Nullable GetGoalConfig(int id)
	{
		return ConfigMatchThreeGoalById.GetConfig(id, true);
	}

	public Nullable GetEnviromentConfig(int id)
	{
		return ConfigMatchThreeEnviromentById.GetConfig(id, true);
	}

	public Nullable GetRoleConfig(int id)
	{
		return ConfigMatchThreeRoleById.GetConfig(id, true);
	}

	public Nullable GetSkillConfig(int id)
	{
		return ConfigMatchThreeSkillById.GetConfig(id, true);
	}

	public IReadOnlyList<MatchThreeBoard>? GetBoardConfigList(int boardId)
	{
		return ConfigMatchThreeBoardByBoardId.GetConfigList(boardId, true);
	}

	protected override bool OnClear()
	{
		ScoreComments = null;
		return true;
	}

	public ScoreComment? GetCommentConfig(int score)
	{
		int gradeLevel;
		return GetCommentConfig(score, out gradeLevel);
	}

	public ScoreComment? GetCommentConfig(int score, out int gradeLevel)
	{
		ScoreComment[] array = EnsureScoreComments();
		gradeLevel = 0;
		if (array.Length == 0)
		{
			return null;
		}
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num].Count <= score)
			{
				gradeLevel = num + 1;
				return array[num];
			}
		}
		gradeLevel = 1;
		return array[0];
	}

	private ScoreComment[] EnsureScoreComments()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreComments != null)
		{
			return ScoreComments;
		}
		IReadOnlyList<MatchThreeComment> configList = ConfigMatchThreeCommentAll.GetConfigList(true);
		if (configList == null)
		{
			return Array.Empty<ScoreComment>();
		}
		ScoreComments = new ScoreComment[configList.Count];
		for (int i = 0; i < configList.Count; i++)
		{
			ScoreComment[]? scoreComments = ScoreComments;
			int num = i;
			MatchThreeComment val = configList[i];
			int count = val.Count;
			val = configList[i];
			string color = val.Color1;
			val = configList[i];
			string color2 = val.Color2;
			val = configList[i];
			scoreComments[num] = new ScoreComment(count, color, color2, val.Icon);
		}
		return ScoreComments;
	}

	public Nullable GetFillRulesConfig(int id)
	{
		return ConfigMatchThreeFillRulesById.GetConfig(id, true);
	}

	public static MatchThreeConfig GetOrCreateInstance()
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
		_Instance = new MatchThreeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MatchThreeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
