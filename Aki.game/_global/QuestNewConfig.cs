using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class QuestNewConfig : ConfigBase
{
	private readonly Dictionary<string, List<int>> AreaQuestTrackingList = new Dictionary<string, List<int>>();

	private static QuestNewConfig? _Instance;

	public static QuestNewConfig Instance => _Instance;

	protected override bool OnInit()
	{
		InitQuestAreaConfigs();
		return true;
	}

	private void InitQuestAreaConfigs()
	{
	}

	public string? GetTrackEffectPath(string trackEffectEnum)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(trackEffectEnum))
		{
			return null;
		}
		string item = "Name = 'ETrackEffect." + trackEffectEnum + "'";
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("ETrackEffect." + trackEffectEnum, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("全局表路径", "Source/Config/Raw/Tables/q.全局配置");
			buffer[1] = ("查询条件", item);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到全局配置表的配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		GlobalConfigFromCsv value = config.Value;
		return value.Value;
	}

	public string? GetGlobalConfig(string paramName)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(paramName))
		{
			return null;
		}
		string item = "Name = '" + paramName + "'";
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig(paramName, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("全局表路径", "Source/Config/Raw/Tables/q.全局配置");
			buffer[1] = ("查询条件", item);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到全局配置表的配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		GlobalConfigFromCsv value = config.Value;
		return value.Value;
	}

	public Nullable GetDropConfig(int? rewardId)
	{
		if ((!rewardId.HasValue || rewardId.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		Nullable config = ConfigDropPackageById.GetConfig(rewardId.Value, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "DropPackage表配置没找到", new ReadOnlySpan<(string, object)>(("rewardId", (object)rewardId)));
		}
		return config;
	}

	public Nullable GetItemInfoConfig(int itemId)
	{
		Nullable config = ConfigItemInfoById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "ItemInfo表配置没找到", new ReadOnlySpan<(string, object)>(("Id", (object)itemId)));
		}
		return config;
	}

	public IReadOnlyList<QuestType>? GetQuestTypeConfigs()
	{
		return ConfigQuestTypeAll.GetConfigList(true);
	}

	public Nullable GetQuestTypeConfig(int questType)
	{
		Nullable config = ConfigQuestTypeById.GetConfig(questType, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "QuestType表配置没找到", new ReadOnlySpan<(string, object)>(("Id", (object)questType)));
		}
		return config;
	}

	public Nullable GetQuestMainTypeConfig(int mainTypeId)
	{
		Nullable config = ConfigQuestMainTypeById.GetConfig(mainTypeId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "QuestMainType表配置没找到", new ReadOnlySpan<(string, object)>(("Id", (object)mainTypeId)));
		}
		return config;
	}

	public IReadOnlyList<QuestType>? GetQuesTypesByMainType(int questType)
	{
		return ConfigQuestTypeByMainId.GetConfigList(questType, true);
	}

	public string GetQuestMainTypeName(int questType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable questMainTypeConfig = GetQuestMainTypeConfig(questType);
		if (!questMainTypeConfig.HasValue)
		{
			return "";
		}
		QuestMainType value = questMainTypeConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MainTypeName, (string)null) ?? "";
	}

	public string GetQuestTabIcon(int questType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable questMainTypeConfig = GetQuestMainTypeConfig(questType);
		if (!questMainTypeConfig.HasValue)
		{
			return "";
		}
		QuestMainType value = questMainTypeConfig.Value;
		return value.QuestTabIcon;
	}

	public string GetQuestTypeMark(int markId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTaskMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "地图标记表TaskMark：MarkId = 的配置找不到", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			return "";
		}
		TaskMark value = config.Value;
		if (StringUtils.IsBlank(value.MarkPic))
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)66, "地图标记表MarkPic为空", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
		}
		value = config.Value;
		return value.MarkPic;
	}

	public Nullable GetQuestMarkConfig(int markId)
	{
		Nullable config = ConfigTaskMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "地图标记表TaskMark：MarkId = 的配置找不到", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
		}
		return config;
	}

	public int? GetQuestTypeMarkId(int questType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable questMainTypeConfig = GetQuestMainTypeConfig(questType);
		if (!questMainTypeConfig.HasValue)
		{
			return null;
		}
		QuestMainType value = questMainTypeConfig.Value;
		return value.TrackIconId;
	}

	public Nullable GetChapterConfig(int chapterId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigQuestChapterById.GetConfig(chapterId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务章节表：id = 的配置找不到", new ReadOnlySpan<(string, object)>(("chapterId", (object)chapterId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetOccupationConfig(string occupationId)
	{
		Nullable config = ConfigOccupationConfigById.GetConfig(occupationId, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("全局表路径", "Source/Config/Raw/Tables/k.可视化编辑/z.占用组配置");
			buffer[1] = ("Id", occupationId);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到占用配置表的配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public Nullable GetNewOccupationConfig(string occupationId)
	{
		Nullable config = ConfigNewOccupationConfigById.GetConfig(occupationId, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("全局表路径", "Source/Config/Raw/Tables/k.可视化编辑/z.占用组配置");
			buffer[1] = ("Id", occupationId);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到占用配置表的配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public string? GetOccupationResourceName(string occupationId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable occupationConfig = GetOccupationConfig(occupationId);
		if (!occupationConfig.HasValue)
		{
			return "";
		}
		PublicUtil instance = PublicUtil.Instance;
		OccupationConfig value = occupationConfig.Value;
		return instance.GetConfigTextByTable(ETableText.OccupationConfigName, value.Id);
	}

	public string? GetOccupationType(string occupationId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable occupationConfig = GetOccupationConfig(occupationId);
		if (!occupationConfig.HasValue)
		{
			return "";
		}
		OccupationConfig value = occupationConfig.Value;
		return value.OccupationType;
	}

	public Nullable GetQuestConfig(int questId)
	{
		Nullable config = ConfigQuestDataById.GetConfig(questId, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "找不到任务配置", new ReadOnlySpan<(string, object)>(("questId", (object)questId)));
		}
		return config;
	}

	public Nullable GetQuestNodeConfig(int questId, int nodeId)
	{
		Nullable config = ConfigQuestNodeDataByKey.GetConfig($"{questId}_{nodeId}", false);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("questId", questId);
			buffer[1] = ("nodeId", nodeId);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到任务节点配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public string? GetQuestTypeColor(int questType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable questTypeConfig = GetQuestTypeConfig(questType);
		if (!questTypeConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务类型表：id = 的配置找不到", new ReadOnlySpan<(string, object)>(("questType", (object)questType)));
			return null;
		}
		QuestType value = questTypeConfig.Value;
		return value.TypeColor;
	}

	public string? GetQuestMainTypeCircleColor(int questType)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable questTypeConfig = GetQuestTypeConfig(questType);
		if (!questTypeConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务类型表：id = 的配置找不到", new ReadOnlySpan<(string, object)>(("questType", (object)questType)));
			return null;
		}
		QuestType value = questTypeConfig.Value;
		QuestMainType value2 = GetQuestMainTypeConfig(value.MainId).Value;
		return value2.CircleColor;
	}

	public string? GetQuestMainTypeTrackBgColor(int questType)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable questTypeConfig = GetQuestTypeConfig(questType);
		if (!questTypeConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务类型表：id = 的配置找不到", new ReadOnlySpan<(string, object)>(("questType", (object)questType)));
			return null;
		}
		QuestType value = questTypeConfig.Value;
		QuestMainType value2 = GetQuestMainTypeConfig(value.MainId).Value;
		return value2.TrackBgColor;
	}

	public string? GetQuestTypeTextColor(int questType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable questTypeConfig = GetQuestTypeConfig(questType);
		if (!questTypeConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务类型表：id = 的配置找不到", new ReadOnlySpan<(string, object)>(("questType", (object)questType)));
			return null;
		}
		QuestType value = questTypeConfig.Value;
		return value.TextColor;
	}

	public int? GetNewTipsShowTime(int questType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable questMainTypeConfig = GetQuestMainTypeConfig(questType);
		if (!questMainTypeConfig.HasValue)
		{
			return 0;
		}
		QuestMainType value = questMainTypeConfig.Value;
		return value.NewQuestTipTime;
	}

	public int? GetQuestUpdateShowTime(int questType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable questMainTypeConfig = GetQuestMainTypeConfig(questType);
		if (!questMainTypeConfig.HasValue)
		{
			return 0;
		}
		QuestMainType value = questMainTypeConfig.Value;
		return value.QuestUpdateTipsTime;
	}

	public List<int>? GetQuestNodeAreaInfo(int questId, int nodeId)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		string text = $"{questId}_{nodeId}";
		Nullable config = ConfigAreaQuestTrackingById.GetConfig(text, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("questId", questId);
			buffer[1] = ("nodeId", nodeId);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到任务节点所在的区域信息", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		AreaQuestTracking value = config.Value;
		return new List<int>(value.GetAreaListArray());
	}

	public static QuestNewConfig GetOrCreateInstance()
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
		_Instance = new QuestNewConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestNewConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
