using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

[Config(0)]
[StaticVariableRuleIgnore]
public class ActivityTetrisConfig : ConfigBase
{
	private static List<ShapeConfig>? CachedShapeConfigList;

	private static int CachedShapeMaxCellCount;

	private static ActivityTetrisConfig? _Instance;

	public static ActivityTetrisConfig Instance => _Instance;

	public static List<ShapeConfig> GetAllShape()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CachedShapeConfigList == null)
		{
			IReadOnlyList<TetrisShape> configList = ConfigTetrisShapeAll.GetConfigList(true);
			if (configList == null)
			{
				CachedShapeConfigList = new List<ShapeConfig>();
			}
			else
			{
				CachedShapeConfigList = new List<ShapeConfig>(configList.Count);
				foreach (TetrisShape item in configList)
				{
					TetrisShape current = item;
					CachedShapeConfigList.Add(GetTetrisShape(current.Id));
				}
			}
		}
		return CachedShapeConfigList;
	}

	public static ShapeConfig GetTetrisShape(int id)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TetrisShape value = ConfigTetrisShapeById.GetConfig(id, true).Value;
		string[] array = new string[5] { value.Column1, value.Column2, value.Column3, value.Column4, value.Column5 };
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length != 0)
			{
				if (array[i].Length > num)
				{
					num = array[i].Length;
				}
				num2 = i + 1;
			}
		}
		if (num == 0)
		{
			return new ShapeConfig(value.Id, new byte[0, 0], value.Weight);
		}
		byte[,] array2 = new byte[num, num2];
		for (int j = 0; j < num2; j++)
		{
			string text = array[j];
			for (int k = 0; k < num; k++)
			{
				char c = ((text != null && k < text.Length) ? text[k] : '0');
				array2[k, j] = ((c == '1') ? ((byte)1) : ((byte)0));
			}
		}
		return new ShapeConfig(value.Id, array2, value.Weight);
	}

	public static int GetShapeMaxCellCount()
	{
		if (CachedShapeMaxCellCount < 0)
		{
			foreach (ShapeConfig item in GetAllShape())
			{
				int num = 0;
				for (int i = 0; i < item.Matrix.GetLength(0); i++)
				{
					for (int j = 0; j < item.Matrix.GetLength(1); j++)
					{
						num += item.Matrix[i, j];
					}
				}
				if (CachedShapeMaxCellCount < num)
				{
					CachedShapeMaxCellCount = num;
				}
			}
		}
		return CachedShapeMaxCellCount;
	}

	public TetrisBoardItemConfig[,] GetTetrisMap(int id)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TetrisMap> configList = ConfigTetrisMapByMapId.GetConfigList(id, true);
		if (configList == null)
		{
			return new TetrisBoardItemConfig[0, 0];
		}
		TetrisBoardItemConfig[,] array = new TetrisBoardItemConfig[8, 8];
		for (int i = 0; i < 8; i++)
		{
			int num = i;
			TetrisMap val = configList[i];
			array[num, 0] = val.Column1.GetValueOrDefault();
			int num2 = i;
			val = configList[i];
			array[num2, 1] = val.Column2.GetValueOrDefault();
			int num3 = i;
			val = configList[i];
			array[num3, 2] = val.Column3.GetValueOrDefault();
			int num4 = i;
			val = configList[i];
			array[num4, 3] = val.Column4.GetValueOrDefault();
			int num5 = i;
			val = configList[i];
			array[num5, 4] = val.Column5.GetValueOrDefault();
			int num6 = i;
			val = configList[i];
			array[num6, 5] = val.Column6.GetValueOrDefault();
			int num7 = i;
			val = configList[i];
			array[num7, 6] = val.Column7.GetValueOrDefault();
			int num8 = i;
			val = configList[i];
			array[num8, 7] = val.Column8.GetValueOrDefault();
		}
		return array;
	}

	public IReadOnlyList<TetrisPreset>? GetPresetConfigList(int levelId, int roundIndex)
	{
		return ConfigTetrisPresetByLevelIdAndRound.GetConfigList(levelId, roundIndex, true);
	}

	public List<TetrisSelectGroupData> GetAllGroupByActivityId(int activityId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Tetris> configList = ConfigTetrisByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "俄罗斯方块配置找不到对应的活动id", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<TetrisSelectGroupData>();
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (Tetris item in configList)
		{
			Tetris current = item;
			if (!dictionary.TryGetValue(current.GroupId, out var _))
			{
				dictionary.Add(current.GroupId, new List<int>());
			}
			dictionary[current.GroupId].Add(current.Id);
		}
		List<TetrisSelectGroupData> list = new List<TetrisSelectGroupData>();
		foreach (KeyValuePair<int, List<int>> item2 in dictionary)
		{
			list.Add(new TetrisSelectGroupData
			{
				GroupId = item2.Key,
				ChallengeIds = item2.Value
			});
		}
		return list;
	}

	public Tetris GetLevelConfig(int id)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTetrisById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "俄罗斯方块找不到对应关卡配置", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<Tetris> GetGroupLevels(int activityId, int groupId)
	{
		IReadOnlyList<Tetris> configList = ConfigTetrisByActivityIdAndGroupId.GetConfigList(activityId, groupId, true);
		if (configList == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("groupId", groupId);
			instance.Error((ELogModule)6, (ELogAuthor)100, "俄罗斯方块找不到对应关卡配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return configList;
	}

	public Nullable GetSetting(string key)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTetrisSettingByKey.GetConfig(key, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "俄罗斯方块找不到对应游戏设置", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetGemConfig(int id)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTetrisGemById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "俄罗斯方块找不到对应宝石配置", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public static ActivityTetrisConfig GetOrCreateInstance()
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
		_Instance = new ActivityTetrisConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTetrisConfig()
	{
		CachedShapeMaxCellCount = -1;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
