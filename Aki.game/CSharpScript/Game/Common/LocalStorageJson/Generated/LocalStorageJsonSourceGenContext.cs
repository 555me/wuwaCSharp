using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Aki.Game.Module.Chronicle;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.WorldMap;
using FilterDefine;

namespace CSharpScript.Game.Common.LocalStorageJson.Generated;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata, IncludeFields = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(bool?))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(double?))]
[JsonSerializable(typeof(double[]))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(float?))]
[JsonSerializable(typeof(float[]))]
[JsonSerializable(typeof(AbyssDangoOwnerData))]
[JsonSerializable(typeof(ActivityCacheData))]
[JsonSerializable(typeof(Dictionary<int, ChronicleRecentQuestRecord>))]
[JsonSerializable(typeof(AreaExplorePlayState))]
[JsonSerializable(typeof(EMapNoteId))]
[JsonSerializable(typeof(EExploreType))]
[JsonSerializable(typeof(EFunction))]
[JsonSerializable(typeof(EMotorMusicPlayMode))]
[JsonSerializable(typeof(EPlayPointState))]
[JsonSerializable(typeof(ERouletteType))]
[JsonSerializable(typeof(ERouletteType?))]
[JsonSerializable(typeof(EVisionLevelUpIdentify))]
[JsonSerializable(typeof(EVisionLevelUpIdentify?))]
[JsonSerializable(typeof(EVisionLevelUpMaterialPutInMode))]
[JsonSerializable(typeof(EVisionLevelUpMaterialPutInMode?))]
[JsonSerializable(typeof(EVisionLevelUpMaterialUseType))]
[JsonSerializable(typeof(EVisionLevelUpMaterialUseType?))]
[JsonSerializable(typeof(FilterDefine.EFilterType))]
[JsonSerializable(typeof(FilterStorageData))]
[JsonSerializable(typeof(GamepadTypeUsage))]
[JsonSerializable(typeof(GameQualityData))]
[JsonSerializable(typeof(LocalFriendApplication))]
[JsonSerializable(typeof(LocalPlayerIpLevelData))]
[JsonSerializable(typeof(LocalPlayerIpLevelData[]))]
[JsonSerializable(typeof(MarqueeStorageData))]
[JsonSerializable(typeof(QuestReviewRecallLocalState))]
[JsonSerializable(typeof(RacingBetsRedDotState))]
[JsonSerializable(typeof(RegionAndIpSt))]
[JsonSerializable(typeof(SortStorageData))]
[JsonSerializable(typeof(SolarSchoolLocalStorageData))]
[JsonSerializable(typeof(SolarSchoolActivityLocalData))]
[JsonSerializable(typeof(SolarSchoolSlotLocalData))]
[JsonSerializable(typeof(SolarSchoolRedDotLocalData))]
[JsonSerializable(typeof(Dictionary<int, SolarSchoolRedDotLocalData>))]
[JsonSerializable(typeof(Dictionary<int, SolarSchoolActivityLocalData>))]
[JsonSerializable(typeof(Dictionary<int, SolarSchoolSlotLocalData>))]
[JsonSerializable(typeof(Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>))]
[JsonSerializable(typeof(Dictionary<EFunction, int>))]
[JsonSerializable(typeof(Dictionary<FilterDefine.EFilterType, List<int>>))]
[JsonSerializable(typeof(Dictionary<int, bool>))]
[JsonSerializable(typeof(Dictionary<int, double>))]
[JsonSerializable(typeof(Dictionary<int, float>))]
[JsonSerializable(typeof(Dictionary<int, float[]>))]
[JsonSerializable(typeof(Dictionary<int, AbyssDangoOwnerData>))]
[JsonSerializable(typeof(Dictionary<int, AreaExplorePlayState>))]
[JsonSerializable(typeof(Dictionary<int, LocalFriendApplication>))]
[JsonSerializable(typeof(Dictionary<int, Dictionary<int, double>>))]
[JsonSerializable(typeof(Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>))]
[JsonSerializable(typeof(Dictionary<int, Dictionary<int, AreaExplorePlayState>>))]
[JsonSerializable(typeof(Dictionary<int, Dictionary<int, HashSet<int>>>))]
[JsonSerializable(typeof(Dictionary<int, HashSet<int>>))]
[JsonSerializable(typeof(Dictionary<int, List<int>>))]
[JsonSerializable(typeof(Dictionary<int, int>))]
[JsonSerializable(typeof(Dictionary<int, int[]>))]
[JsonSerializable(typeof(Dictionary<int, long>))]
[JsonSerializable(typeof(Dictionary<int, string>))]
[JsonSerializable(typeof(Dictionary<string, bool>))]
[JsonSerializable(typeof(Dictionary<string, FilterStorageData>))]
[JsonSerializable(typeof(Dictionary<string, GamepadTypeUsage>))]
[JsonSerializable(typeof(Dictionary<string, LocalPlayerIpLevelData[]>))]
[JsonSerializable(typeof(Dictionary<string, MarqueeStorageData>))]
[JsonSerializable(typeof(Dictionary<string, RegionAndIpSt>))]
[JsonSerializable(typeof(Dictionary<string, SortStorageData>))]
[JsonSerializable(typeof(Dictionary<string, List<ActivityCacheData>>))]
[JsonSerializable(typeof(Dictionary<string, int>))]
[JsonSerializable(typeof(HashSet<EMapNoteId>))]
[JsonSerializable(typeof(HashSet<int>))]
[JsonSerializable(typeof(List<ActivityCacheData>))]
[JsonSerializable(typeof(List<EPlayPointState>))]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(int?))]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(IRacingBetsSettlementMainViewRecord))]
[JsonSerializable(typeof(Dictionary<string, IList<IList<string>>>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "9.0.12.26613")]
internal class LocalStorageJsonSourceGenContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<double[]>? _DoubleArray;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<float?>? _NullableSingle;

	private JsonTypeInfo<float[]>? _SingleArray;

	private JsonTypeInfo<AbyssDangoOwnerData>? _AbyssDangoOwnerData;

	private JsonTypeInfo<ActivityCacheData>? _ActivityCacheData;

	private JsonTypeInfo<ChronicleRecentQuestRecord>? _ChronicleRecentQuestRecord;

	private JsonTypeInfo<AreaExplorePlayState>? _AreaExplorePlayState;

	private JsonTypeInfo<ESolarSchoolLocalRecordType>? _ESolarSchoolLocalRecordType;

	private JsonTypeInfo<SolarSchoolActivityLocalData>? _SolarSchoolActivityLocalData;

	private JsonTypeInfo<SolarSchoolLocalStorageData>? _SolarSchoolLocalStorageData;

	private JsonTypeInfo<SolarSchoolRedDotLocalData>? _SolarSchoolRedDotLocalData;

	private JsonTypeInfo<SolarSchoolSlotLocalData>? _SolarSchoolSlotLocalData;

	private JsonTypeInfo<EMapNoteId>? _EMapNoteId;

	private JsonTypeInfo<EExploreType>? _EExploreType;

	private JsonTypeInfo<EFunction>? _EFunction;

	private JsonTypeInfo<EMotorMusicPlayMode>? _EMotorMusicPlayMode;

	private JsonTypeInfo<EPlayPointState>? _EPlayPointState;

	private JsonTypeInfo<ERouletteType>? _ERouletteType;

	private JsonTypeInfo<ERouletteType?>? _NullableERouletteType;

	private JsonTypeInfo<EVisionLevelUpIdentify>? _EVisionLevelUpIdentify;

	private JsonTypeInfo<EVisionLevelUpIdentify?>? _NullableEVisionLevelUpIdentify;

	private JsonTypeInfo<EVisionLevelUpMaterialPutInMode>? _EVisionLevelUpMaterialPutInMode;

	private JsonTypeInfo<EVisionLevelUpMaterialPutInMode?>? _NullableEVisionLevelUpMaterialPutInMode;

	private JsonTypeInfo<EVisionLevelUpMaterialUseType>? _EVisionLevelUpMaterialUseType;

	private JsonTypeInfo<EVisionLevelUpMaterialUseType?>? _NullableEVisionLevelUpMaterialUseType;

	private JsonTypeInfo<FilterDefine.EFilterType>? _EFilterType;

	private JsonTypeInfo<FilterStorageData>? _FilterStorageData;

	private JsonTypeInfo<GamepadTypeUsage>? _GamepadTypeUsage;

	private JsonTypeInfo<GameQualityData>? _GameQualityData;

	private JsonTypeInfo<IRacingBetsSettlementMainViewRecord>? _IRacingBetsSettlementMainViewRecord;

	private JsonTypeInfo<LocalFriendApplication>? _LocalFriendApplication;

	private JsonTypeInfo<LocalPlayerIpLevelData>? _LocalPlayerIpLevelData;

	private JsonTypeInfo<LocalPlayerIpLevelData[]>? _LocalPlayerIpLevelDataArray;

	private JsonTypeInfo<MarqueeStorageData>? _MarqueeStorageData;

	private JsonTypeInfo<QuestReviewRecallLocalState>? _QuestReviewRecallLocalState;

	private JsonTypeInfo<RacingBetsRedDotState>? _RacingBetsRedDotState;

	private JsonTypeInfo<RegionAndIpSt>? _RegionAndIpSt;

	private JsonTypeInfo<SortStorageData>? _SortStorageData;

	private JsonTypeInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>>? _DictionaryESolarSchoolLocalRecordTypeHashSetInt32;

	private JsonTypeInfo<Dictionary<EFunction, int>>? _DictionaryEFunctionInt32;

	private JsonTypeInfo<Dictionary<FilterDefine.EFilterType, List<int>>>? _DictionaryEFilterTypeListInt32;

	private JsonTypeInfo<Dictionary<int, bool>>? _DictionaryInt32Boolean;

	private JsonTypeInfo<Dictionary<int, double>>? _DictionaryInt32Double;

	private JsonTypeInfo<Dictionary<int, float[]>>? _DictionaryInt32SingleArray;

	private JsonTypeInfo<Dictionary<int, float>>? _DictionaryInt32Single;

	private JsonTypeInfo<Dictionary<int, AbyssDangoOwnerData>>? _DictionaryInt32AbyssDangoOwnerData;

	private JsonTypeInfo<Dictionary<int, ChronicleRecentQuestRecord>>? _DictionaryInt32ChronicleRecentQuestRecord;

	private JsonTypeInfo<Dictionary<int, AreaExplorePlayState>>? _DictionaryInt32AreaExplorePlayState;

	private JsonTypeInfo<Dictionary<int, SolarSchoolActivityLocalData>>? _DictionaryInt32SolarSchoolActivityLocalData;

	private JsonTypeInfo<Dictionary<int, SolarSchoolRedDotLocalData>>? _DictionaryInt32SolarSchoolRedDotLocalData;

	private JsonTypeInfo<Dictionary<int, SolarSchoolSlotLocalData>>? _DictionaryInt32SolarSchoolSlotLocalData;

	private JsonTypeInfo<Dictionary<int, LocalFriendApplication>>? _DictionaryInt32LocalFriendApplication;

	private JsonTypeInfo<Dictionary<int, Dictionary<int, double>>>? _DictionaryInt32DictionaryInt32Double;

	private JsonTypeInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>>? _DictionaryInt32DictionaryInt32AbyssDangoOwnerData;

	private JsonTypeInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>>? _DictionaryInt32DictionaryInt32AreaExplorePlayState;

	private JsonTypeInfo<Dictionary<int, Dictionary<int, HashSet<int>>>>? _DictionaryInt32DictionaryInt32HashSetInt32;

	private JsonTypeInfo<Dictionary<int, HashSet<int>>>? _DictionaryInt32HashSetInt32;

	private JsonTypeInfo<Dictionary<int, List<int>>>? _DictionaryInt32ListInt32;

	private JsonTypeInfo<Dictionary<int, int[]>>? _DictionaryInt32Int32Array;

	private JsonTypeInfo<Dictionary<int, int>>? _DictionaryInt32Int32;

	private JsonTypeInfo<Dictionary<int, long>>? _DictionaryInt32Int64;

	private JsonTypeInfo<Dictionary<int, string>>? _DictionaryInt32String;

	private JsonTypeInfo<Dictionary<string, bool>>? _DictionaryStringBoolean;

	private JsonTypeInfo<Dictionary<string, FilterStorageData>>? _DictionaryStringFilterStorageData;

	private JsonTypeInfo<Dictionary<string, GamepadTypeUsage>>? _DictionaryStringGamepadTypeUsage;

	private JsonTypeInfo<Dictionary<string, LocalPlayerIpLevelData[]>>? _DictionaryStringLocalPlayerIpLevelDataArray;

	private JsonTypeInfo<Dictionary<string, MarqueeStorageData>>? _DictionaryStringMarqueeStorageData;

	private JsonTypeInfo<Dictionary<string, RegionAndIpSt>>? _DictionaryStringRegionAndIpSt;

	private JsonTypeInfo<Dictionary<string, SortStorageData>>? _DictionaryStringSortStorageData;

	private JsonTypeInfo<Dictionary<string, IList<IList<string>>>>? _DictionaryStringIListIListString;

	private JsonTypeInfo<Dictionary<string, List<ActivityCacheData>>>? _DictionaryStringListActivityCacheData;

	private JsonTypeInfo<Dictionary<string, int>>? _DictionaryStringInt32;

	private JsonTypeInfo<HashSet<EMapNoteId>>? _HashSetEMapNoteId;

	private JsonTypeInfo<HashSet<int>>? _HashSetInt32;

	private JsonTypeInfo<IList<IList<string>>>? _IListIListString;

	private JsonTypeInfo<IList<string>>? _IListString;

	private JsonTypeInfo<List<ActivityCacheData>>? _ListActivityCacheData;

	private JsonTypeInfo<List<EPlayPointState>>? _ListEPlayPointState;

	private JsonTypeInfo<List<int>>? _ListInt32;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<int[]>? _Int32Array;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<object>? _Object;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<string[]>? _StringArray;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		IncludeFields = true
	};

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<double[]> DoubleArray => _DoubleArray ?? (_DoubleArray = (JsonTypeInfo<double[]>)Options.GetTypeInfo(typeof(double[])));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<float?> NullableSingle => _NullableSingle ?? (_NullableSingle = (JsonTypeInfo<float?>)Options.GetTypeInfo(typeof(float?)));

	public JsonTypeInfo<float[]> SingleArray => _SingleArray ?? (_SingleArray = (JsonTypeInfo<float[]>)Options.GetTypeInfo(typeof(float[])));

	public JsonTypeInfo<AbyssDangoOwnerData> AbyssDangoOwnerData => _AbyssDangoOwnerData ?? (_AbyssDangoOwnerData = (JsonTypeInfo<AbyssDangoOwnerData>)Options.GetTypeInfo(typeof(AbyssDangoOwnerData)));

	public JsonTypeInfo<ActivityCacheData> ActivityCacheData => _ActivityCacheData ?? (_ActivityCacheData = (JsonTypeInfo<ActivityCacheData>)Options.GetTypeInfo(typeof(ActivityCacheData)));

	public JsonTypeInfo<ChronicleRecentQuestRecord> ChronicleRecentQuestRecord => _ChronicleRecentQuestRecord ?? (_ChronicleRecentQuestRecord = (JsonTypeInfo<ChronicleRecentQuestRecord>)Options.GetTypeInfo(typeof(ChronicleRecentQuestRecord)));

	public JsonTypeInfo<AreaExplorePlayState> AreaExplorePlayState => _AreaExplorePlayState ?? (_AreaExplorePlayState = (JsonTypeInfo<AreaExplorePlayState>)Options.GetTypeInfo(typeof(AreaExplorePlayState)));

	public JsonTypeInfo<ESolarSchoolLocalRecordType> ESolarSchoolLocalRecordType => _ESolarSchoolLocalRecordType ?? (_ESolarSchoolLocalRecordType = (JsonTypeInfo<ESolarSchoolLocalRecordType>)Options.GetTypeInfo(typeof(ESolarSchoolLocalRecordType)));

	public JsonTypeInfo<SolarSchoolActivityLocalData> SolarSchoolActivityLocalData => _SolarSchoolActivityLocalData ?? (_SolarSchoolActivityLocalData = (JsonTypeInfo<SolarSchoolActivityLocalData>)Options.GetTypeInfo(typeof(SolarSchoolActivityLocalData)));

	public JsonTypeInfo<SolarSchoolLocalStorageData> SolarSchoolLocalStorageData => _SolarSchoolLocalStorageData ?? (_SolarSchoolLocalStorageData = (JsonTypeInfo<SolarSchoolLocalStorageData>)Options.GetTypeInfo(typeof(SolarSchoolLocalStorageData)));

	public JsonTypeInfo<SolarSchoolRedDotLocalData> SolarSchoolRedDotLocalData => _SolarSchoolRedDotLocalData ?? (_SolarSchoolRedDotLocalData = (JsonTypeInfo<SolarSchoolRedDotLocalData>)Options.GetTypeInfo(typeof(SolarSchoolRedDotLocalData)));

	public JsonTypeInfo<SolarSchoolSlotLocalData> SolarSchoolSlotLocalData => _SolarSchoolSlotLocalData ?? (_SolarSchoolSlotLocalData = (JsonTypeInfo<SolarSchoolSlotLocalData>)Options.GetTypeInfo(typeof(SolarSchoolSlotLocalData)));

	public JsonTypeInfo<EMapNoteId> EMapNoteId => _EMapNoteId ?? (_EMapNoteId = (JsonTypeInfo<EMapNoteId>)Options.GetTypeInfo(typeof(EMapNoteId)));

	public JsonTypeInfo<EExploreType> EExploreType => _EExploreType ?? (_EExploreType = (JsonTypeInfo<EExploreType>)Options.GetTypeInfo(typeof(EExploreType)));

	public JsonTypeInfo<EFunction> EFunction => _EFunction ?? (_EFunction = (JsonTypeInfo<EFunction>)Options.GetTypeInfo(typeof(EFunction)));

	public JsonTypeInfo<EMotorMusicPlayMode> EMotorMusicPlayMode => _EMotorMusicPlayMode ?? (_EMotorMusicPlayMode = (JsonTypeInfo<EMotorMusicPlayMode>)Options.GetTypeInfo(typeof(EMotorMusicPlayMode)));

	public JsonTypeInfo<EPlayPointState> EPlayPointState => _EPlayPointState ?? (_EPlayPointState = (JsonTypeInfo<EPlayPointState>)Options.GetTypeInfo(typeof(EPlayPointState)));

	public JsonTypeInfo<ERouletteType> ERouletteType => _ERouletteType ?? (_ERouletteType = (JsonTypeInfo<ERouletteType>)Options.GetTypeInfo(typeof(ERouletteType)));

	public JsonTypeInfo<ERouletteType?> NullableERouletteType => _NullableERouletteType ?? (_NullableERouletteType = (JsonTypeInfo<ERouletteType?>)Options.GetTypeInfo(typeof(ERouletteType?)));

	public JsonTypeInfo<EVisionLevelUpIdentify> EVisionLevelUpIdentify => _EVisionLevelUpIdentify ?? (_EVisionLevelUpIdentify = (JsonTypeInfo<EVisionLevelUpIdentify>)Options.GetTypeInfo(typeof(EVisionLevelUpIdentify)));

	public JsonTypeInfo<EVisionLevelUpIdentify?> NullableEVisionLevelUpIdentify => _NullableEVisionLevelUpIdentify ?? (_NullableEVisionLevelUpIdentify = (JsonTypeInfo<EVisionLevelUpIdentify?>)Options.GetTypeInfo(typeof(EVisionLevelUpIdentify?)));

	public JsonTypeInfo<EVisionLevelUpMaterialPutInMode> EVisionLevelUpMaterialPutInMode => _EVisionLevelUpMaterialPutInMode ?? (_EVisionLevelUpMaterialPutInMode = (JsonTypeInfo<EVisionLevelUpMaterialPutInMode>)Options.GetTypeInfo(typeof(EVisionLevelUpMaterialPutInMode)));

	public JsonTypeInfo<EVisionLevelUpMaterialPutInMode?> NullableEVisionLevelUpMaterialPutInMode => _NullableEVisionLevelUpMaterialPutInMode ?? (_NullableEVisionLevelUpMaterialPutInMode = (JsonTypeInfo<EVisionLevelUpMaterialPutInMode?>)Options.GetTypeInfo(typeof(EVisionLevelUpMaterialPutInMode?)));

	public JsonTypeInfo<EVisionLevelUpMaterialUseType> EVisionLevelUpMaterialUseType => _EVisionLevelUpMaterialUseType ?? (_EVisionLevelUpMaterialUseType = (JsonTypeInfo<EVisionLevelUpMaterialUseType>)Options.GetTypeInfo(typeof(EVisionLevelUpMaterialUseType)));

	public JsonTypeInfo<EVisionLevelUpMaterialUseType?> NullableEVisionLevelUpMaterialUseType => _NullableEVisionLevelUpMaterialUseType ?? (_NullableEVisionLevelUpMaterialUseType = (JsonTypeInfo<EVisionLevelUpMaterialUseType?>)Options.GetTypeInfo(typeof(EVisionLevelUpMaterialUseType?)));

	public JsonTypeInfo<FilterDefine.EFilterType> EFilterType => _EFilterType ?? (_EFilterType = (JsonTypeInfo<FilterDefine.EFilterType>)Options.GetTypeInfo(typeof(FilterDefine.EFilterType)));

	public JsonTypeInfo<FilterStorageData> FilterStorageData => _FilterStorageData ?? (_FilterStorageData = (JsonTypeInfo<FilterStorageData>)Options.GetTypeInfo(typeof(FilterStorageData)));

	public JsonTypeInfo<GamepadTypeUsage> GamepadTypeUsage => _GamepadTypeUsage ?? (_GamepadTypeUsage = (JsonTypeInfo<GamepadTypeUsage>)Options.GetTypeInfo(typeof(GamepadTypeUsage)));

	public JsonTypeInfo<GameQualityData> GameQualityData => _GameQualityData ?? (_GameQualityData = (JsonTypeInfo<GameQualityData>)Options.GetTypeInfo(typeof(GameQualityData)));

	public JsonTypeInfo<IRacingBetsSettlementMainViewRecord> IRacingBetsSettlementMainViewRecord => _IRacingBetsSettlementMainViewRecord ?? (_IRacingBetsSettlementMainViewRecord = (JsonTypeInfo<IRacingBetsSettlementMainViewRecord>)Options.GetTypeInfo(typeof(IRacingBetsSettlementMainViewRecord)));

	public JsonTypeInfo<LocalFriendApplication> LocalFriendApplication => _LocalFriendApplication ?? (_LocalFriendApplication = (JsonTypeInfo<LocalFriendApplication>)Options.GetTypeInfo(typeof(LocalFriendApplication)));

	public JsonTypeInfo<LocalPlayerIpLevelData> LocalPlayerIpLevelData => _LocalPlayerIpLevelData ?? (_LocalPlayerIpLevelData = (JsonTypeInfo<LocalPlayerIpLevelData>)Options.GetTypeInfo(typeof(LocalPlayerIpLevelData)));

	public JsonTypeInfo<LocalPlayerIpLevelData[]> LocalPlayerIpLevelDataArray => _LocalPlayerIpLevelDataArray ?? (_LocalPlayerIpLevelDataArray = (JsonTypeInfo<LocalPlayerIpLevelData[]>)Options.GetTypeInfo(typeof(LocalPlayerIpLevelData[])));

	public JsonTypeInfo<MarqueeStorageData> MarqueeStorageData => _MarqueeStorageData ?? (_MarqueeStorageData = (JsonTypeInfo<MarqueeStorageData>)Options.GetTypeInfo(typeof(MarqueeStorageData)));

	public JsonTypeInfo<QuestReviewRecallLocalState> QuestReviewRecallLocalState => _QuestReviewRecallLocalState ?? (_QuestReviewRecallLocalState = (JsonTypeInfo<QuestReviewRecallLocalState>)Options.GetTypeInfo(typeof(QuestReviewRecallLocalState)));

	public JsonTypeInfo<RacingBetsRedDotState> RacingBetsRedDotState => _RacingBetsRedDotState ?? (_RacingBetsRedDotState = (JsonTypeInfo<RacingBetsRedDotState>)Options.GetTypeInfo(typeof(RacingBetsRedDotState)));

	public JsonTypeInfo<RegionAndIpSt> RegionAndIpSt => _RegionAndIpSt ?? (_RegionAndIpSt = (JsonTypeInfo<RegionAndIpSt>)Options.GetTypeInfo(typeof(RegionAndIpSt)));

	public JsonTypeInfo<SortStorageData> SortStorageData => _SortStorageData ?? (_SortStorageData = (JsonTypeInfo<SortStorageData>)Options.GetTypeInfo(typeof(SortStorageData)));

	public JsonTypeInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>> DictionaryESolarSchoolLocalRecordTypeHashSetInt32 => _DictionaryESolarSchoolLocalRecordTypeHashSetInt32 ?? (_DictionaryESolarSchoolLocalRecordTypeHashSetInt32 = (JsonTypeInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>>)Options.GetTypeInfo(typeof(Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>)));

	public JsonTypeInfo<Dictionary<EFunction, int>> DictionaryEFunctionInt32 => _DictionaryEFunctionInt32 ?? (_DictionaryEFunctionInt32 = (JsonTypeInfo<Dictionary<EFunction, int>>)Options.GetTypeInfo(typeof(Dictionary<EFunction, int>)));

	public JsonTypeInfo<Dictionary<FilterDefine.EFilterType, List<int>>> DictionaryEFilterTypeListInt32 => _DictionaryEFilterTypeListInt32 ?? (_DictionaryEFilterTypeListInt32 = (JsonTypeInfo<Dictionary<FilterDefine.EFilterType, List<int>>>)Options.GetTypeInfo(typeof(Dictionary<FilterDefine.EFilterType, List<int>>)));

	public JsonTypeInfo<Dictionary<int, bool>> DictionaryInt32Boolean => _DictionaryInt32Boolean ?? (_DictionaryInt32Boolean = (JsonTypeInfo<Dictionary<int, bool>>)Options.GetTypeInfo(typeof(Dictionary<int, bool>)));

	public JsonTypeInfo<Dictionary<int, double>> DictionaryInt32Double => _DictionaryInt32Double ?? (_DictionaryInt32Double = (JsonTypeInfo<Dictionary<int, double>>)Options.GetTypeInfo(typeof(Dictionary<int, double>)));

	public JsonTypeInfo<Dictionary<int, float[]>> DictionaryInt32SingleArray => _DictionaryInt32SingleArray ?? (_DictionaryInt32SingleArray = (JsonTypeInfo<Dictionary<int, float[]>>)Options.GetTypeInfo(typeof(Dictionary<int, float[]>)));

	public JsonTypeInfo<Dictionary<int, float>> DictionaryInt32Single => _DictionaryInt32Single ?? (_DictionaryInt32Single = (JsonTypeInfo<Dictionary<int, float>>)Options.GetTypeInfo(typeof(Dictionary<int, float>)));

	public JsonTypeInfo<Dictionary<int, AbyssDangoOwnerData>> DictionaryInt32AbyssDangoOwnerData => _DictionaryInt32AbyssDangoOwnerData ?? (_DictionaryInt32AbyssDangoOwnerData = (JsonTypeInfo<Dictionary<int, AbyssDangoOwnerData>>)Options.GetTypeInfo(typeof(Dictionary<int, AbyssDangoOwnerData>)));

	public JsonTypeInfo<Dictionary<int, ChronicleRecentQuestRecord>> DictionaryInt32ChronicleRecentQuestRecord => _DictionaryInt32ChronicleRecentQuestRecord ?? (_DictionaryInt32ChronicleRecentQuestRecord = (JsonTypeInfo<Dictionary<int, ChronicleRecentQuestRecord>>)Options.GetTypeInfo(typeof(Dictionary<int, ChronicleRecentQuestRecord>)));

	public JsonTypeInfo<Dictionary<int, AreaExplorePlayState>> DictionaryInt32AreaExplorePlayState => _DictionaryInt32AreaExplorePlayState ?? (_DictionaryInt32AreaExplorePlayState = (JsonTypeInfo<Dictionary<int, AreaExplorePlayState>>)Options.GetTypeInfo(typeof(Dictionary<int, AreaExplorePlayState>)));

	public JsonTypeInfo<Dictionary<int, SolarSchoolActivityLocalData>> DictionaryInt32SolarSchoolActivityLocalData => _DictionaryInt32SolarSchoolActivityLocalData ?? (_DictionaryInt32SolarSchoolActivityLocalData = (JsonTypeInfo<Dictionary<int, SolarSchoolActivityLocalData>>)Options.GetTypeInfo(typeof(Dictionary<int, SolarSchoolActivityLocalData>)));

	public JsonTypeInfo<Dictionary<int, SolarSchoolRedDotLocalData>> DictionaryInt32SolarSchoolRedDotLocalData => _DictionaryInt32SolarSchoolRedDotLocalData ?? (_DictionaryInt32SolarSchoolRedDotLocalData = (JsonTypeInfo<Dictionary<int, SolarSchoolRedDotLocalData>>)Options.GetTypeInfo(typeof(Dictionary<int, SolarSchoolRedDotLocalData>)));

	public JsonTypeInfo<Dictionary<int, SolarSchoolSlotLocalData>> DictionaryInt32SolarSchoolSlotLocalData => _DictionaryInt32SolarSchoolSlotLocalData ?? (_DictionaryInt32SolarSchoolSlotLocalData = (JsonTypeInfo<Dictionary<int, SolarSchoolSlotLocalData>>)Options.GetTypeInfo(typeof(Dictionary<int, SolarSchoolSlotLocalData>)));

	public JsonTypeInfo<Dictionary<int, LocalFriendApplication>> DictionaryInt32LocalFriendApplication => _DictionaryInt32LocalFriendApplication ?? (_DictionaryInt32LocalFriendApplication = (JsonTypeInfo<Dictionary<int, LocalFriendApplication>>)Options.GetTypeInfo(typeof(Dictionary<int, LocalFriendApplication>)));

	public JsonTypeInfo<Dictionary<int, Dictionary<int, double>>> DictionaryInt32DictionaryInt32Double => _DictionaryInt32DictionaryInt32Double ?? (_DictionaryInt32DictionaryInt32Double = (JsonTypeInfo<Dictionary<int, Dictionary<int, double>>>)Options.GetTypeInfo(typeof(Dictionary<int, Dictionary<int, double>>)));

	public JsonTypeInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>> DictionaryInt32DictionaryInt32AbyssDangoOwnerData => _DictionaryInt32DictionaryInt32AbyssDangoOwnerData ?? (_DictionaryInt32DictionaryInt32AbyssDangoOwnerData = (JsonTypeInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>>)Options.GetTypeInfo(typeof(Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>)));

	public JsonTypeInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>> DictionaryInt32DictionaryInt32AreaExplorePlayState => _DictionaryInt32DictionaryInt32AreaExplorePlayState ?? (_DictionaryInt32DictionaryInt32AreaExplorePlayState = (JsonTypeInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>>)Options.GetTypeInfo(typeof(Dictionary<int, Dictionary<int, AreaExplorePlayState>>)));

	public JsonTypeInfo<Dictionary<int, Dictionary<int, HashSet<int>>>> DictionaryInt32DictionaryInt32HashSetInt32 => _DictionaryInt32DictionaryInt32HashSetInt32 ?? (_DictionaryInt32DictionaryInt32HashSetInt32 = (JsonTypeInfo<Dictionary<int, Dictionary<int, HashSet<int>>>>)Options.GetTypeInfo(typeof(Dictionary<int, Dictionary<int, HashSet<int>>>)));

	public JsonTypeInfo<Dictionary<int, HashSet<int>>> DictionaryInt32HashSetInt32 => _DictionaryInt32HashSetInt32 ?? (_DictionaryInt32HashSetInt32 = (JsonTypeInfo<Dictionary<int, HashSet<int>>>)Options.GetTypeInfo(typeof(Dictionary<int, HashSet<int>>)));

	public JsonTypeInfo<Dictionary<int, List<int>>> DictionaryInt32ListInt32 => _DictionaryInt32ListInt32 ?? (_DictionaryInt32ListInt32 = (JsonTypeInfo<Dictionary<int, List<int>>>)Options.GetTypeInfo(typeof(Dictionary<int, List<int>>)));

	public JsonTypeInfo<Dictionary<int, int[]>> DictionaryInt32Int32Array => _DictionaryInt32Int32Array ?? (_DictionaryInt32Int32Array = (JsonTypeInfo<Dictionary<int, int[]>>)Options.GetTypeInfo(typeof(Dictionary<int, int[]>)));

	public JsonTypeInfo<Dictionary<int, int>> DictionaryInt32Int32 => _DictionaryInt32Int32 ?? (_DictionaryInt32Int32 = (JsonTypeInfo<Dictionary<int, int>>)Options.GetTypeInfo(typeof(Dictionary<int, int>)));

	public JsonTypeInfo<Dictionary<int, long>> DictionaryInt32Int64 => _DictionaryInt32Int64 ?? (_DictionaryInt32Int64 = (JsonTypeInfo<Dictionary<int, long>>)Options.GetTypeInfo(typeof(Dictionary<int, long>)));

	public JsonTypeInfo<Dictionary<int, string>> DictionaryInt32String => _DictionaryInt32String ?? (_DictionaryInt32String = (JsonTypeInfo<Dictionary<int, string>>)Options.GetTypeInfo(typeof(Dictionary<int, string>)));

	public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean => _DictionaryStringBoolean ?? (_DictionaryStringBoolean = (JsonTypeInfo<Dictionary<string, bool>>)Options.GetTypeInfo(typeof(Dictionary<string, bool>)));

	public JsonTypeInfo<Dictionary<string, FilterStorageData>> DictionaryStringFilterStorageData => _DictionaryStringFilterStorageData ?? (_DictionaryStringFilterStorageData = (JsonTypeInfo<Dictionary<string, FilterStorageData>>)Options.GetTypeInfo(typeof(Dictionary<string, FilterStorageData>)));

	public JsonTypeInfo<Dictionary<string, GamepadTypeUsage>> DictionaryStringGamepadTypeUsage => _DictionaryStringGamepadTypeUsage ?? (_DictionaryStringGamepadTypeUsage = (JsonTypeInfo<Dictionary<string, GamepadTypeUsage>>)Options.GetTypeInfo(typeof(Dictionary<string, GamepadTypeUsage>)));

	public JsonTypeInfo<Dictionary<string, LocalPlayerIpLevelData[]>> DictionaryStringLocalPlayerIpLevelDataArray => _DictionaryStringLocalPlayerIpLevelDataArray ?? (_DictionaryStringLocalPlayerIpLevelDataArray = (JsonTypeInfo<Dictionary<string, LocalPlayerIpLevelData[]>>)Options.GetTypeInfo(typeof(Dictionary<string, LocalPlayerIpLevelData[]>)));

	public JsonTypeInfo<Dictionary<string, MarqueeStorageData>> DictionaryStringMarqueeStorageData => _DictionaryStringMarqueeStorageData ?? (_DictionaryStringMarqueeStorageData = (JsonTypeInfo<Dictionary<string, MarqueeStorageData>>)Options.GetTypeInfo(typeof(Dictionary<string, MarqueeStorageData>)));

	public JsonTypeInfo<Dictionary<string, RegionAndIpSt>> DictionaryStringRegionAndIpSt => _DictionaryStringRegionAndIpSt ?? (_DictionaryStringRegionAndIpSt = (JsonTypeInfo<Dictionary<string, RegionAndIpSt>>)Options.GetTypeInfo(typeof(Dictionary<string, RegionAndIpSt>)));

	public JsonTypeInfo<Dictionary<string, SortStorageData>> DictionaryStringSortStorageData => _DictionaryStringSortStorageData ?? (_DictionaryStringSortStorageData = (JsonTypeInfo<Dictionary<string, SortStorageData>>)Options.GetTypeInfo(typeof(Dictionary<string, SortStorageData>)));

	public JsonTypeInfo<Dictionary<string, IList<IList<string>>>> DictionaryStringIListIListString => _DictionaryStringIListIListString ?? (_DictionaryStringIListIListString = (JsonTypeInfo<Dictionary<string, IList<IList<string>>>>)Options.GetTypeInfo(typeof(Dictionary<string, IList<IList<string>>>)));

	public JsonTypeInfo<Dictionary<string, List<ActivityCacheData>>> DictionaryStringListActivityCacheData => _DictionaryStringListActivityCacheData ?? (_DictionaryStringListActivityCacheData = (JsonTypeInfo<Dictionary<string, List<ActivityCacheData>>>)Options.GetTypeInfo(typeof(Dictionary<string, List<ActivityCacheData>>)));

	public JsonTypeInfo<Dictionary<string, int>> DictionaryStringInt32 => _DictionaryStringInt32 ?? (_DictionaryStringInt32 = (JsonTypeInfo<Dictionary<string, int>>)Options.GetTypeInfo(typeof(Dictionary<string, int>)));

	public JsonTypeInfo<HashSet<EMapNoteId>> HashSetEMapNoteId => _HashSetEMapNoteId ?? (_HashSetEMapNoteId = (JsonTypeInfo<HashSet<EMapNoteId>>)Options.GetTypeInfo(typeof(HashSet<EMapNoteId>)));

	public JsonTypeInfo<HashSet<int>> HashSetInt32 => _HashSetInt32 ?? (_HashSetInt32 = (JsonTypeInfo<HashSet<int>>)Options.GetTypeInfo(typeof(HashSet<int>)));

	public JsonTypeInfo<IList<IList<string>>> IListIListString => _IListIListString ?? (_IListIListString = (JsonTypeInfo<IList<IList<string>>>)Options.GetTypeInfo(typeof(IList<IList<string>>)));

	public JsonTypeInfo<IList<string>> IListString => _IListString ?? (_IListString = (JsonTypeInfo<IList<string>>)Options.GetTypeInfo(typeof(IList<string>)));

	public JsonTypeInfo<List<ActivityCacheData>> ListActivityCacheData => _ListActivityCacheData ?? (_ListActivityCacheData = (JsonTypeInfo<List<ActivityCacheData>>)Options.GetTypeInfo(typeof(List<ActivityCacheData>)));

	public JsonTypeInfo<List<EPlayPointState>> ListEPlayPointState => _ListEPlayPointState ?? (_ListEPlayPointState = (JsonTypeInfo<List<EPlayPointState>>)Options.GetTypeInfo(typeof(List<EPlayPointState>)));

	public JsonTypeInfo<List<int>> ListInt32 => _ListInt32 ?? (_ListInt32 = (JsonTypeInfo<List<int>>)Options.GetTypeInfo(typeof(List<int>)));

	public JsonTypeInfo<List<string>> ListString => _ListString ?? (_ListString = (JsonTypeInfo<List<string>>)Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public JsonTypeInfo<int[]> Int32Array => _Int32Array ?? (_Int32Array = (JsonTypeInfo<int[]>)Options.GetTypeInfo(typeof(int[])));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<object> Object => _Object ?? (_Object = (JsonTypeInfo<object>)Options.GetTypeInfo(typeof(object)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<string[]> StringArray => _StringArray ?? (_StringArray = (JsonTypeInfo<string[]>)Options.GetTypeInfo(typeof(string[])));

	public static LocalStorageJsonSourceGenContext Default { get; } = new LocalStorageJsonSourceGenContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double?> Create_NullableDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<double>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double[]> Create_DoubleArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<double[]> collectionInfo = new JsonCollectionInfoValues<double[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(options, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float?> Create_NullableSingle(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<float>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float[]> Create_SingleArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<float[]> collectionInfo = new JsonCollectionInfoValues<float[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<AbyssDangoOwnerData> Create_AbyssDangoOwnerData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AbyssDangoOwnerData> jsonTypeInfo))
		{
			JsonObjectInfoValues<AbyssDangoOwnerData> objectInfo = new JsonObjectInfoValues<AbyssDangoOwnerData>
			{
				ObjectCreator = () => new AbyssDangoOwnerData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AbyssDangoOwnerDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AbyssDangoOwnerDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AbyssDangoOwnerData),
			Converter = null,
			Getter = (object obj) => ((AbyssDangoOwnerData)obj).PlayerId,
			Setter = (object obj, int value) =>
			{
				((AbyssDangoOwnerData)obj).PlayerId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlayerId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetField("PlayerId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AbyssDangoOwnerData),
			Converter = null,
			Getter = (object obj) => ((AbyssDangoOwnerData)obj).RoleCfgId,
			Setter = (object obj, int value) =>
			{
				((AbyssDangoOwnerData)obj).RoleCfgId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RoleCfgId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetField("RoleCfgId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AbyssDangoOwnerData),
			Converter = null,
			Getter = (object obj) => ((AbyssDangoOwnerData)obj).DangoId,
			Setter = (object obj, int value) =>
			{
				((AbyssDangoOwnerData)obj).DangoId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DangoId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetField("DangoId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AbyssDangoOwnerData),
			Converter = null,
			Getter = (object obj) => ((AbyssDangoOwnerData)obj).DangoLevel,
			Setter = (object obj, int value) =>
			{
				((AbyssDangoOwnerData)obj).DangoLevel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DangoLevel",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetField("DangoLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int[]> propertyInfo5 = new JsonPropertyInfoValues<int[]>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AbyssDangoOwnerData),
			Converter = null,
			Getter = (object obj) => ((AbyssDangoOwnerData)obj).DangoEquipIds,
			Setter = (object obj, int[]? value) =>
			{
				((AbyssDangoOwnerData)obj).DangoEquipIds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DangoEquipIds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AbyssDangoOwnerData).GetField("DangoEquipIds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ActivityCacheData> Create_ActivityCacheData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ActivityCacheData> jsonTypeInfo))
		{
			JsonObjectInfoValues<ActivityCacheData> objectInfo = new JsonObjectInfoValues<ActivityCacheData>
			{
				ObjectCreator = () => new ActivityCacheData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ActivityCacheDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ActivityCacheData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ActivityCacheDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ActivityCacheData),
			Converter = null,
			Getter = (object obj) => ((ActivityCacheData)obj).Key,
			Setter = (object obj, int value) =>
			{
				((ActivityCacheData)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ActivityCacheData).GetField("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ActivityCacheData),
			Converter = null,
			Getter = (object obj) => ((ActivityCacheData)obj).Value,
			Setter = (object obj, int value) =>
			{
				((ActivityCacheData)obj).Value = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ActivityCacheData).GetField("Value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<ChronicleRecentQuestRecord> Create_ChronicleRecentQuestRecord(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ChronicleRecentQuestRecord> jsonTypeInfo))
		{
			JsonObjectInfoValues<ChronicleRecentQuestRecord> objectInfo = new JsonObjectInfoValues<ChronicleRecentQuestRecord>
			{
				ObjectCreator = () => new ChronicleRecentQuestRecord(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ChronicleRecentQuestRecordPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(ChronicleRecentQuestRecord).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ChronicleRecentQuestRecordPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ChronicleRecentQuestRecord),
			Converter = null,
			Getter = (object obj) => ((ChronicleRecentQuestRecord)obj).GroupId,
			Setter = (object obj, int value) =>
			{
				((ChronicleRecentQuestRecord)obj).GroupId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GroupId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ChronicleRecentQuestRecord).GetProperty("GroupId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ChronicleRecentQuestRecord),
			Converter = null,
			Getter = (object obj) => ((ChronicleRecentQuestRecord)obj).ProgressTime,
			Setter = (object obj, long value) =>
			{
				((ChronicleRecentQuestRecord)obj).ProgressTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ProgressTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(ChronicleRecentQuestRecord).GetProperty("ProgressTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<AreaExplorePlayState> Create_AreaExplorePlayState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<AreaExplorePlayState> jsonTypeInfo))
		{
			JsonObjectInfoValues<AreaExplorePlayState> objectInfo = new JsonObjectInfoValues<AreaExplorePlayState>
			{
				ObjectCreator = () => new AreaExplorePlayState(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => AreaExplorePlayStatePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(AreaExplorePlayState).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] AreaExplorePlayStatePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<EExploreType> propertyInfo = new JsonPropertyInfoValues<EExploreType>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AreaExplorePlayState),
			Converter = null,
			Getter = (object obj) => ((AreaExplorePlayState)obj).ExploreType,
			Setter = (object obj, EExploreType value) =>
			{
				((AreaExplorePlayState)obj).ExploreType = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExploreType",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AreaExplorePlayState).GetProperty("ExploreType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(EExploreType), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<List<EPlayPointState>> propertyInfo2 = new JsonPropertyInfoValues<List<EPlayPointState>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(AreaExplorePlayState),
			Converter = null,
			Getter = (object obj) => ((AreaExplorePlayState)obj).PlayPointStateList,
			Setter = (object obj, List<EPlayPointState>? value) =>
			{
				((AreaExplorePlayState)obj).PlayPointStateList = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PlayPointStateList",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(AreaExplorePlayState).GetProperty("PlayPointStateList", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<EPlayPointState>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<ESolarSchoolLocalRecordType> Create_ESolarSchoolLocalRecordType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ESolarSchoolLocalRecordType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ESolarSchoolLocalRecordType>(options, JsonMetadataServices.GetEnumConverter<ESolarSchoolLocalRecordType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<SolarSchoolActivityLocalData> Create_SolarSchoolActivityLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SolarSchoolActivityLocalData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SolarSchoolActivityLocalData> objectInfo = new JsonObjectInfoValues<SolarSchoolActivityLocalData>
			{
				ObjectCreator = () => new SolarSchoolActivityLocalData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SolarSchoolActivityLocalDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SolarSchoolActivityLocalData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SolarSchoolActivityLocalDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<Dictionary<int, SolarSchoolSlotLocalData>> propertyInfo = new JsonPropertyInfoValues<Dictionary<int, SolarSchoolSlotLocalData>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolActivityLocalData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolActivityLocalData)obj).Slots,
			Setter = (object obj, Dictionary<int, SolarSchoolSlotLocalData>? value) =>
			{
				((SolarSchoolActivityLocalData)obj).Slots = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slots",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolActivityLocalData).GetProperty("Slots", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<int, SolarSchoolSlotLocalData>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<SolarSchoolLocalStorageData> Create_SolarSchoolLocalStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SolarSchoolLocalStorageData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SolarSchoolLocalStorageData> objectInfo = new JsonObjectInfoValues<SolarSchoolLocalStorageData>
			{
				ObjectCreator = () => new SolarSchoolLocalStorageData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SolarSchoolLocalStorageDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SolarSchoolLocalStorageData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SolarSchoolLocalStorageDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<Dictionary<int, SolarSchoolActivityLocalData>> propertyInfo = new JsonPropertyInfoValues<Dictionary<int, SolarSchoolActivityLocalData>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolLocalStorageData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolLocalStorageData)obj).Activities,
			Setter = (object obj, Dictionary<int, SolarSchoolActivityLocalData>? value) =>
			{
				((SolarSchoolLocalStorageData)obj).Activities = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Activities",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolLocalStorageData).GetProperty("Activities", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<int, SolarSchoolActivityLocalData>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<int, SolarSchoolRedDotLocalData>> propertyInfo2 = new JsonPropertyInfoValues<Dictionary<int, SolarSchoolRedDotLocalData>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolLocalStorageData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolLocalStorageData)obj).RedDots,
			Setter = (object obj, Dictionary<int, SolarSchoolRedDotLocalData>? value) =>
			{
				((SolarSchoolLocalStorageData)obj).RedDots = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RedDots",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolLocalStorageData).GetProperty("RedDots", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<int, SolarSchoolRedDotLocalData>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<SolarSchoolRedDotLocalData> Create_SolarSchoolRedDotLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SolarSchoolRedDotLocalData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SolarSchoolRedDotLocalData> objectInfo = new JsonObjectInfoValues<SolarSchoolRedDotLocalData>
			{
				ObjectCreator = () => new SolarSchoolRedDotLocalData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SolarSchoolRedDotLocalDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SolarSchoolRedDotLocalData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SolarSchoolRedDotLocalDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolRedDotLocalData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolRedDotLocalData)obj).GoEntranceRedDotConsumed,
			Setter = (object obj, bool value) =>
			{
				((SolarSchoolRedDotLocalData)obj).GoEntranceRedDotConsumed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GoEntranceRedDotConsumed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolRedDotLocalData).GetProperty("GoEntranceRedDotConsumed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<HashSet<int>> propertyInfo2 = new JsonPropertyInfoValues<HashSet<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolRedDotLocalData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolRedDotLocalData)obj).ViewedGalleryIds,
			Setter = (object obj, HashSet<int>? value) =>
			{
				((SolarSchoolRedDotLocalData)obj).ViewedGalleryIds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewedGalleryIds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolRedDotLocalData).GetProperty("ViewedGalleryIds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(HashSet<int>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<HashSet<int>> propertyInfo3 = new JsonPropertyInfoValues<HashSet<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolRedDotLocalData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolRedDotLocalData)obj).TabAckedGalleryIds,
			Setter = (object obj, HashSet<int>? value) =>
			{
				((SolarSchoolRedDotLocalData)obj).TabAckedGalleryIds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TabAckedGalleryIds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolRedDotLocalData).GetProperty("TabAckedGalleryIds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(HashSet<int>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<SolarSchoolSlotLocalData> Create_SolarSchoolSlotLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SolarSchoolSlotLocalData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SolarSchoolSlotLocalData> objectInfo = new JsonObjectInfoValues<SolarSchoolSlotLocalData>
			{
				ObjectCreator = () => new SolarSchoolSlotLocalData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SolarSchoolSlotLocalDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SolarSchoolSlotLocalData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SolarSchoolSlotLocalDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>> propertyInfo = new JsonPropertyInfoValues<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SolarSchoolSlotLocalData),
			Converter = null,
			Getter = (object obj) => ((SolarSchoolSlotLocalData)obj).Records,
			Setter = (object obj, Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>? value) =>
			{
				((SolarSchoolSlotLocalData)obj).Records = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Records",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SolarSchoolSlotLocalData).GetProperty("Records", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<EMapNoteId> Create_EMapNoteId(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EMapNoteId> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EMapNoteId>(options, JsonMetadataServices.GetEnumConverter<EMapNoteId>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EExploreType> Create_EExploreType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EExploreType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EExploreType>(options, JsonMetadataServices.GetEnumConverter<EExploreType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EFunction> Create_EFunction(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EFunction> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EFunction>(options, JsonMetadataServices.GetEnumConverter<EFunction>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EMotorMusicPlayMode> Create_EMotorMusicPlayMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EMotorMusicPlayMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EMotorMusicPlayMode>(options, JsonMetadataServices.GetEnumConverter<EMotorMusicPlayMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EPlayPointState> Create_EPlayPointState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EPlayPointState> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EPlayPointState>(options, JsonMetadataServices.GetEnumConverter<EPlayPointState>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ERouletteType> Create_ERouletteType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ERouletteType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ERouletteType>(options, JsonMetadataServices.GetEnumConverter<ERouletteType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ERouletteType?> Create_NullableERouletteType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ERouletteType?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<ERouletteType>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ERouletteType?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpIdentify> Create_EVisionLevelUpIdentify(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpIdentify> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpIdentify>(options, JsonMetadataServices.GetEnumConverter<EVisionLevelUpIdentify>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpIdentify?> Create_NullableEVisionLevelUpIdentify(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpIdentify?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<EVisionLevelUpIdentify>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpIdentify?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpMaterialPutInMode> Create_EVisionLevelUpMaterialPutInMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpMaterialPutInMode> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpMaterialPutInMode>(options, JsonMetadataServices.GetEnumConverter<EVisionLevelUpMaterialPutInMode>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpMaterialPutInMode?> Create_NullableEVisionLevelUpMaterialPutInMode(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpMaterialPutInMode?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<EVisionLevelUpMaterialPutInMode>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpMaterialPutInMode?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpMaterialUseType> Create_EVisionLevelUpMaterialUseType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpMaterialUseType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpMaterialUseType>(options, JsonMetadataServices.GetEnumConverter<EVisionLevelUpMaterialUseType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<EVisionLevelUpMaterialUseType?> Create_NullableEVisionLevelUpMaterialUseType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<EVisionLevelUpMaterialUseType?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<EVisionLevelUpMaterialUseType>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<EVisionLevelUpMaterialUseType?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<FilterDefine.EFilterType> Create_EFilterType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<FilterDefine.EFilterType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<FilterDefine.EFilterType>(options, JsonMetadataServices.GetEnumConverter<FilterDefine.EFilterType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<FilterStorageData> Create_FilterStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<FilterStorageData> jsonTypeInfo))
		{
			JsonObjectInfoValues<FilterStorageData> objectInfo = new JsonObjectInfoValues<FilterStorageData>
			{
				ObjectCreator = () => new FilterStorageData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => FilterStorageDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(FilterStorageData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] FilterStorageDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(FilterStorageData),
			Converter = null,
			Getter = (object obj) => ((FilterStorageData)obj).ConfigId,
			Setter = (object obj, int value) =>
			{
				((FilterStorageData)obj).ConfigId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ConfigId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(FilterStorageData).GetProperty("ConfigId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<Dictionary<FilterDefine.EFilterType, List<int>>> propertyInfo2 = new JsonPropertyInfoValues<Dictionary<FilterDefine.EFilterType, List<int>>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(FilterStorageData),
			Converter = null,
			Getter = (object obj) => ((FilterStorageData)obj).SelectRuleMap,
			Setter = (object obj, Dictionary<FilterDefine.EFilterType, List<int>>? value) =>
			{
				((FilterStorageData)obj).SelectRuleMap = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SelectRuleMap",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(FilterStorageData).GetProperty("SelectRuleMap", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<FilterDefine.EFilterType, List<int>>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<GamepadTypeUsage> Create_GamepadTypeUsage(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GamepadTypeUsage> jsonTypeInfo))
		{
			JsonObjectInfoValues<GamepadTypeUsage> objectInfo = new JsonObjectInfoValues<GamepadTypeUsage>
			{
				ObjectCreator = () => new GamepadTypeUsage(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GamepadTypeUsagePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GamepadTypeUsage).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GamepadTypeUsagePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GamepadTypeUsage),
			Converter = null,
			Getter = (object obj) => ((GamepadTypeUsage)obj).Count,
			Setter = (object obj, int value) =>
			{
				((GamepadTypeUsage)obj).Count = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GamepadTypeUsage).GetField("Count", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GamepadTypeUsage),
			Converter = null,
			Getter = (object obj) => ((GamepadTypeUsage)obj).Time,
			Setter = (object obj, double value) =>
			{
				((GamepadTypeUsage)obj).Time = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GamepadTypeUsage).GetField("Time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<GameQualityData> Create_GameQualityData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<GameQualityData> jsonTypeInfo))
		{
			JsonObjectInfoValues<GameQualityData> objectInfo = new JsonObjectInfoValues<GameQualityData>
			{
				ObjectCreator = () => new GameQualityData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => GameQualityDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(GameQualityData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] GameQualityDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[52];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyQualityLevel,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyQualityLevel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyQualityLevel",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyQualityLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyCustomFrameRate,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyCustomFrameRate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyCustomFrameRate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyCustomFrameRate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int?> propertyInfo3 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNewShadowQuality,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNewShadowQuality = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNewShadowQuality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNewShadowQuality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int?> propertyInfo4 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNiagaraQuality,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNiagaraQuality = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNiagaraQuality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNiagaraQuality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int?> propertyInfo5 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyImageDetail,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyImageDetail = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyImageDetail",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyImageDetail", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int?> propertyInfo6 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyAntiAliasing,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyAntiAliasing = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyAntiAliasing",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyAntiAliasing", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int?> propertyInfo7 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeySceneAo,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeySceneAo = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeySceneAo",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeySceneAo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int?> propertyInfo8 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyVolumeFog,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyVolumeFog = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyVolumeFog",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyVolumeFog", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyVolumeLight,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyVolumeLight = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyVolumeLight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyVolumeLight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int?> propertyInfo10 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyMotionBlur,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyMotionBlur = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyMotionBlur",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyMotionBlur", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<int?> propertyInfo11 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyStreamLevel,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyStreamLevel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyStreamLevel",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyStreamLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int?> propertyInfo12 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyPcVsync,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyPcVsync = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyPcVsync",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyPcVsync", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int?> propertyInfo13 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyMobileResolution,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyMobileResolution = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyMobileResolution",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyMobileResolution", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int?> propertyInfo14 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeySuperResolution,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeySuperResolution = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeySuperResolution",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeySuperResolution", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int?> propertyInfo15 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyPcResolutionWidth,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyPcResolutionWidth = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyPcResolutionWidth",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyPcResolutionWidth", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int?> propertyInfo16 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyPcResolutionHeight,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyPcResolutionHeight = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyPcResolutionHeight",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyPcResolutionHeight", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int?> propertyInfo17 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyBrightness,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyBrightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyBrightness",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyBrightness", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int?> propertyInfo18 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyPcWindowMode,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyPcWindowMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyPcWindowMode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyPcWindowMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<int?> propertyInfo19 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNvidiaSuperSamplingEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNvidiaSuperSamplingEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNvidiaSuperSamplingEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNvidiaSuperSamplingEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<int?> propertyInfo20 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNvidiaSuperSamplingFrameGenerate,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNvidiaSuperSamplingFrameGenerate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNvidiaSuperSamplingFrameGenerate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNvidiaSuperSamplingFrameGenerate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<int?> propertyInfo21 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNvidiaSuperSamplingMode,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNvidiaSuperSamplingMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNvidiaSuperSamplingMode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNvidiaSuperSamplingMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<int?> propertyInfo22 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNvidiaSuperSamplingSharpness,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNvidiaSuperSamplingSharpness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNvidiaSuperSamplingSharpness",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNvidiaSuperSamplingSharpness", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<int?> propertyInfo23 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNvidiaReflex,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNvidiaReflex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNvidiaReflex",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNvidiaReflex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<int?> propertyInfo24 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyFsrEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyFsrEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyFsrEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyFsrEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<int?> propertyInfo25 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyXessEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyXessEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyXessEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyXessEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<int?> propertyInfo26 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyXessQuality,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyXessQuality = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyXessQuality",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyXessQuality", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<int?> propertyInfo27 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyMetalFxEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyMetalFxEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyMetalFxEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyMetalFxEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<int?> propertyInfo28 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyIrxEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyIrxEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyIrxEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyIrxEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<int?> propertyInfo29 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyBloomEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyBloomEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyBloomEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyBloomEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<int?> propertyInfo30 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).KeyNpcDensity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).KeyNpcDensity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "KeyNpcDensity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("KeyNpcDensity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<int?> propertyInfo31 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).HorizontalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).HorizontalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HorizontalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("HorizontalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<int?> propertyInfo32 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).VerticalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).VerticalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VerticalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("VerticalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<int?> propertyInfo33 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).AimHorizontalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).AimHorizontalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AimHorizontalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("AimHorizontalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		JsonPropertyInfoValues<int?> propertyInfo34 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).AimVerticalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).AimVerticalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AimVerticalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("AimVerticalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo34);
		JsonPropertyInfoValues<int?> propertyInfo35 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).CameraShakeStrength,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).CameraShakeStrength = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameraShakeStrength",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("CameraShakeStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo35);
		JsonPropertyInfoValues<int?> propertyInfo36 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).MobileHorizontalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).MobileHorizontalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MobileHorizontalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("MobileHorizontalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo36);
		JsonPropertyInfoValues<int?> propertyInfo37 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).MobileVerticalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).MobileVerticalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MobileVerticalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("MobileVerticalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo37);
		JsonPropertyInfoValues<int?> propertyInfo38 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).MobileAimHorizontalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).MobileAimHorizontalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MobileAimHorizontalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("MobileAimHorizontalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo38);
		JsonPropertyInfoValues<int?> propertyInfo39 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).MobileAimVerticalViewSensitivity,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).MobileAimVerticalViewSensitivity = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MobileAimVerticalViewSensitivity",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("MobileAimVerticalViewSensitivity", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo39);
		JsonPropertyInfoValues<int?> propertyInfo40 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).CommonSpringArmLength,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).CommonSpringArmLength = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CommonSpringArmLength",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("CommonSpringArmLength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo40);
		JsonPropertyInfoValues<int?> propertyInfo41 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).FightSpringArmLength,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).FightSpringArmLength = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FightSpringArmLength",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("FightSpringArmLength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo41);
		JsonPropertyInfoValues<int?> propertyInfo42 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).IsResetFocusEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).IsResetFocusEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsResetFocusEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("IsResetFocusEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo42);
		JsonPropertyInfoValues<int?> propertyInfo43 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).IsSidestepCameraEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).IsSidestepCameraEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsSidestepCameraEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("IsSidestepCameraEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo43);
		JsonPropertyInfoValues<int?> propertyInfo44 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).IsSoftLockCameraEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).IsSoftLockCameraEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsSoftLockCameraEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("IsSoftLockCameraEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo44);
		JsonPropertyInfoValues<int?> propertyInfo45 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).JoystickShakeStrength,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).JoystickShakeStrength = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JoystickShakeStrength",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("JoystickShakeStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo45);
		JsonPropertyInfoValues<int?> propertyInfo46 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).JoystickShakeType,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).JoystickShakeType = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JoystickShakeType",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("JoystickShakeType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo46);
		JsonPropertyInfoValues<float?> propertyInfo47 = new JsonPropertyInfoValues<float?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).WalkOrRunRate,
			Setter = (object obj, float? value) =>
			{
				((GameQualityData)obj).WalkOrRunRate = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WalkOrRunRate",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("WalkOrRunRate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo47);
		JsonPropertyInfoValues<int?> propertyInfo48 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).JoystickMode,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).JoystickMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "JoystickMode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("JoystickMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo48);
		JsonPropertyInfoValues<int?> propertyInfo49 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).IsAutoSwitchSkillButtonMode,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).IsAutoSwitchSkillButtonMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsAutoSwitchSkillButtonMode",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("IsAutoSwitchSkillButtonMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo49);
		JsonPropertyInfoValues<int?> propertyInfo50 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).AimAssistEnable,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).AimAssistEnable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AimAssistEnable",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("AimAssistEnable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo50);
		JsonPropertyInfoValues<int?> propertyInfo51 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).HorizontalViewRevert,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).HorizontalViewRevert = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HorizontalViewRevert",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("HorizontalViewRevert", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo51);
		JsonPropertyInfoValues<int?> propertyInfo52 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(GameQualityData),
			Converter = null,
			Getter = (object obj) => ((GameQualityData)obj).VerticalViewRevert,
			Setter = (object obj, int? value) =>
			{
				((GameQualityData)obj).VerticalViewRevert = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "VerticalViewRevert",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(GameQualityData).GetField("VerticalViewRevert", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo52);
		return array;
	}

	private JsonTypeInfo<IRacingBetsSettlementMainViewRecord> Create_IRacingBetsSettlementMainViewRecord(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IRacingBetsSettlementMainViewRecord> jsonTypeInfo))
		{
			JsonObjectInfoValues<IRacingBetsSettlementMainViewRecord> objectInfo = new JsonObjectInfoValues<IRacingBetsSettlementMainViewRecord>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IRacingBetsSettlementMainViewRecordPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IRacingBetsSettlementMainViewRecordPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = true,
			DeclaringType = typeof(IRacingBetsSettlementMainViewRecord),
			Converter = null,
			Getter = (object obj) => ((IRacingBetsSettlementMainViewRecord)obj).SeasonId,
			Setter = (object obj, int value) =>
			{
				((IRacingBetsSettlementMainViewRecord)obj).SeasonId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SeasonId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRacingBetsSettlementMainViewRecord).GetProperty("SeasonId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<List<int>> propertyInfo2 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = true,
			DeclaringType = typeof(IRacingBetsSettlementMainViewRecord),
			Converter = null,
			Getter = (object obj) => ((IRacingBetsSettlementMainViewRecord)obj).ViewedLegMatchIds,
			Setter = (object obj, List<int>? value) =>
			{
				((IRacingBetsSettlementMainViewRecord)obj).ViewedLegMatchIds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ViewedLegMatchIds",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(IRacingBetsSettlementMainViewRecord).GetProperty("ViewedLegMatchIds", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<int>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<LocalFriendApplication> Create_LocalFriendApplication(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LocalFriendApplication> jsonTypeInfo))
		{
			JsonObjectInfoValues<LocalFriendApplication> objectInfo = new JsonObjectInfoValues<LocalFriendApplication>
			{
				ObjectCreator = () => new LocalFriendApplication(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LocalFriendApplicationPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LocalFriendApplication).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LocalFriendApplicationPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LocalFriendApplication),
			Converter = null,
			Getter = (object obj) => ((LocalFriendApplication)obj).Fresh,
			Setter = (object obj, bool value) =>
			{
				((LocalFriendApplication)obj).Fresh = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fresh",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LocalFriendApplication).GetField("Fresh", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LocalFriendApplication),
			Converter = null,
			Getter = (object obj) => ((LocalFriendApplication)obj).CreatedTime,
			Setter = (object obj, long value) =>
			{
				((LocalFriendApplication)obj).CreatedTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CreatedTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LocalFriendApplication).GetField("CreatedTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<LocalPlayerIpLevelData> Create_LocalPlayerIpLevelData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LocalPlayerIpLevelData> jsonTypeInfo))
		{
			JsonObjectInfoValues<LocalPlayerIpLevelData> objectInfo = new JsonObjectInfoValues<LocalPlayerIpLevelData>
			{
				ObjectCreator = () => new LocalPlayerIpLevelData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => LocalPlayerIpLevelDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(LocalPlayerIpLevelData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] LocalPlayerIpLevelDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LocalPlayerIpLevelData),
			Converter = null,
			Getter = (object obj) => ((LocalPlayerIpLevelData)obj).Region,
			Setter = (object obj, string? value) =>
			{
				((LocalPlayerIpLevelData)obj).Region = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Region",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LocalPlayerIpLevelData).GetField("Region", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LocalPlayerIpLevelData),
			Converter = null,
			Getter = (object obj) => ((LocalPlayerIpLevelData)obj).Level,
			Setter = (object obj, int value) =>
			{
				((LocalPlayerIpLevelData)obj).Level = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Level",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(LocalPlayerIpLevelData).GetField("Level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<LocalPlayerIpLevelData[]> Create_LocalPlayerIpLevelDataArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LocalPlayerIpLevelData[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<LocalPlayerIpLevelData[]> collectionInfo = new JsonCollectionInfoValues<LocalPlayerIpLevelData[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<MarqueeStorageData> Create_MarqueeStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<MarqueeStorageData> jsonTypeInfo))
		{
			JsonObjectInfoValues<MarqueeStorageData> objectInfo = new JsonObjectInfoValues<MarqueeStorageData>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new MarqueeStorageData((double)args[0]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => MarqueeStorageDataPropInit(options),
				ConstructorParameterMetadataInitializer = MarqueeStorageDataCtorParamInit,
				ConstructorAttributeProviderFactory = () => typeof(MarqueeStorageData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(double) }, null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MarqueeStorageDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MarqueeStorageData),
			Converter = null,
			Getter = (object obj) => ((MarqueeStorageData)obj).ScrollingTime,
			Setter = (object obj, int value) =>
			{
				((MarqueeStorageData)obj).ScrollingTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ScrollingTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MarqueeStorageData).GetField("ScrollingTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(MarqueeStorageData),
			Converter = null,
			Getter = (object obj) => ((MarqueeStorageData)obj).EndTime,
			Setter = (object obj, double value) =>
			{
				((MarqueeStorageData)obj).EndTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EndTime",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(MarqueeStorageData).GetField("EndTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private static JsonParameterInfoValues[] MarqueeStorageDataCtorParamInit()
	{
		return new JsonParameterInfoValues[1]
		{
			new JsonParameterInfoValues
			{
				Name = "endTime",
				ParameterType = typeof(double),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null,
				IsNullable = false
			}
		};
	}

	private JsonTypeInfo<QuestReviewRecallLocalState> Create_QuestReviewRecallLocalState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<QuestReviewRecallLocalState> jsonTypeInfo))
		{
			JsonObjectInfoValues<QuestReviewRecallLocalState> objectInfo = new JsonObjectInfoValues<QuestReviewRecallLocalState>
			{
				ObjectCreator = () => new QuestReviewRecallLocalState(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => QuestReviewRecallLocalStatePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] QuestReviewRecallLocalStatePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<Dictionary<int, bool>> propertyInfo = new JsonPropertyInfoValues<Dictionary<int, bool>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).NodeRedDot,
			Setter = (object obj, Dictionary<int, bool>? value) =>
			{
				((QuestReviewRecallLocalState)obj).NodeRedDot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NodeRedDot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("NodeRedDot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<int, bool>> propertyInfo2 = new JsonPropertyInfoValues<Dictionary<int, bool>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).NodeUnlockAnim,
			Setter = (object obj, Dictionary<int, bool>? value) =>
			{
				((QuestReviewRecallLocalState)obj).NodeUnlockAnim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NodeUnlockAnim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("NodeUnlockAnim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<int, bool>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<int, bool>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).LineUnlockAnim,
			Setter = (object obj, Dictionary<int, bool>? value) =>
			{
				((QuestReviewRecallLocalState)obj).LineUnlockAnim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LineUnlockAnim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("LineUnlockAnim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		array[2].IsGetNullable = false;
		array[2].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<int, bool>> propertyInfo4 = new JsonPropertyInfoValues<Dictionary<int, bool>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).LineDestroyAnim,
			Setter = (object obj, Dictionary<int, bool>? value) =>
			{
				((QuestReviewRecallLocalState)obj).LineDestroyAnim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LineDestroyAnim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("LineDestroyAnim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		array[3].IsGetNullable = false;
		array[3].IsSetNullable = false;
		JsonPropertyInfoValues<Dictionary<int, bool>> propertyInfo5 = new JsonPropertyInfoValues<Dictionary<int, bool>>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).TabUnlockAnim,
			Setter = (object obj, Dictionary<int, bool>? value) =>
			{
				((QuestReviewRecallLocalState)obj).TabUnlockAnim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TabUnlockAnim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("TabUnlockAnim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		array[4].IsGetNullable = false;
		array[4].IsSetNullable = false;
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).MainViewEntryAnim,
			Setter = (object obj, bool value) =>
			{
				((QuestReviewRecallLocalState)obj).MainViewEntryAnim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MainViewEntryAnim",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("MainViewEntryAnim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).HasFused,
			Setter = (object obj, bool value) =>
			{
				((QuestReviewRecallLocalState)obj).HasFused = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasFused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("HasFused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(QuestReviewRecallLocalState),
			Converter = null,
			Getter = (object obj) => ((QuestReviewRecallLocalState)obj).NewLineHasFused,
			Setter = (object obj, bool value) =>
			{
				((QuestReviewRecallLocalState)obj).NewLineHasFused = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NewLineHasFused",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(QuestReviewRecallLocalState).GetField("NewLineHasFused", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private JsonTypeInfo<RacingBetsRedDotState> Create_RacingBetsRedDotState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RacingBetsRedDotState> jsonTypeInfo))
		{
			JsonObjectInfoValues<RacingBetsRedDotState> objectInfo = new JsonObjectInfoValues<RacingBetsRedDotState>
			{
				ObjectCreator = () => new RacingBetsRedDotState(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RacingBetsRedDotStatePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RacingBetsRedDotState).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RacingBetsRedDotStatePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacingBetsRedDotState),
			Converter = null,
			Getter = (object obj) => ((RacingBetsRedDotState)obj).HasViewed,
			Setter = (object obj, bool value) =>
			{
				((RacingBetsRedDotState)obj).HasViewed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HasViewed",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacingBetsRedDotState).GetProperty("HasViewed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RacingBetsRedDotState),
			Converter = null,
			Getter = (object obj) => ((RacingBetsRedDotState)obj).LastViewedData,
			Setter = (object obj, long value) =>
			{
				((RacingBetsRedDotState)obj).LastViewedData = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastViewedData",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RacingBetsRedDotState).GetProperty("LastViewedData", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private JsonTypeInfo<RegionAndIpSt> Create_RegionAndIpSt(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RegionAndIpSt> jsonTypeInfo))
		{
			JsonObjectInfoValues<RegionAndIpSt> objectInfo = new JsonObjectInfoValues<RegionAndIpSt>
			{
				ObjectCreator = () => new RegionAndIpSt(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RegionAndIpStPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(RegionAndIpSt).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RegionAndIpStPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RegionAndIpSt),
			Converter = null,
			Getter = (object obj) => ((RegionAndIpSt)obj).Region,
			Setter = (object obj, string? value) =>
			{
				((RegionAndIpSt)obj).Region = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Region",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RegionAndIpSt).GetField("Region", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = false,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RegionAndIpSt),
			Converter = null,
			Getter = (object obj) => ((RegionAndIpSt)obj).Ip,
			Setter = (object obj, string? value) =>
			{
				((RegionAndIpSt)obj).Ip = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ip",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(RegionAndIpSt).GetField("Ip", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		array[1].IsGetNullable = false;
		array[1].IsSetNullable = false;
		return array;
	}

	private JsonTypeInfo<SortStorageData> Create_SortStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SortStorageData> jsonTypeInfo))
		{
			JsonObjectInfoValues<SortStorageData> objectInfo = new JsonObjectInfoValues<SortStorageData>
			{
				ObjectCreator = () => new SortStorageData(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SortStorageDataPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(SortStorageData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SortStorageDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SortStorageData),
			Converter = null,
			Getter = (object obj) => ((SortStorageData)obj).ConfigId,
			Setter = (object obj, int value) =>
			{
				((SortStorageData)obj).ConfigId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ConfigId",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SortStorageData).GetProperty("ConfigId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SortStorageData),
			Converter = null,
			Getter = (object obj) => ((SortStorageData)obj).SelectBaseSort,
			Setter = (object obj, int? value) =>
			{
				((SortStorageData)obj).SelectBaseSort = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SelectBaseSort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SortStorageData).GetProperty("SelectBaseSort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int?), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<int>> propertyInfo3 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SortStorageData),
			Converter = null,
			Getter = (object obj) => ((SortStorageData)obj).SelectAttributeSort,
			Setter = (object obj, List<int>? value) =>
			{
				((SortStorageData)obj).SelectAttributeSort = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SelectAttributeSort",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SortStorageData).GetProperty("SelectAttributeSort", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<int>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SortStorageData),
			Converter = null,
			Getter = (object obj) => ((SortStorageData)obj).IsAscending,
			Setter = (object obj, bool value) =>
			{
				((SortStorageData)obj).IsAscending = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsAscending",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(SortStorageData).GetProperty("IsAscending", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private JsonTypeInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>> Create_DictionaryESolarSchoolLocalRecordTypeHashSetInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>>
			{
				ObjectCreator = () => new Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>, ESolarSchoolLocalRecordType, HashSet<int>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<EFunction, int>> Create_DictionaryEFunctionInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<EFunction, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<EFunction, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<EFunction, int>>
			{
				ObjectCreator = () => new Dictionary<EFunction, int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<EFunction, int>, EFunction, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<FilterDefine.EFilterType, List<int>>> Create_DictionaryEFilterTypeListInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<FilterDefine.EFilterType, List<int>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<FilterDefine.EFilterType, List<int>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<FilterDefine.EFilterType, List<int>>>
			{
				ObjectCreator = () => new Dictionary<FilterDefine.EFilterType, List<int>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<FilterDefine.EFilterType, List<int>>, FilterDefine.EFilterType, List<int>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, bool>> Create_DictionaryInt32Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, bool>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, bool>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, bool>>
			{
				ObjectCreator = () => new Dictionary<int, bool>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, bool>, int, bool>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, double>> Create_DictionaryInt32Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, double>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, double>>
			{
				ObjectCreator = () => new Dictionary<int, double>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, double>, int, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, float[]>> Create_DictionaryInt32SingleArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, float[]>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, float[]>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, float[]>>
			{
				ObjectCreator = () => new Dictionary<int, float[]>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, float[]>, int, float[]>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, float>> Create_DictionaryInt32Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, float>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, float>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, float>>
			{
				ObjectCreator = () => new Dictionary<int, float>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, float>, int, float>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, AbyssDangoOwnerData>> Create_DictionaryInt32AbyssDangoOwnerData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, AbyssDangoOwnerData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, AbyssDangoOwnerData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, AbyssDangoOwnerData>>
			{
				ObjectCreator = () => new Dictionary<int, AbyssDangoOwnerData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, AbyssDangoOwnerData>, int, AbyssDangoOwnerData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, ChronicleRecentQuestRecord>> Create_DictionaryInt32ChronicleRecentQuestRecord(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, ChronicleRecentQuestRecord>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, ChronicleRecentQuestRecord>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, ChronicleRecentQuestRecord>>
			{
				ObjectCreator = () => new Dictionary<int, ChronicleRecentQuestRecord>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, ChronicleRecentQuestRecord>, int, ChronicleRecentQuestRecord>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, AreaExplorePlayState>> Create_DictionaryInt32AreaExplorePlayState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, AreaExplorePlayState>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, AreaExplorePlayState>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, AreaExplorePlayState>>
			{
				ObjectCreator = () => new Dictionary<int, AreaExplorePlayState>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, AreaExplorePlayState>, int, AreaExplorePlayState>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, SolarSchoolActivityLocalData>> Create_DictionaryInt32SolarSchoolActivityLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, SolarSchoolActivityLocalData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, SolarSchoolActivityLocalData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, SolarSchoolActivityLocalData>>
			{
				ObjectCreator = () => new Dictionary<int, SolarSchoolActivityLocalData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, SolarSchoolActivityLocalData>, int, SolarSchoolActivityLocalData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, SolarSchoolRedDotLocalData>> Create_DictionaryInt32SolarSchoolRedDotLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, SolarSchoolRedDotLocalData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, SolarSchoolRedDotLocalData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, SolarSchoolRedDotLocalData>>
			{
				ObjectCreator = () => new Dictionary<int, SolarSchoolRedDotLocalData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, SolarSchoolRedDotLocalData>, int, SolarSchoolRedDotLocalData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, SolarSchoolSlotLocalData>> Create_DictionaryInt32SolarSchoolSlotLocalData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, SolarSchoolSlotLocalData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, SolarSchoolSlotLocalData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, SolarSchoolSlotLocalData>>
			{
				ObjectCreator = () => new Dictionary<int, SolarSchoolSlotLocalData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, SolarSchoolSlotLocalData>, int, SolarSchoolSlotLocalData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, LocalFriendApplication>> Create_DictionaryInt32LocalFriendApplication(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, LocalFriendApplication>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, LocalFriendApplication>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, LocalFriendApplication>>
			{
				ObjectCreator = () => new Dictionary<int, LocalFriendApplication>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, LocalFriendApplication>, int, LocalFriendApplication>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, Dictionary<int, double>>> Create_DictionaryInt32DictionaryInt32Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, Dictionary<int, double>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, Dictionary<int, double>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, Dictionary<int, double>>>
			{
				ObjectCreator = () => new Dictionary<int, Dictionary<int, double>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, Dictionary<int, double>>, int, Dictionary<int, double>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>> Create_DictionaryInt32DictionaryInt32AbyssDangoOwnerData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>>
			{
				ObjectCreator = () => new Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>, int, Dictionary<int, AbyssDangoOwnerData>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>> Create_DictionaryInt32DictionaryInt32AreaExplorePlayState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, Dictionary<int, AreaExplorePlayState>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, Dictionary<int, AreaExplorePlayState>>>
			{
				ObjectCreator = () => new Dictionary<int, Dictionary<int, AreaExplorePlayState>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, Dictionary<int, AreaExplorePlayState>>, int, Dictionary<int, AreaExplorePlayState>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, Dictionary<int, HashSet<int>>>> Create_DictionaryInt32DictionaryInt32HashSetInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, Dictionary<int, HashSet<int>>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, Dictionary<int, HashSet<int>>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, Dictionary<int, HashSet<int>>>>
			{
				ObjectCreator = () => new Dictionary<int, Dictionary<int, HashSet<int>>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, Dictionary<int, HashSet<int>>>, int, Dictionary<int, HashSet<int>>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, HashSet<int>>> Create_DictionaryInt32HashSetInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, HashSet<int>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, HashSet<int>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, HashSet<int>>>
			{
				ObjectCreator = () => new Dictionary<int, HashSet<int>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, HashSet<int>>, int, HashSet<int>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, List<int>>> Create_DictionaryInt32ListInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, List<int>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, List<int>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, List<int>>>
			{
				ObjectCreator = () => new Dictionary<int, List<int>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, List<int>>, int, List<int>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, int[]>> Create_DictionaryInt32Int32Array(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, int[]>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, int[]>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, int[]>>
			{
				ObjectCreator = () => new Dictionary<int, int[]>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, int[]>, int, int[]>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, int>> Create_DictionaryInt32Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, int>>
			{
				ObjectCreator = () => new Dictionary<int, int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, int>, int, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, long>> Create_DictionaryInt32Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, long>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, long>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, long>>
			{
				ObjectCreator = () => new Dictionary<int, long>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, long>, int, long>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<int, string>> Create_DictionaryInt32String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<int, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<int, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<int, string>>
			{
				ObjectCreator = () => new Dictionary<int, string>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<int, string>, int, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, bool>> Create_DictionaryStringBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, bool>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, bool>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, bool>>
			{
				ObjectCreator = () => new Dictionary<string, bool>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, bool>, string, bool>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, FilterStorageData>> Create_DictionaryStringFilterStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, FilterStorageData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, FilterStorageData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, FilterStorageData>>
			{
				ObjectCreator = () => new Dictionary<string, FilterStorageData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, FilterStorageData>, string, FilterStorageData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, GamepadTypeUsage>> Create_DictionaryStringGamepadTypeUsage(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, GamepadTypeUsage>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, GamepadTypeUsage>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, GamepadTypeUsage>>
			{
				ObjectCreator = () => new Dictionary<string, GamepadTypeUsage>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, GamepadTypeUsage>, string, GamepadTypeUsage>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, LocalPlayerIpLevelData[]>> Create_DictionaryStringLocalPlayerIpLevelDataArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, LocalPlayerIpLevelData[]>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, LocalPlayerIpLevelData[]>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, LocalPlayerIpLevelData[]>>
			{
				ObjectCreator = () => new Dictionary<string, LocalPlayerIpLevelData[]>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, LocalPlayerIpLevelData[]>, string, LocalPlayerIpLevelData[]>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, MarqueeStorageData>> Create_DictionaryStringMarqueeStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, MarqueeStorageData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, MarqueeStorageData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, MarqueeStorageData>>
			{
				ObjectCreator = () => new Dictionary<string, MarqueeStorageData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, MarqueeStorageData>, string, MarqueeStorageData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, RegionAndIpSt>> Create_DictionaryStringRegionAndIpSt(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, RegionAndIpSt>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, RegionAndIpSt>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, RegionAndIpSt>>
			{
				ObjectCreator = () => new Dictionary<string, RegionAndIpSt>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, RegionAndIpSt>, string, RegionAndIpSt>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, SortStorageData>> Create_DictionaryStringSortStorageData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, SortStorageData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, SortStorageData>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, SortStorageData>>
			{
				ObjectCreator = () => new Dictionary<string, SortStorageData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, SortStorageData>, string, SortStorageData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, IList<IList<string>>>> Create_DictionaryStringIListIListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, IList<IList<string>>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, IList<IList<string>>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, IList<IList<string>>>>
			{
				ObjectCreator = () => new Dictionary<string, IList<IList<string>>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, IList<IList<string>>>, string, IList<IList<string>>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, List<ActivityCacheData>>> Create_DictionaryStringListActivityCacheData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, List<ActivityCacheData>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, List<ActivityCacheData>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, List<ActivityCacheData>>>
			{
				ObjectCreator = () => new Dictionary<string, List<ActivityCacheData>>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, List<ActivityCacheData>>, string, List<ActivityCacheData>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Dictionary<string, int>> Create_DictionaryStringInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, int>>
			{
				ObjectCreator = () => new Dictionary<string, int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, int>, string, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<HashSet<EMapNoteId>> Create_HashSetEMapNoteId(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HashSet<EMapNoteId>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<HashSet<EMapNoteId>> collectionInfo = new JsonCollectionInfoValues<HashSet<EMapNoteId>>
			{
				ObjectCreator = () => new HashSet<EMapNoteId>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateISetInfo<HashSet<EMapNoteId>, EMapNoteId>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<HashSet<int>> Create_HashSetInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HashSet<int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<HashSet<int>> collectionInfo = new JsonCollectionInfoValues<HashSet<int>>
			{
				ObjectCreator = () => new HashSet<int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateISetInfo<HashSet<int>, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<IList<IList<string>>> Create_IListIListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IList<IList<string>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IList<IList<string>>> collectionInfo = new JsonCollectionInfoValues<IList<IList<string>>>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateIListInfo<IList<IList<string>>, IList<string>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<IList<string>> Create_IListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IList<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IList<string>> collectionInfo = new JsonCollectionInfoValues<IList<string>>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateIListInfo<IList<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<ActivityCacheData>> Create_ListActivityCacheData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ActivityCacheData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ActivityCacheData>> collectionInfo = new JsonCollectionInfoValues<List<ActivityCacheData>>
			{
				ObjectCreator = () => new List<ActivityCacheData>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ActivityCacheData>, ActivityCacheData>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<EPlayPointState>> Create_ListEPlayPointState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<EPlayPointState>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<EPlayPointState>> collectionInfo = new JsonCollectionInfoValues<List<EPlayPointState>>
			{
				ObjectCreator = () => new List<EPlayPointState>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<EPlayPointState>, EPlayPointState>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<int>> Create_ListInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<int>> collectionInfo = new JsonCollectionInfoValues<List<int>>
			{
				ObjectCreator = () => new List<int>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<int>, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int[]> Create_Int32Array(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<int[]> collectionInfo = new JsonCollectionInfoValues<int[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<object> Create_Object(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<object> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<object>(options, JsonMetadataServices.ObjectConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> collectionInfo = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public LocalStorageJsonSourceGenContext()
		: base(null)
	{
	}

	public LocalStorageJsonSourceGenContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(bool?))
		{
			return Create_NullableBoolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(double[]))
		{
			return Create_DoubleArray(options);
		}
		if (type == typeof(float))
		{
			return Create_Single(options);
		}
		if (type == typeof(float?))
		{
			return Create_NullableSingle(options);
		}
		if (type == typeof(float[]))
		{
			return Create_SingleArray(options);
		}
		if (type == typeof(AbyssDangoOwnerData))
		{
			return Create_AbyssDangoOwnerData(options);
		}
		if (type == typeof(ActivityCacheData))
		{
			return Create_ActivityCacheData(options);
		}
		if (type == typeof(ChronicleRecentQuestRecord))
		{
			return Create_ChronicleRecentQuestRecord(options);
		}
		if (type == typeof(AreaExplorePlayState))
		{
			return Create_AreaExplorePlayState(options);
		}
		if (type == typeof(ESolarSchoolLocalRecordType))
		{
			return Create_ESolarSchoolLocalRecordType(options);
		}
		if (type == typeof(SolarSchoolActivityLocalData))
		{
			return Create_SolarSchoolActivityLocalData(options);
		}
		if (type == typeof(SolarSchoolLocalStorageData))
		{
			return Create_SolarSchoolLocalStorageData(options);
		}
		if (type == typeof(SolarSchoolRedDotLocalData))
		{
			return Create_SolarSchoolRedDotLocalData(options);
		}
		if (type == typeof(SolarSchoolSlotLocalData))
		{
			return Create_SolarSchoolSlotLocalData(options);
		}
		if (type == typeof(EMapNoteId))
		{
			return Create_EMapNoteId(options);
		}
		if (type == typeof(EExploreType))
		{
			return Create_EExploreType(options);
		}
		if (type == typeof(EFunction))
		{
			return Create_EFunction(options);
		}
		if (type == typeof(EMotorMusicPlayMode))
		{
			return Create_EMotorMusicPlayMode(options);
		}
		if (type == typeof(EPlayPointState))
		{
			return Create_EPlayPointState(options);
		}
		if (type == typeof(ERouletteType))
		{
			return Create_ERouletteType(options);
		}
		if (type == typeof(ERouletteType?))
		{
			return Create_NullableERouletteType(options);
		}
		if (type == typeof(EVisionLevelUpIdentify))
		{
			return Create_EVisionLevelUpIdentify(options);
		}
		if (type == typeof(EVisionLevelUpIdentify?))
		{
			return Create_NullableEVisionLevelUpIdentify(options);
		}
		if (type == typeof(EVisionLevelUpMaterialPutInMode))
		{
			return Create_EVisionLevelUpMaterialPutInMode(options);
		}
		if (type == typeof(EVisionLevelUpMaterialPutInMode?))
		{
			return Create_NullableEVisionLevelUpMaterialPutInMode(options);
		}
		if (type == typeof(EVisionLevelUpMaterialUseType))
		{
			return Create_EVisionLevelUpMaterialUseType(options);
		}
		if (type == typeof(EVisionLevelUpMaterialUseType?))
		{
			return Create_NullableEVisionLevelUpMaterialUseType(options);
		}
		if (type == typeof(FilterDefine.EFilterType))
		{
			return Create_EFilterType(options);
		}
		if (type == typeof(FilterStorageData))
		{
			return Create_FilterStorageData(options);
		}
		if (type == typeof(GamepadTypeUsage))
		{
			return Create_GamepadTypeUsage(options);
		}
		if (type == typeof(GameQualityData))
		{
			return Create_GameQualityData(options);
		}
		if (type == typeof(IRacingBetsSettlementMainViewRecord))
		{
			return Create_IRacingBetsSettlementMainViewRecord(options);
		}
		if (type == typeof(LocalFriendApplication))
		{
			return Create_LocalFriendApplication(options);
		}
		if (type == typeof(LocalPlayerIpLevelData))
		{
			return Create_LocalPlayerIpLevelData(options);
		}
		if (type == typeof(LocalPlayerIpLevelData[]))
		{
			return Create_LocalPlayerIpLevelDataArray(options);
		}
		if (type == typeof(MarqueeStorageData))
		{
			return Create_MarqueeStorageData(options);
		}
		if (type == typeof(QuestReviewRecallLocalState))
		{
			return Create_QuestReviewRecallLocalState(options);
		}
		if (type == typeof(RacingBetsRedDotState))
		{
			return Create_RacingBetsRedDotState(options);
		}
		if (type == typeof(RegionAndIpSt))
		{
			return Create_RegionAndIpSt(options);
		}
		if (type == typeof(SortStorageData))
		{
			return Create_SortStorageData(options);
		}
		if (type == typeof(Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>))
		{
			return Create_DictionaryESolarSchoolLocalRecordTypeHashSetInt32(options);
		}
		if (type == typeof(Dictionary<EFunction, int>))
		{
			return Create_DictionaryEFunctionInt32(options);
		}
		if (type == typeof(Dictionary<FilterDefine.EFilterType, List<int>>))
		{
			return Create_DictionaryEFilterTypeListInt32(options);
		}
		if (type == typeof(Dictionary<int, bool>))
		{
			return Create_DictionaryInt32Boolean(options);
		}
		if (type == typeof(Dictionary<int, double>))
		{
			return Create_DictionaryInt32Double(options);
		}
		if (type == typeof(Dictionary<int, float[]>))
		{
			return Create_DictionaryInt32SingleArray(options);
		}
		if (type == typeof(Dictionary<int, float>))
		{
			return Create_DictionaryInt32Single(options);
		}
		if (type == typeof(Dictionary<int, AbyssDangoOwnerData>))
		{
			return Create_DictionaryInt32AbyssDangoOwnerData(options);
		}
		if (type == typeof(Dictionary<int, ChronicleRecentQuestRecord>))
		{
			return Create_DictionaryInt32ChronicleRecentQuestRecord(options);
		}
		if (type == typeof(Dictionary<int, AreaExplorePlayState>))
		{
			return Create_DictionaryInt32AreaExplorePlayState(options);
		}
		if (type == typeof(Dictionary<int, SolarSchoolActivityLocalData>))
		{
			return Create_DictionaryInt32SolarSchoolActivityLocalData(options);
		}
		if (type == typeof(Dictionary<int, SolarSchoolRedDotLocalData>))
		{
			return Create_DictionaryInt32SolarSchoolRedDotLocalData(options);
		}
		if (type == typeof(Dictionary<int, SolarSchoolSlotLocalData>))
		{
			return Create_DictionaryInt32SolarSchoolSlotLocalData(options);
		}
		if (type == typeof(Dictionary<int, LocalFriendApplication>))
		{
			return Create_DictionaryInt32LocalFriendApplication(options);
		}
		if (type == typeof(Dictionary<int, Dictionary<int, double>>))
		{
			return Create_DictionaryInt32DictionaryInt32Double(options);
		}
		if (type == typeof(Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>))
		{
			return Create_DictionaryInt32DictionaryInt32AbyssDangoOwnerData(options);
		}
		if (type == typeof(Dictionary<int, Dictionary<int, AreaExplorePlayState>>))
		{
			return Create_DictionaryInt32DictionaryInt32AreaExplorePlayState(options);
		}
		if (type == typeof(Dictionary<int, Dictionary<int, HashSet<int>>>))
		{
			return Create_DictionaryInt32DictionaryInt32HashSetInt32(options);
		}
		if (type == typeof(Dictionary<int, HashSet<int>>))
		{
			return Create_DictionaryInt32HashSetInt32(options);
		}
		if (type == typeof(Dictionary<int, List<int>>))
		{
			return Create_DictionaryInt32ListInt32(options);
		}
		if (type == typeof(Dictionary<int, int[]>))
		{
			return Create_DictionaryInt32Int32Array(options);
		}
		if (type == typeof(Dictionary<int, int>))
		{
			return Create_DictionaryInt32Int32(options);
		}
		if (type == typeof(Dictionary<int, long>))
		{
			return Create_DictionaryInt32Int64(options);
		}
		if (type == typeof(Dictionary<int, string>))
		{
			return Create_DictionaryInt32String(options);
		}
		if (type == typeof(Dictionary<string, bool>))
		{
			return Create_DictionaryStringBoolean(options);
		}
		if (type == typeof(Dictionary<string, FilterStorageData>))
		{
			return Create_DictionaryStringFilterStorageData(options);
		}
		if (type == typeof(Dictionary<string, GamepadTypeUsage>))
		{
			return Create_DictionaryStringGamepadTypeUsage(options);
		}
		if (type == typeof(Dictionary<string, LocalPlayerIpLevelData[]>))
		{
			return Create_DictionaryStringLocalPlayerIpLevelDataArray(options);
		}
		if (type == typeof(Dictionary<string, MarqueeStorageData>))
		{
			return Create_DictionaryStringMarqueeStorageData(options);
		}
		if (type == typeof(Dictionary<string, RegionAndIpSt>))
		{
			return Create_DictionaryStringRegionAndIpSt(options);
		}
		if (type == typeof(Dictionary<string, SortStorageData>))
		{
			return Create_DictionaryStringSortStorageData(options);
		}
		if (type == typeof(Dictionary<string, IList<IList<string>>>))
		{
			return Create_DictionaryStringIListIListString(options);
		}
		if (type == typeof(Dictionary<string, List<ActivityCacheData>>))
		{
			return Create_DictionaryStringListActivityCacheData(options);
		}
		if (type == typeof(Dictionary<string, int>))
		{
			return Create_DictionaryStringInt32(options);
		}
		if (type == typeof(HashSet<EMapNoteId>))
		{
			return Create_HashSetEMapNoteId(options);
		}
		if (type == typeof(HashSet<int>))
		{
			return Create_HashSetInt32(options);
		}
		if (type == typeof(IList<IList<string>>))
		{
			return Create_IListIListString(options);
		}
		if (type == typeof(IList<string>))
		{
			return Create_IListString(options);
		}
		if (type == typeof(List<ActivityCacheData>))
		{
			return Create_ListActivityCacheData(options);
		}
		if (type == typeof(List<EPlayPointState>))
		{
			return Create_ListEPlayPointState(options);
		}
		if (type == typeof(List<int>))
		{
			return Create_ListInt32(options);
		}
		if (type == typeof(List<string>))
		{
			return Create_ListString(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(int[]))
		{
			return Create_Int32Array(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(object))
		{
			return Create_Object(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		return null;
	}
}
