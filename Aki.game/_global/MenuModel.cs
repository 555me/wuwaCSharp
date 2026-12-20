using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.Views;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Model(0)]
public class MenuModel : ModelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_0
	{
		public int loopCount;

		public List<KeyValuePair<EFunction, float>> dataList;

		public int curIndex;

		public TimerHandle timer;

		public CustomPromise<bool> promise;

		internal void _003CApplyDataCache_003Eb__0(float _)
		{
			loopCount++;
			int num = 0;
			while (curIndex < dataList.Count && num < 3)
			{
				KeyValuePair<EFunction, float> keyValuePair = dataList[curIndex];
				EFunction key = keyValuePair.Key;
				float value = keyValuePair.Value;
				GameSettingsManager.Instance.HandleNumericValueChange(key, value, EGameSettingsApplyReason.WhenUi);
				curIndex++;
				num++;
			}
			if (curIndex >= dataList.Count && TimerSystem.GameplayTimeInstance.Has(timer))
			{
				promise.SetResult(true);
				TimerSystem.GameplayTimeInstance.Remove(timer);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyDataCache_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public MenuModel _003C_003E4__this;

		private _003C_003Ec__DisplayClass73_0 _003C_003E8__1;

		private int _003Cinterval_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected Obj, but got Unknown
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuModel menuModel = _003C_003E4__this;
			int result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass73_0();
					_003C_003E8__1.curIndex = 0;
					_003C_003E8__1.loopCount = 0;
					_003Cinterval_003E5__2 = 30;
					_003C_003E8__1.promise = new CustomPromise<bool>();
					_003C_003E8__1.dataList = new List<KeyValuePair<EFunction, float>>(menuModel.TempDataCache);
					menuModel.TempDataCache.Clear();
					_003C_003E8__1.timer = null;
					_003C_003E8__1.timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
					{
						_003C_003E8__1.loopCount++;
						int num2 = 0;
						while (_003C_003E8__1.curIndex < _003C_003E8__1.dataList.Count && num2 < 3)
						{
							KeyValuePair<EFunction, float> keyValuePair = _003C_003E8__1.dataList[_003C_003E8__1.curIndex];
							EFunction key = keyValuePair.Key;
							float value = keyValuePair.Value;
							GameSettingsManager.Instance.HandleNumericValueChange(key, value, EGameSettingsApplyReason.WhenUi);
							_003C_003E8__1.curIndex++;
							num2++;
						}
						if (_003C_003E8__1.curIndex >= _003C_003E8__1.dataList.Count && TimerSystem.GameplayTimeInstance.Has(_003C_003E8__1.timer))
						{
							_003C_003E8__1.promise.SetResult(true);
							TimerSystem.GameplayTimeInstance.Remove(_003C_003E8__1.timer);
						}
					}), (float)_003Cinterval_003E5__2, 1f, (Stat)null, (string)null, true);
					val = _003C_003E8__1.promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CApplyDataCache_003Ed__73>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = _003C_003E8__1.loopCount * _003Cinterval_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<EMainType, List<MenuData>> MenuDataMainTypeMap = new Dictionary<EMainType, List<MenuData>>();

	private readonly Dictionary<EFunction, MenuData> MenuDataFunctionMap = new Dictionary<EFunction, MenuData>();

	private readonly Dictionary<EFunction, float> TempDataCache = new Dictionary<EFunction, float>();

	private Dictionary<int, MainType>? MainConfig;

	private readonly Dictionary<int, int> ImageWeightMap = new Dictionary<int, int>();

	public bool IsEdited;

	private bool? IsImageQualityCustomInternal;

	public EInputControllerType KeySettingInputControllerType;

	public bool IsWaitForKeyInput;

	public float LowShake;

	public float MiddleShake;

	public float HighShake;

	public int SimulatedPlatform = -1;

	public List<int>? AllowResolutionList;

	public float QualityInfoPercentage;

	public bool IsOpenedImageOverloadConfirmBox;

	public bool IsRayTracingOpenChecked;

	public bool NeedRayTracingSubChange;

	public bool IsVulkanOpenChecked;

	public bool IsAnisoLevelOpenChecked;

	private readonly Dictionary<EFunction, FeatureRestrictionTemplate> Function2FeatureTemplateMap = new Dictionary<EFunction, FeatureRestrictionTemplate> { 
	{
		EFunction.CdKey,
		FeatureRestrictionTemplate.TemplateForPioneerClient
	} };

	public FilterSettingViewModel? FilterSettingViewModel;

	public readonly Dictionary<int, bool> FilterChangedMap = new Dictionary<int, bool>();

	private Dictionary<int, float[]>? FilterSettingValuesCacheInternal;

	private int? FilterSettingIdCacheInternal;

	public bool HasApplyRecommendData;

	private static MenuModel? _Instance;

	public bool IsImageQualityCustom
	{
		get
		{
			if (!IsImageQualityCustomInternal.HasValue)
			{
				EGameQualitySettingLevel valueOrDefault = (EGameQualitySettingLevel)GetDataCacheOrCurValue(EFunction.IMAGEQUALITY).GetValueOrDefault();
				IsImageQualityCustomInternal = !GameSettingsManager.Instance.CheckIsMatchQualityRecommend(valueOrDefault, GetDataCacheOrCurValue) || !GameSettingsManager.Instance.CheckIsMatchFloatRenderRecommend(valueOrDefault, GetDataCacheOrCurValueFloat);
			}
			return IsImageQualityCustomInternal.Value;
		}
		set
		{
			IsImageQualityCustomInternal = value;
		}
	}

	public bool? IsImageQualityCustomNullable
	{
		set
		{
			IsImageQualityCustomInternal = value;
		}
	}

	public Dictionary<int, float[]> FilterSettingValuesCache
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			if (FilterSettingValuesCacheInternal == null)
			{
				Dictionary<int, float[]> global = LocalStorage.GetGlobal<Dictionary<int, float[]>>(ELocalStorageGlobalKey.FilterSettingValues);
				FilterSettingValuesCacheInternal = new Dictionary<int, float[]>();
				IReadOnlyList<FilterSetting> configList = ConfigFilterSettingAll.GetConfigList(true);
				if (configList != null)
				{
					foreach (FilterSetting item in configList)
					{
						FilterSetting current = item;
						float[] array = new float[MenuDefine.filterSettingParams.Length];
						EFilterSettingValueIndex[] filterSettingParams = MenuDefine.filterSettingParams;
						foreach (EFilterSettingValueIndex eFilterSettingValueIndex in filterSettingParams)
						{
							float filterDefaultValue = FilterSettingController.Instance.GetFilterDefaultValue(current.Id, eFilterSettingValueIndex);
							if (global != null && global.TryGetValue(current.Id, out var value) && value != null && (int)eFilterSettingValueIndex < value.Length)
							{
								array[(int)eFilterSettingValueIndex] = value[(int)eFilterSettingValueIndex];
							}
							else
							{
								array[(int)eFilterSettingValueIndex] = filterDefaultValue;
							}
						}
						FilterSettingValuesCacheInternal[current.Id] = array;
					}
				}
			}
			return FilterSettingValuesCacheInternal;
		}
	}

	public int FilterSettingIdCache
	{
		get
		{
			if (!FilterSettingIdCacheInternal.HasValue)
			{
				FilterSettingIdCacheInternal = LocalStorage.GetGlobal(ELocalStorageGlobalKey.FilterSettingId, 1);
			}
			return FilterSettingIdCacheInternal.Value;
		}
		set
		{
			FilterSettingIdCacheInternal = value;
		}
	}

	public static MenuModel Instance => _Instance;

	protected override bool OnInit()
	{
		Initialize();
		return true;
	}

	protected override bool OnClear()
	{
		MenuDataMainTypeMap.Clear();
		MainConfig?.Clear();
		return true;
	}

	public void Initialize()
	{
		InitCommonParameter();
		if (GameSettingsManager.Instance.IsValid(EFunction.RayTracing))
		{
			int? num = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.RayTracing);
			IsRayTracingOpenChecked = num.HasValue && num.Value > 0;
		}
	}

	public void ReInit()
	{
		MenuDataMainTypeMap.Clear();
		MainConfig?.Clear();
		Initialize();
	}

	private void InitCommonParameter()
	{
		LowShake = (float)ConfigCommonParamById.GetIntConfig("LowShake").Value / 100f;
		MiddleShake = (float)ConfigCommonParamById.GetIntConfig("MiddleShake").Value / 100f;
		HighShake = (float)ConfigCommonParamById.GetIntConfig("HighShake").Value / 100f;
		AllowResolutionList = new List<int>(ConfigCommonParamById.GetIntArrayConfig("AllowResolutionList"));
	}

	public void CreateConfigByBaseConfig()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EFunction, MenuConfig> item in GameSettingsManager.Instance.ValidApplyConfigMap)
		{
			EFunction key = item.Key;
			MenuConfig value = item.Value;
			if (CheckActiveCondition(value))
			{
				int mainType = value.MainType;
				MenuData menuData = BuildDataByType(value);
				MenuDataFunctionMap[key] = menuData;
				if (MenuDataMainTypeMap.TryGetValue((EMainType)mainType, out List<MenuData> value2) && value2 != null && value2.Count > 0)
				{
					value2.Add(menuData);
					continue;
				}
				MenuDataMainTypeMap[(EMainType)mainType] = new List<MenuData> { menuData };
			}
		}
		foreach (KeyValuePair<EFunction, MenuData> item2 in MenuDataFunctionMap)
		{
			EFunction key2 = item2.Key;
			MenuData value3 = item2.Value;
			int[] disableFunction = value3.DisableFunction;
			foreach (int num in disableFunction)
			{
				if (!MenuDataFunctionMap.TryGetValue((EFunction)num, out MenuData value4) || value4 == null)
				{
					Log.Instance.Warn((ELogModule)129, (ELogAuthor)65, "目标设置项并未在UI中开启", new ReadOnlySpan<(string, object)>(("target functionId", (object)num)));
				}
				else
				{
					value4.CacheDisableState(key2, value3.DisableValue);
				}
			}
		}
		foreach (EMainType key3 in MenuDataMainTypeMap.Keys)
		{
			DataSort((int)key3);
		}
	}

	private MenuData BuildDataByType(MenuConfig config)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (config.FunctionId == 51506)
		{
			return new MenuVersionCheckData(config);
		}
		return new MenuData(config);
	}

	private bool CheckConsoleHide(MenuConfig config)
	{
		if (config.SpecifyHideConsolesLength <= 0)
		{
			return true;
		}
		string consoleModelName = UKuroStaticLibrary.GetConsoleModelName();
		foreach (string item in config.SpecifyHideConsolesIter())
		{
			if (item == consoleModelName)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckActiveCondition(MenuConfig config)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsPs5Platform() && config.Ps5Hide == 1 && CheckConsoleHide(config))
		{
			return false;
		}
		if (Info.Instance.IsXboxPlatform() && !Info.Instance.IsWinGDKPlatform() && config.XboxHide == 1 && CheckConsoleHide(config))
		{
			return false;
		}
		if (Info.Instance.IsXboxPlatform() && Info.Instance.IsWinGDKPlatform() && config.WinGDKHide == 1)
		{
			return false;
		}
		if (Info.Instance.IsIosPlatform() && CheckIosReviewShield(config.Id))
		{
			return false;
		}
		if (config.OpenView == EUiViewName.SubPackageDownLoadView && BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
		{
			return false;
		}
		if (Function2FeatureTemplateMap.TryGetValue((EFunction)config.FunctionId, out FeatureRestrictionTemplate value) && value != null && value.Check())
		{
			return false;
		}
		if (Application.Instance.IsPublicationApp() && config.MainType == 4)
		{
			return false;
		}
		if (config.FunctionId == 129 || config.FunctionId == 134)
		{
			return false;
		}
		if (Platform.Instance.IsCloudGame())
		{
			return CheckShowImageSettingInCloudGame(config);
		}
		return CheckActiveConditionImp(config);
	}

	private bool CheckActiveConditionImp(MenuConfig config)
	{
		if (config.ConditionGroup != 0)
		{
			return LevelGeneralController.Instance.CheckCondition(config.ConditionGroup.ToString(), null, true);
		}
		return true;
	}

	private bool CheckIosReviewShield(int configId)
	{
		IReadOnlyList<int> iosReviewShieldMenuArray = CommonConfig.Instance.GetIosReviewShieldMenuArray();
		bool flag = false;
		if (iosReviewShieldMenuArray != null)
		{
			for (int i = 0; i < iosReviewShieldMenuArray.Count; i++)
			{
				if (iosReviewShieldMenuArray[i] == configId)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag && BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
		{
			return true;
		}
		return false;
	}

	private bool CheckShowImageSettingInCloudGame(MenuConfig menuConfig)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (menuConfig.MainType != 2)
		{
			return CheckActiveConditionImp(menuConfig);
		}
		return MenuDefine.cloudGameImageShowSettingsSet.Contains((EFunction)menuConfig.FunctionId);
	}

	public void ClearMenuDataMap()
	{
		MenuDataMainTypeMap.Clear();
	}

	private void DataSort(int mainType)
	{
		if (MenuDataMainTypeMap.TryGetValue((EMainType)mainType, out List<MenuData> value) && value != null && value.Count != 0)
		{
			value.Sort((MenuData a, MenuData b) => (a.SubSort == b.SubSort) ? (a.FunctionSort - b.FunctionSort) : (a.SubSort - b.SubSort));
			MenuDataMainTypeMap[(EMainType)mainType] = value;
		}
	}

	public int[] GetMainTypeList(TMenuItemFilter? filter = null)
	{
		MainConfig = MenuBaseConfig.Instance.GetMainConfig();
		List<int> list = new List<int>();
		foreach (KeyValuePair<EMainType, List<MenuData>> item in MenuDataMainTypeMap)
		{
			EMainType key = item.Key;
			List<MenuData> value = item.Value;
			if (filter != null)
			{
				bool flag = false;
				foreach (MenuData item2 in value)
				{
					if (filter(item2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			else if (value.Count <= 0)
			{
				continue;
			}
			if (MainConfig == null || !MainConfig.TryGetValue((int)key, out var _))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("main type id", key);
				buffer[1] = ("MainConfigs", MainConfig);
				instance.Error((ELogModule)129, (ELogAuthor)65, "未能获得主类型配置（MainType）", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				list.Add((int)key);
			}
		}
		list.Sort((int a, int b) =>
		{
			if (MainConfig == null)
			{
				return 0;
			}
			MainConfig.TryGetValue(a, out var value3);
			MainConfig.TryGetValue(b, out var value4);
			return (MainConfig.ContainsKey(a) && MainConfig.ContainsKey(b)) ? (value3.MainSort - value4.MainSort) : 0;
		});
		return list.ToArray();
	}

	public List<MenuData>? GetTargetConfigData(int mainType, TMenuItemFilter? filter = null)
	{
		if (!MenuDataMainTypeMap.TryGetValue((EMainType)mainType, out List<MenuData> value) || value == null)
		{
			return null;
		}
		if (filter == null)
		{
			return value;
		}
		List<MenuData> list = new List<MenuData>();
		foreach (MenuData item in value)
		{
			if (filter(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Nullable GetTargetMainInfo(int mainType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (MainConfig == null)
		{
			return null;
		}
		if (MainConfig.TryGetValue(mainType, out var value))
		{
			return value;
		}
		return null;
	}

	public MenuData? GetMenuDataByFunctionId(int functionId)
	{
		if (MenuDataFunctionMap.TryGetValue((EFunction)functionId, out MenuData value))
		{
			return value;
		}
		return null;
	}

	public bool IsInMenuDataByFunctionId(EFunction functionId)
	{
		return MenuDataFunctionMap.ContainsKey(functionId);
	}

	private int GetSettingScoreDelta(int current, int recommended, int[] scoreTable)
	{
		int num = MathUtils.Instance.Clamp(current, 0, scoreTable.Length - 1);
		int num2 = MathUtils.Instance.Clamp(recommended, 0, scoreTable.Length - 1);
		return scoreTable[num] - scoreTable[num2];
	}

	private int GetRenderDistanceLoadScore(float value, bool isMobilePlatform)
	{
		int renderDistanceStepIndex = GameSettingsDeviceRender.GetRenderDistanceStepIndex(value);
		int[] array = (isMobilePlatform ? MenuDefine.mobileLoadingRangeScores : MenuDefine.pcLoadingRangeScores);
		int num = array[0];
		int num2 = array[^1];
		double num3 = (double)renderDistanceStepIndex / (double)GameSettingsDeviceRender.GetRenderDistanceMaxStepIndex();
		return (int)Math.Round((double)num + (double)(num2 - num) * num3, MidpointRounding.AwayFromZero);
	}

	private int GetRenderDistanceScoreDelta(bool isMobilePlatform)
	{
		if (!GameSettingsManager.Instance.IsValid(EFunction.LOADINGRANGESCALELEVEL, allowRebuild: false))
		{
			ImageWeightMap.Remove(20611);
			return 0;
		}
		int quality = GetDataCacheOrCurValue(EFunction.IMAGEQUALITY) ?? ((int)GameSettingsDeviceRender.Instance.GameQualitySettingLevel);
		float? renderDistanceRecommendation = GameSettingsDeviceRender.Instance.GetRenderDistanceRecommendation(quality);
		if (!renderDistanceRecommendation.HasValue)
		{
			ImageWeightMap.Remove(20611);
			return 0;
		}
		float value = GetDataCacheOrCurValueFloat(EFunction.LOADINGRANGESCALELEVEL) ?? renderDistanceRecommendation.Value;
		int num = GetRenderDistanceLoadScore(value, isMobilePlatform) - GetRenderDistanceLoadScore(renderDistanceRecommendation.Value, isMobilePlatform);
		ImageWeightMap[20611] = num;
		return num;
	}

	private (Dictionary<string, int> recommended, List<(EFunction FunctionId, string Key, int[] ScoreTable)> fieldMappings) GetRenderRecommendedAndFieldMappings(Dictionary<EFunction, int> valueMap)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>
		{
			{ "ShadowQuality", 0 },
			{ "NiagaraQuality", 0 },
			{ "ImageDetail", 0 },
			{ "SceneAo", 0 },
			{ "AntiAliasing", 0 },
			{ "VolumeFog", 0 },
			{ "VolumeLight", 0 },
			{ "MotionBlur", 0 },
			{ "MetalFxEnable", 0 },
			{ "BloomEnable", 0 },
			{ "NpcDensity", 0 },
			{ "SuperResolution", 0 },
			{ "RayTracingGI", 0 },
			{ "RayTracingReflection", 0 },
			{ "RayTracedShadow", 0 },
			{ "AnisoLevel", 0 }
		};
		List<(EFunction, string, int[])> list = new List<(EFunction, string, int[])>
		{
			(EFunction.SHADOWQUALITY, "ShadowQuality", MenuDefine.shadowQualityScores),
			(EFunction.NIAGARAQUALITY, "NiagaraQuality", MenuDefine.niagaraQualityScores),
			(EFunction.IMAGEDETAIL, "ImageDetail", MenuDefine.imageDetailScores),
			(EFunction.SCENEAO, "SceneAo", MenuDefine.sceneAoScores),
			(EFunction.ANTIALISING, "AntiAliasing", MenuDefine.antiAliasingScores),
			(EFunction.VOLUMEFOG, "VolumeFog", MenuDefine.volumeFogScores),
			(EFunction.VOLUMELIGHT, "VolumeLight", MenuDefine.volumeLightScores),
			(EFunction.MOTIONBLUR, "MotionBlur", MenuDefine.motionBlurScores),
			(EFunction.METALFX, "MetalFxEnable", MenuDefine.metalFxScores),
			(EFunction.BLOOM, "BloomEnable", MenuDefine.bloomScores),
			(EFunction.NPCDENSITY, "NpcDensity", MenuDefine.npcDensityScores),
			(EFunction.VegetationDensity, "VegetationDensity", MenuDefine.vegetationDensityScores),
			(EFunction.SUPERRESOLUTION, "SuperResolution", MenuDefine.superResolutionScores),
			(EFunction.RayTracedGI, "RayTracingGI", MenuDefine.rayTracingGIScores),
			(EFunction.RayTracedReflection, "RayTracingReflection", MenuDefine.rayTracingReflectionScores),
			(EFunction.RayTracedShadow, "RayTracedShadow", MenuDefine.rayTracedShadowScores),
			(EFunction.AnisoLevel, "AnisoLevel", MenuDefine.anisotropyScores)
		};
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(dictionary);
		foreach (KeyValuePair<EFunction, int> item in valueMap)
		{
			EFunction funcId = item.Key;
			int value = item.Value;
			(EFunction, string, int[])? tuple = ListExtensions.FirstOrNull<(EFunction, string, int[])>((IReadOnlyList<(EFunction, string, int[])>)list, (Func<(EFunction, string, int[]), bool>)(((EFunction FunctionId, string Key, int[] ScoreTable) m) => m.FunctionId == funcId));
			if (tuple.HasValue)
			{
				dictionary2[tuple.Value.Item2] = value;
			}
		}
		return (recommended: dictionary2, fieldMappings: list);
	}

	private int GetQualitySettingDeltaScorePcPlatform()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		if (!recommendQualityLv.HasValue)
		{
			return 0;
		}
		Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(recommendQualityLv.Value);
		if (!deviceRenderFeature.HasValue)
		{
			return 0;
		}
		Dictionary<EFunction, int> otherChangedValue = GameSettingsDeviceRender.Instance.GetOtherChangedValue(deviceRenderFeature.Value);
		(Dictionary<string, int> recommended, List<(EFunction FunctionId, string Key, int[] ScoreTable)> fieldMappings) renderRecommendedAndFieldMappings = GetRenderRecommendedAndFieldMappings(otherChangedValue);
		Dictionary<string, int> item = renderRecommendedAndFieldMappings.recommended;
		List<(EFunction FunctionId, string Key, int[] ScoreTable)> item2 = renderRecommendedAndFieldMappings.fieldMappings;
		int num = GetRenderDistanceScoreDelta(isMobilePlatform: false);
		foreach (var item4 in item2)
		{
			EFunction item3 = item4.FunctionId;
			int num2 = item[item4.Key];
			int? num3 = GetDataCacheOrCurValue(item4.FunctionId).GetValueOrDefault();
			int[] array = item4.ScoreTable;
			if (item3 == EFunction.SUPERRESOLUTION)
			{
				EFunction superResolutionId = item3;
				EFunction qualityId = item3;
				(EFunction superResolutionId, EFunction qualityId, int qualityValue) tuple = GameSettingsDeviceRender.Instance.MapSuperResolutionRecommendValue(superResolutionId, qualityId, num2);
				superResolutionId = tuple.superResolutionId;
				qualityId = tuple.qualityId;
				num2 = tuple.qualityValue;
				int? num4 = GetDataCacheOrCurValue(superResolutionId).GetValueOrDefault();
				int? num5 = GetDataCacheOrCurValue(qualityId).GetValueOrDefault();
				if (superResolutionId == EFunction.FSR)
				{
					array = MenuDefine.superResolutionScores;
					num2 = MenuDefine.superResolutionScores.Length - 2;
					if (num4 == 1)
					{
						num3 = MenuDefine.superResolutionScores.Length - 2;
					}
				}
				else
				{
					array = ((superResolutionId == EFunction.NVIDIADLSS) ? MenuDefine.nvidiaSuperResolutionScores : MenuDefine.superResolutionScores);
					num2 = ((num2 != 99) ? (num2 + 2) : 2);
					num3 = ((num5 != 99) ? new int?(num5.Value + 2) : new int?(2));
				}
				if (num4 == 0)
				{
					num3 = array.Length - 1;
				}
			}
			if ((item3 == EFunction.RayTracedGI || item3 == EFunction.RayTracedReflection || item3 == EFunction.RayTracedShadow) && num3 > 0)
			{
				num3 = GetDataCacheOrCurValue(EFunction.RayTracing).GetValueOrDefault();
				float num6 = 4000f / (float)GameSettingsDeviceRender.Instance.DeviceScore;
				float num7 = MathUtils.Instance.Clamp(num6, 0.6f, 3f);
				int num8 = (int)((float)GetSettingScoreDelta(num3.Value, num2, item4.ScoreTable) * num7);
				num += num8;
				ImageWeightMap[(int)item3] = num8;
			}
			else
			{
				int settingScoreDelta = GetSettingScoreDelta(num3.Value, num2, array);
				num += settingScoreDelta;
				ImageWeightMap[(int)item3] = settingScoreDelta;
			}
		}
		int? num9 = GetDataCacheOrCurValue(EFunction.IMAGEQUALITY).GetValueOrDefault();
		EGameQualitySettingLevel valueOrDefault = GameSettingsDeviceRender.Instance.GetRecommendQualityLv().GetValueOrDefault();
		int settingScoreDelta2 = GetSettingScoreDelta(num9.Value, (int)valueOrDefault, MenuDefine.pcQualityLevelScores);
		int? num10 = GetDataCacheOrCurValue(EFunction.RESOLUTION) ?? 2;
		FIntPoint resolutionByList = GameSettingsDeviceRender.Instance.GetResolutionByList(num10.Value);
		float num11 = ((float)(resolutionByList.X * resolutionByList.Y) / 3686400f - 1f) * 40f;
		int? num12 = (Instance?.GetDataCacheOrCurValue(EFunction.HIGHESTFPS)).GetValueOrDefault();
		float num13 = ((float)GameSettingsDeviceRender.Instance.GetFrameByList(num12.Value) - 60f) / 60f * 40f;
		return num + (settingScoreDelta2 + (int)num11 + (int)num13);
	}

	public int GetQualitySettingScoreMobilePlatform()
	{
		int? num = GetDataCacheOrCurValue(EFunction.MOBILERESOLUTION).GetValueOrDefault();
		float num2 = MenuDefine.mobileResolutionScores[num.Value];
		int? num3 = (Instance?.GetDataCacheOrCurValue(EFunction.HIGHESTFPS)).GetValueOrDefault();
		float num4 = (float)GameSettingsDeviceRender.Instance.GetFrameByList(num3.Value) / 30f;
		int? num5 = GetDataCacheOrCurValue(EFunction.SHADOWQUALITY).GetValueOrDefault();
		int? num6 = GetDataCacheOrCurValue(EFunction.NIAGARAQUALITY).GetValueOrDefault();
		int? num7 = GetDataCacheOrCurValue(EFunction.IMAGEDETAIL).GetValueOrDefault();
		int? num8 = GetDataCacheOrCurValue(EFunction.SCENEAO).GetValueOrDefault();
		int? num9 = GetDataCacheOrCurValue(EFunction.ANTIALISING).GetValueOrDefault();
		int? num10 = GetDataCacheOrCurValue(EFunction.VOLUMEFOG).GetValueOrDefault();
		int? num11 = GetDataCacheOrCurValue(EFunction.VOLUMELIGHT).GetValueOrDefault();
		int? num12 = GetDataCacheOrCurValue(EFunction.MOTIONBLUR).GetValueOrDefault();
		int? num13 = GetDataCacheOrCurValue(EFunction.FSR).GetValueOrDefault();
		int? num14 = GetDataCacheOrCurValue(EFunction.HarmonySuperResolution).GetValueOrDefault();
		int? num15 = GetDataCacheOrCurValue(EFunction.METALFX).GetValueOrDefault();
		int? num16 = GetDataCacheOrCurValue(EFunction.BLOOM).GetValueOrDefault();
		int? num17 = GetDataCacheOrCurValue(EFunction.NPCDENSITY).GetValueOrDefault();
		int num18 = MenuDefine.qualityLevelScores[(int)GameSettingsDeviceRender.Instance.GameQualitySettingLevel];
		int num19 = MenuDefine.shadowQualityScores[MathUtils.Instance.Clamp(num5.Value, 0, MenuDefine.shadowQualityScores.Length - 1)];
		ImageWeightMap[54] = num19;
		int num20 = MenuDefine.niagaraQualityScores[MathUtils.Instance.Clamp(num6.Value, 0, MenuDefine.niagaraQualityScores.Length - 1)];
		ImageWeightMap[55] = num20;
		int num21 = MenuDefine.imageDetailScores[MathUtils.Instance.Clamp(num7.Value, 0, MenuDefine.imageDetailScores.Length - 1)];
		ImageWeightMap[56] = num21;
		int num22 = MenuDefine.sceneAoScores[MathUtils.Instance.Clamp(num8.Value, 0, MenuDefine.sceneAoScores.Length - 1)];
		ImageWeightMap[58] = num22;
		int num23 = MenuDefine.antiAliasingScores[MathUtils.Instance.Clamp(num9.Value, 0, MenuDefine.antiAliasingScores.Length - 1)];
		ImageWeightMap[57] = num23;
		int num24 = MenuDefine.volumeFogScores[MathUtils.Instance.Clamp(num10.Value, 0, MenuDefine.volumeFogScores.Length - 1)];
		ImageWeightMap[63] = num24;
		int num25 = MenuDefine.volumeLightScores[MathUtils.Instance.Clamp(num11.Value, 0, MenuDefine.volumeLightScores.Length - 1)];
		ImageWeightMap[64] = num25;
		int num26 = MenuDefine.motionBlurScores[MathUtils.Instance.Clamp(num12.Value, 0, MenuDefine.motionBlurScores.Length - 1)];
		ImageWeightMap[65] = num26;
		int num27 = MenuDefine.amdFsrScores[MathUtils.Instance.Clamp(num13.Value, 0, MenuDefine.amdFsrScores.Length - 1)];
		ImageWeightMap[87] = num27;
		int num28 = MenuDefine.harmonySuperResolutionScores[MathUtils.Instance.Clamp(num14.Value, 0, MenuDefine.harmonySuperResolutionScores.Length - 1)];
		ImageWeightMap[20301] = num28;
		int num29 = MenuDefine.metalFxScores[MathUtils.Instance.Clamp(num15.Value, 0, MenuDefine.metalFxScores.Length - 1)];
		ImageWeightMap[127] = num29;
		int num30 = MenuDefine.bloomScores[MathUtils.Instance.Clamp(num16.Value, 0, MenuDefine.bloomScores.Length - 1)];
		ImageWeightMap[132] = num30;
		int num31 = MenuDefine.npcDensityScores[MathUtils.Instance.Clamp(num17.Value, 0, MenuDefine.npcDensityScores.Length - 1)];
		ImageWeightMap[79] = num31;
		int value = MenuDefine.vegetationDensityScores[MathUtils.Instance.Clamp(num17.Value, 0, MenuDefine.vegetationDensityScores.Length - 1)];
		ImageWeightMap[20035] = value;
		int? num32 = GetDataCacheOrCurValue(EFunction.AnisoLevel).GetValueOrDefault();
		int num33 = MenuDefine.anisotropyScores[MathUtils.Instance.Clamp(num32.Value, 0, MenuDefine.anisotropyScores.Length - 1)];
		ImageWeightMap[20004] = num33;
		int renderDistanceScoreDelta = GetRenderDistanceScoreDelta(isMobilePlatform: true);
		return (int)((float)(num18 + num19 + num20 + num21 + num22 + num23 + num24 + num25 + num26 + num27 + num28 + num29 + num30 + num31 + num33 + renderDistanceScoreDelta) * num2 * num4);
	}

	public float GetLoadPercentage()
	{
		if (Info.Instance.IsMobilePlatform())
		{
			return (float)GetQualitySettingScoreMobilePlatform() * 100f / (float)GameSettingsDeviceRender.Instance.DeviceScore;
		}
		if (Info.Instance.IsPcPlatform())
		{
			int qualitySettingDeltaScorePcPlatform = GetQualitySettingDeltaScorePcPlatform();
			int num = 0;
			EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
			if (recommendQualityLv.HasValue)
			{
				num = (int)recommendQualityLv.Value;
			}
			float num2 = MenuDefine.pcQualityLevelWeights[MathUtils.Instance.Clamp(num, 0, MenuDefine.pcQualityLevelWeights.Length - 1)];
			float num3 = 0.25f * num2;
			float num4 = 60f + (float)qualitySettingDeltaScorePcPlatform * num3;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("deviceWeight", num2);
			buffer[1] = ("deltaScore", qualitySettingDeltaScorePcPlatform);
			buffer[2] = ("scaleFactor", num3);
			buffer[3] = ("finalLoad", num4);
			instance.Info((ELogModule)24, (ELogAuthor)93, "负载条评估", (ReadOnlySpan<(string, object)>)buffer);
			return num4;
		}
		return 0f;
	}

	public GameQualityLoadInfo GetGameQualityLoadInfo()
	{
		float loadPercentage = GetLoadPercentage();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("DeviceScore", GameSettingsDeviceRender.Instance.DeviceScore);
		buffer[1] = ("LoadPercentage", loadPercentage);
		instance.Info((ELogModule)24, (ELogAuthor)41, "图像配置负载信息", (ReadOnlySpan<(string, object)>)buffer);
		loadPercentage = MathUtils.Instance.Clamp(loadPercentage, 0f, 100f);
		if (loadPercentage > 80f)
		{
			return new GameQualityLoadInfo
			{
				Desc = "Text_SettingLoadOver_text",
				Percentage = (int)loadPercentage,
				BarColor = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarRed.SP_BarRed"
			};
		}
		if (loadPercentage > 60f)
		{
			return new GameQualityLoadInfo
			{
				Desc = "Text_SettingLoadLaggy_text",
				Percentage = (int)loadPercentage,
				BarColor = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarOrange.SP_BarOrange"
			};
		}
		return new GameQualityLoadInfo
		{
			Desc = "Text_SettingLoadFluid_text",
			Percentage = (int)loadPercentage,
			BarColor = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarGreen.SP_BarGreen"
		};
	}

	public bool GetGamepadOperationPreferences()
	{
		return LocalStorage.GetGlobal(ELocalStorageGlobalKey.GamepadOperationPreferences, defaultValue: false);
	}

	public void CleanFilterCache()
	{
		FilterSettingValuesCacheInternal = null;
		FilterSettingIdCacheInternal = null;
		FilterChangedMap.Clear();
	}

	public int GetFilterIndexByConfigId(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FilterSetting> configList = ConfigFilterSettingAll.GetConfigList(true);
		if (configList == null)
		{
			return 0;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			FilterSetting val = configList[i];
			if (id == val.Id)
			{
				return i;
			}
		}
		return 0;
	}

	public int? GetDataCacheOrCurValue(EFunction id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (TempDataCache.TryGetValue(id, out var value))
		{
			return (int)value;
		}
		if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			Nullable initValue = GameSettingsManager.Instance.GetInitValue(id, isLog: false);
			if (initValue.HasValue)
			{
				return initValue.Value.Match<int>((Func<int, int>)((int i) => i), (Func<float, int>)((float f) => (int)f), (Func<double, int>)((double d) => (int)d));
			}
		}
		return GameSettingsManager.Instance.GetCurrentValue(id);
	}

	public float? GetDataCacheOrCurValueFloat(EFunction id)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (TempDataCache.TryGetValue(id, out var value))
		{
			return value;
		}
		if (!GameSettingsManager.Instance.IsGameSettingsAppliedOnOpenLoading)
		{
			Nullable initValue = GameSettingsManager.Instance.GetInitValue(id, isLog: false);
			if (initValue.HasValue)
			{
				return initValue.Value.Match<float>((Func<int, float>)((int i) => i), (Func<float, float>)((float f) => f), (Func<double, float>)((double d) => (float)d));
			}
		}
		if (GameSettingsManager.Instance.IsFloatSetting(id))
		{
			return GameSettingsManager.Instance.GetCurrentValueFloat(id);
		}
		return GameSettingsManager.Instance.GetCurrentValue(id);
	}

	public bool IsDataCacheContains(EFunction id)
	{
		return TempDataCache.ContainsKey(id);
	}

	public bool HasDataCache()
	{
		return TempDataCache.Count > 0;
	}

	public void AddDataToTempCache(EFunction id, float value)
	{
		if (TempDataCache.ContainsKey(id))
		{
			TempDataCache[id] = value;
		}
		else
		{
			TempDataCache.Add(id, value);
		}
		EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, id);
	}

	public void AddDataToTempOrSetValue(EFunction id, int value)
	{
		MenuData? menuDataByFunctionId = GetMenuDataByFunctionId((int)id);
		if (menuDataByFunctionId != null && menuDataByFunctionId.IsDataCache)
		{
			AddDataToTempCache(id, value);
		}
		else
		{
			GameSettingsManager.Instance.HandleValueChange(id, value, EGameSettingsApplyReason.WhenUi);
		}
	}

	public void InitDataCache()
	{
		TempDataCache.Clear();
	}

	[AsyncStateMachine(typeof(_003CApplyDataCache_003Ed__73))]
	public UniTask<int> ApplyDataCache()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyDataCache_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyDataCache_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetFilterConfigIdByIndex(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FilterSetting> configList = ConfigFilterSettingAll.GetConfigList(true);
		if (configList == null)
		{
			return 1;
		}
		if (index >= 0 && index < configList.Count)
		{
			FilterSetting val = configList[index];
			return val.Id;
		}
		return 1;
	}

	public string[] GetTopLoadImpactSettings(int maxItems = 4)
	{
		if (ImageWeightMap == null || ImageWeightMap.Count == 0)
		{
			return new string[0];
		}
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(ImageWeightMap.Count);
		foreach (KeyValuePair<int, int> item in ImageWeightMap)
		{
			int num = list.Count;
			while (num > 0 && list[num - 1].Value < item.Value)
			{
				num--;
			}
			list.Insert(num, item);
		}
		int num2 = Math.Min(Math.Max(maxItems, 0), list.Count);
		string[] array = new string[num2];
		for (int i = 0; i < num2; i++)
		{
			KeyValuePair<int, int> keyValuePair = list[i];
			if (MenuDataFunctionMap.TryGetValue((EFunction)keyValuePair.Key, out MenuData value) && value != null)
			{
				array[i] = value.FunctionName;
			}
			else
			{
				array[i] = "";
			}
		}
		return array;
	}

	public static MenuModel GetOrCreateInstance()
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
		_Instance = new MenuModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MenuModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
