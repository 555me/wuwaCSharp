using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;

[Config(0)]
public class LevelPlayReportConfig : ConfigBase
{
	private readonly Dictionary<int, LevelPlayReportDefine.ILevelPlayReportConfigData> LevelPlayReportConfigMapping = new Dictionary<int, LevelPlayReportDefine.ILevelPlayReportConfigData>();

	private static LevelPlayReportConfig? _Instance;

	public static LevelPlayReportConfig Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		foreach (LevelPlayInfoMappingConfig config in ConfigLevelPlayInfoMappingConfigAll.GetConfigList(true))
		{
			LevelPlayInfoMappingConfig current = config;
			LevelPlayReportDefine.LevelPlayReportConfigData levelPlayReportConfigData = Json.Decode<LevelPlayReportDefine.LevelPlayReportConfigData>(current.Data, (JsonSerializerOptions)null);
			if (!LevelPlayReportConfigMapping.ContainsKey(levelPlayReportConfigData.LevelPlayId))
			{
				if (levelPlayReportConfigData.Vars.Length > 1)
				{
					int num = levelPlayReportConfigData.Vars.Length - 1;
					string getBoxNumKey = levelPlayReportConfigData.Vars[num];
					levelPlayReportConfigData.GetBoxNumKey = getBoxNumKey;
					string[] array = new string[num];
					Array.Copy(levelPlayReportConfigData.Vars, 0, array, 0, num);
					levelPlayReportConfigData.Vars = array;
				}
				LevelPlayReportConfigMapping.Add(levelPlayReportConfigData.LevelPlayId, levelPlayReportConfigData);
			}
			else
			{
				Log.Instance.Error((ELogModule)259, (ELogAuthor)64, "玩法信息映射设置失败,重复玩法Id,请联系策划检查", new ReadOnlySpan<(string, object)>(("LevelPlayId", (object)levelPlayReportConfigData.LevelPlayId)));
			}
		}
		return true;
	}

	public LevelPlayReportDefine.ILevelPlayReportConfigData? GetLevelPlayReportConfig(int levelPlayReportId)
	{
		if (LevelPlayReportConfigMapping.TryGetValue(levelPlayReportId, out LevelPlayReportDefine.ILevelPlayReportConfigData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)259, (ELogAuthor)64, "获取玩法信息映设配置失败,请联系策划检查", new ReadOnlySpan<(string, object)>(("LevelPlayId", (object)levelPlayReportId)));
		return null;
	}

	public Nullable GetHiddenBossWindowConfig(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHiddenBossWindowById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)259, (ELogAuthor)64, "找不到隐藏Boss窗口配置", new ReadOnlySpan<(string, object)>(("界面Id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public static LevelPlayReportConfig GetOrCreateInstance()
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
		_Instance = new LevelPlayReportConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelPlayReportConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
