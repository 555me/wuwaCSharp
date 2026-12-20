using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

[Config(0)]
public class ActivityGeographConfig : ConfigBase
{
	private static ActivityGeographConfig? _Instance;

	public static ActivityGeographConfig Instance => _Instance;

	public Nullable GetLevelConfig(int levelId)
	{
		return ConfigGeographLevelById.GetConfig(levelId, true);
	}

	public IReadOnlyList<GeographLevel> GetAllLevelConfig()
	{
		return ConfigGeographLevelAll.GetConfigList(true) ?? new List<GeographLevel>();
	}

	public List<GeographLevel> GetLevelConfigsByActivity(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		List<GeographLevel> list = new List<GeographLevel>();
		foreach (GeographLevel item in GetAllLevelConfig())
		{
			GeographLevel current = item;
			if (current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public int GetLevelIdByChapter(int activityId, int chapter, EGeographDifficulty difficulty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		foreach (GeographLevel item in GetAllLevelConfig())
		{
			GeographLevel current = item;
			if (current.ActivityId == activityId && current.Chapter == chapter && current.Difficulty == (int)difficulty)
			{
				return current.Id;
			}
		}
		return 0;
	}

	public int GetHintStageCount(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.HintUnlockGuessCountsLength;
	}

	public int GetHintUnlockGuessCount(int levelId, int stage)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (levelConfig.HasValue && stage >= 1)
		{
			GeographLevel value = levelConfig.Value;
			if (stage <= value.HintUnlockGuessCountsLength)
			{
				value = levelConfig.Value;
				return value.HintUnlockGuessCounts(stage - 1);
			}
		}
		return -1;
	}

	public string GetTitleTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetDescriptionTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Description;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetMessageTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Message;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetDialogueTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Dialogue;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetTargetPhotoPath(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.TargetPhotoAssetPath;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public int GetLevelIdByTargetPhotoPath(string? path)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(path))
		{
			return 0;
		}
		foreach (GeographLevel item in GetAllLevelConfig())
		{
			GeographLevel current = item;
			if (current.TargetPhotoAssetPath == path)
			{
				return current.Id;
			}
		}
		return 0;
	}

	public string GetTargetThumbnailPath(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.TargetThumbnailPath;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public int GetChapter(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.Chapter;
	}

	public EGeographDifficulty GetDifficulty(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return EGeographDifficulty.Normal;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return (EGeographDifficulty)valueOrDefault.Difficulty;
	}

	public int GetRewardDrop(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.RewardDrop;
	}

	public int GetMapId(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.MapId;
	}

	public int GetAreaId(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.AreaId;
	}

	public int GetTargetPhotoYaw(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.TargetPhotoYaw;
	}

	public (float Min, float Max) GetMapZoomRange(int levelId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return (Min: 0f, Max: 0f);
		}
		GeographLevel value = levelConfig.Value;
		float mapZoomMin = value.MapZoomMin;
		value = levelConfig.Value;
		return (Min: mapZoomMin, Max: value.MapZoomMax);
	}

	public GeographVector2DInt? GetDefaultOpenPoint(int levelId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		Nullable val;
		if (!levelConfig.HasValue)
		{
			val = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			val = valueOrDefault.DefaultOpenPoint;
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return null;
		}
		IntVector2D value = val2.Value;
		int x = value.X;
		value = val2.Value;
		return new GeographVector2DInt(x, value.Y);
	}

	public GeographVector2DInt GetBubbleFrame(int levelId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		Nullable val;
		if (!levelConfig.HasValue)
		{
			val = null;
		}
		else
		{
			GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
			val = valueOrDefault.BubbleFrame;
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return new GeographVector2DInt(20, 20);
		}
		IntVector2D value = val2.Value;
		int x = value.X;
		value = val2.Value;
		return new GeographVector2DInt(x, value.Y);
	}

	public (GeographVector2DInt Min, GeographVector2DInt Max)? GetCrosshairMoveBox(int levelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			GeographLevel value = levelConfig.Value;
			if (value.CrosshairMoveBoxLength == 2)
			{
				value = levelConfig.Value;
				Nullable val = value.CrosshairMoveBox(0);
				value = levelConfig.Value;
				Nullable val2 = value.CrosshairMoveBox(1);
				if (!val.HasValue || !val2.HasValue)
				{
					return null;
				}
				IntVector2D value2 = val.Value;
				int x = value2.X;
				value2 = val2.Value;
				int x2 = Math.Min(x, value2.X);
				value2 = val.Value;
				int y = value2.Y;
				value2 = val2.Value;
				GeographVector2DInt item = new GeographVector2DInt(x2, Math.Min(y, value2.Y));
				value2 = val.Value;
				int x3 = value2.X;
				value2 = val2.Value;
				int x4 = Math.Max(x3, value2.X);
				value2 = val.Value;
				int y2 = value2.Y;
				value2 = val2.Value;
				return (item, new GeographVector2DInt(x4, Math.Max(y2, value2.Y)));
			}
		}
		return null;
	}

	public (GeographVector2DInt Min, GeographVector2DInt Max)? GetHintPhotoRect(int levelId, int stage)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue || stage < 1)
		{
			return null;
		}
		int num = (stage - 1) * 2;
		int num2 = num + 1;
		GeographLevel value = levelConfig.Value;
		if (num2 >= value.HintPhotoRectsLength)
		{
			return null;
		}
		value = levelConfig.Value;
		Nullable val = value.HintPhotoRects(num);
		value = levelConfig.Value;
		Nullable val2 = value.HintPhotoRects(num + 1);
		if (!val.HasValue || !val2.HasValue)
		{
			return null;
		}
		IntVector2D value2 = val.Value;
		int val3 = Math.Clamp(value2.X, 0, 10000);
		value2 = val.Value;
		int val4 = Math.Clamp(value2.Y, 0, 10000);
		value2 = val2.Value;
		int val5 = Math.Clamp(value2.X, 0, 10000);
		value2 = val2.Value;
		int val6 = Math.Clamp(value2.Y, 0, 10000);
		return (new GeographVector2DInt(Math.Min(val3, val5), Math.Min(val4, val6)), new GeographVector2DInt(Math.Max(val3, val5), Math.Max(val4, val6)));
	}

	public float GetHintBubbleScale(int levelId, int stage)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (levelConfig.HasValue && stage >= 1)
		{
			GeographLevel value = levelConfig.Value;
			if (stage <= value.HintBubbleScalesLength)
			{
				value = levelConfig.Value;
				return value.HintBubbleScales(stage - 1);
			}
		}
		return 1f;
	}

	public int GetHintCircleFrequency(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 0;
		}
		GeographLevel valueOrDefault = levelConfig.GetValueOrDefault();
		return valueOrDefault.HIntCircleFrequency;
	}

	public (GeographVector2DInt Center, int Radius)? GetHintCircle(int levelId, int index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (levelConfig.HasValue && index >= 0)
		{
			GeographLevel value = levelConfig.Value;
			if (index < value.CenterLength)
			{
				value = levelConfig.Value;
				if (index < value.RadiusLength)
				{
					value = levelConfig.Value;
					Nullable val = value.Center(index);
					if (!val.HasValue)
					{
						return null;
					}
					IntVector2D value2 = val.Value;
					int x = value2.X;
					value2 = val.Value;
					GeographVector2DInt item = new GeographVector2DInt(x, value2.Y);
					value = levelConfig.Value;
					return (item, value.Radius(index));
				}
			}
		}
		return null;
	}

	public static ActivityGeographConfig GetOrCreateInstance()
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
		_Instance = new ActivityGeographConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityGeographConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
