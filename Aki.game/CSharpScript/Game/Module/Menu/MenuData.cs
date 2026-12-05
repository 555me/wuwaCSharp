using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu;

public class MenuData
{
	private MenuConfig MetaConfig;

	private (int DeviceId, string[] Names, int[] Values)? TestImageQualityOptions;

	private bool IsDetailTextVisible;

	private readonly Dictionary<EFunction, int[]> OtherFunctionTargetDisableValueCache = new Dictionary<EFunction, int[]>();

	public int ConfigId => MetaConfig.Id;

	public int SubType => MetaConfig.SubType;

	public string SubName => MetaConfig.SubName;

	public virtual string FunctionName => MetaConfig.Name;

	public int FunctionSort => MetaConfig.FunctionSort;

	public int SubSort => MetaConfig.SubSort;

	public EFunction FunctionId => (EFunction)MetaConfig.FunctionId;

	public bool NeedScale => MetaConfig.NeedScale;

	public ESetType SetType => (ESetType)MetaConfig.SetType;

	public float[] SliderRange => MetaConfig.SliderRange();

	public float[] SliderRangeDisplay
	{
		get
		{
			if (MetaConfig.SliderRangeDisplayLength > 0)
			{
				return MetaConfig.SliderRangeDisplay();
			}
			return MetaConfig.SliderRange();
		}
	}

	public float SliderDefault => MetaConfig.SliderDefault;

	public int SliderDigits => MetaConfig.Digits;

	public int OptionsDefault => MetaConfig.OptionsDefault;

	public bool BtnDisableTipsEnable => MetaConfig.BtnDisableTipsEnable;

	public bool CanShowInLogin => MetaConfig.CanShowInLogin;

	protected string[] OptionsNameListInternal => GetTestImageQualityOptions()?.Names ?? FilterImageQualityOptions(MetaConfig.OptionsName());

	protected int[] OptionsValueListInternal => GetTestImageQualityOptions()?.Values ?? FilterImageQualityOptions(MetaConfig.OptionsValue());

	public string SubImage => MetaConfig.SubImage;

	public string FunctionImage => MetaConfig.FunctionImage;

	public virtual string ButtonTextId => MetaConfig.ButtonText;

	public string ButtonViewName => MetaConfig.OpenView;

	public int[] RelationFuncIds => MetaConfig.RelationFunction();

	public int[] AffectedValue => MetaConfig.AffectedValue();

	public Dictionary<int, int> AffectedFunction => MetaConfig.AffectedFunction();

	public int[] DisableValue => MetaConfig.DisableValue();

	public int[] DisableFunction => MetaConfig.DisableFunction();

	public string BtnDisableTips => MetaConfig.BtnDisableTips;

	public Dictionary<int, string> ValueTipsMap => MetaConfig.ValueTipsMap();

	public Dictionary<int, int> ClickedTipsMap => MetaConfig.ClickedTipsMap();

	public bool IsDataCache => MetaConfig.IsDataCache;

	public string ClickedTips => MetaConfig.ClickedTips;

	private string DetailTextId => MetaConfig.DetailText;

	public bool CanClickWhenDisable => MetaConfig.CanDisableDetailShow;

	public virtual string[]? CustomTitleArgs => null;

	public virtual bool EnableRedDot => false;

	public IReadOnlyList<string> OptionsNameList => OptionsNameListInternal;

	public IReadOnlyList<int> OptionsValueList => OptionsValueListInternal;

	public MenuData(MenuConfig metaConfig)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		MetaConfig = metaConfig;
	}

	private (int DeviceId, string[] Names, int[] Values)? GetTestImageQualityOptions()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (FunctionId != EFunction.IMAGEQUALITY || !GameSettingsManager.Instance.IsImageQualityUnlockedForTesting())
		{
			return null;
		}
		EGameDeviceType? imageQualityTestDeviceId = GameSettingsDeviceRender.Instance.GetImageQualityTestDeviceId();
		if (!imageQualityTestDeviceId.HasValue)
		{
			return null;
		}
		if (TestImageQualityOptions?.DeviceId != (int?)imageQualityTestDeviceId.Value)
		{
			IReadOnlyList<DeviceRenderFeature> deviceRenderFeatureConfigListByDeviceId = GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)imageQualityTestDeviceId.Value);
			if (deviceRenderFeatureConfigListByDeviceId == null || deviceRenderFeatureConfigListByDeviceId.Count == 0)
			{
				return null;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (DeviceRenderFeature item in deviceRenderFeatureConfigListByDeviceId)
			{
				DeviceRenderFeature current = item;
				hashSet.Add(current.QualityType);
			}
			IReadOnlyList<MenuConfig> menuConfigListByFunctionId = MenuBaseConfig.Instance.GetMenuConfigListByFunctionId(10);
			if (menuConfigListByFunctionId == null)
			{
				return null;
			}
			SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
			foreach (MenuConfig item2 in menuConfigListByFunctionId)
			{
				MenuConfig current2 = item2;
				string[] array = current2.OptionsName();
				int[] array2 = current2.OptionsValue();
				for (int i = 0; i < array2.Length; i++)
				{
					if (hashSet.Contains(array2[i]) && i < array.Length)
					{
						sortedDictionary[array2[i]] = array[i];
					}
				}
			}
			if (sortedDictionary.Count == 0)
			{
				return null;
			}
			string[] array3 = new string[sortedDictionary.Count];
			int[] array4 = new int[sortedDictionary.Count];
			int num = 0;
			foreach (KeyValuePair<int, string> item3 in sortedDictionary)
			{
				array4[num] = item3.Key;
				array3[num] = item3.Value;
				num++;
			}
			TestImageQualityOptions = ((int)imageQualityTestDeviceId.Value, array3, array4);
		}
		return TestImageQualityOptions;
	}

	private T[] FilterImageQualityOptions<T>(T[] list)
	{
		int? num;
		if (FunctionId == EFunction.IMAGEQUALITY)
		{
			EGameQualitySettingLevel? maxQualityLevelByResourceTier = GameSettingsManager.Instance.GetMaxQualityLevelByResourceTier();
			num = ((!maxQualityLevelByResourceTier.HasValue) ? ((int?)null) : new int?((int)maxQualityLevelByResourceTier.Value));
		}
		else
		{
			if (FunctionId != EFunction.IMAGEDETAIL)
			{
				return list;
			}
			num = GameSettingsManager.Instance.GetMaxImageDetailByResourceTier();
		}
		if (!num.HasValue)
		{
			return list;
		}
		int[] array = MetaConfig.OptionsValue();
		List<T> list2 = new List<T>(list.Length);
		for (int i = 0; i < list.Length; i++)
		{
			if (i < array.Length && array[i] <= num.Value)
			{
				list2.Add(list[i]);
			}
		}
		return list2.ToArray();
	}

	public bool GetEnable()
	{
		if (FunctionId == EFunction.MobileGamepadMode)
		{
			MenuModel instance = MenuModel.Instance;
			if (instance == null)
			{
				return false;
			}
			return instance.GetDataCacheOrCurValue(EFunction.MobileGamepadMode) == 1;
		}
		if (FunctionId == EFunction.Filter)
		{
			MenuModel instance2 = MenuModel.Instance;
			if (instance2 == null)
			{
				return false;
			}
			return instance2.GetDataCacheOrCurValue(EFunction.ImageDisplayMode) == 1;
		}
		if (FunctionId == EFunction.EyeProtection)
		{
			MenuModel instance3 = MenuModel.Instance;
			if (instance3 == null)
			{
				return false;
			}
			return instance3.GetDataCacheOrCurValue(EFunction.ImageDisplayMode) == 2;
		}
		if (FunctionId == EFunction.HDR)
		{
			return UKuroGISystem.CheckWindowsSupportHDR();
		}
		if (CheckIsDisableFunctionInInstance())
		{
			return false;
		}
		foreach (KeyValuePair<EFunction, int[]> item in OtherFunctionTargetDisableValueCache)
		{
			EFunction key = item.Key;
			int[] value = item.Value;
			float? num = MenuModel.Instance?.GetDataCacheOrCurValueFloat(key);
			if (num.HasValue && ContainsConfiguredValue(value, num.Value))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckIsDisableFunctionInInstance()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return false;
		}
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instanceId);
		if (!val.HasValue)
		{
			return false;
		}
		EFunction[] value = null;
		InstanceDungeon value2 = val.Value;
		if (value2.InstSubType != 12)
		{
			Dictionary<EDungeonSubType, EFunction[]> disableSettingsInstMap = MenuDefineInstSettings.disableSettingsInstMap;
			value2 = val.Value;
			disableSettingsInstMap.TryGetValue((EDungeonSubType)value2.InstSubType, out value);
		}
		else
		{
			Dictionary<EWorldDungeonSubType, EFunction[]> disableSettingsWorldInstMap = MenuDefineInstSettings.disableSettingsWorldInstMap;
			value2 = val.Value;
			disableSettingsWorldInstMap.TryGetValue((EWorldDungeonSubType)value2.WorldDungeonSubType, out value);
		}
		if (value == null)
		{
			return false;
		}
		return Array.IndexOf(value, FunctionId) >= 0;
	}

	public virtual void OnRefresh()
	{
	}

	public virtual bool GetButtonEnable()
	{
		return true;
	}

	public void CacheDisableState(EFunction targetFunction, int[] targetValues)
	{
		OtherFunctionTargetDisableValueCache[targetFunction] = targetValues;
	}

	public void ResetDisableStateCache()
	{
		OtherFunctionTargetDisableValueCache.Clear();
	}

	private string? GetDisableOverrideTextForTarget(int targetFunctionId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < MetaConfig.DisableOverrideTextLength; i++)
		{
			Nullable val = MetaConfig.DisableOverrideText(i);
			if (val.HasValue)
			{
				DicIntString value = val.Value;
				if (value.Key == targetFunctionId)
				{
					value = val.Value;
					return value.Value;
				}
			}
		}
		return null;
	}

	public string? GetDisableOverrideText()
	{
		if (GetEnable())
		{
			return null;
		}
		foreach (KeyValuePair<EFunction, int[]> item in OtherFunctionTargetDisableValueCache)
		{
			EFunction key = item.Key;
			int[] value = item.Value;
			float? num = MenuModel.Instance?.GetDataCacheOrCurValueFloat(key);
			if (!num.HasValue || !ContainsConfiguredValue(value, num.Value))
			{
				continue;
			}
			MenuData menuData = MenuModel.Instance?.GetMenuDataByFunctionId((int)key);
			if (menuData != null)
			{
				string disableOverrideTextForTarget = menuData.GetDisableOverrideTextForTarget((int)FunctionId);
				if (disableOverrideTextForTarget != null)
				{
					return disableOverrideTextForTarget;
				}
			}
		}
		return null;
	}

	public bool CanAffectedFunction(float value)
	{
		if (!ContainsConfiguredValue(AffectedValue, value))
		{
			return false;
		}
		return AffectedFunction.Count > 0;
	}

	private static bool ContainsConfiguredValue(int[] configuredValues, float value)
	{
		for (int i = 0; i < configuredValues.Length; i++)
		{
			if ((float)configuredValues[i] == value)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasDisableFunction()
	{
		return DisableFunction.Length != 0;
	}

	public bool HasDetailText()
	{
		string detailTextId = DetailTextId;
		if (string.IsNullOrEmpty(detailTextId))
		{
			return false;
		}
		if (StringUtils.IsBlank(detailTextId))
		{
			return false;
		}
		return true;
	}

	public int GetDetailPopId()
	{
		return MetaConfig.DetailPop;
	}

	public bool ShowHelpBtn()
	{
		if (MetaConfig.DetailPop > 0)
		{
			return true;
		}
		return HasDetailText();
	}

	public string? GetDetailTextId()
	{
		return DetailTextId;
	}

	public void SetDetailTextVisible(bool bVisible)
	{
		IsDetailTextVisible = bVisible;
	}

	public bool GetIsDetailTextVisible()
	{
		return IsDetailTextVisible;
	}

	public bool IsRecommendIndex(int index)
	{
		if (FunctionId == EFunction.IMAGEQUALITY)
		{
			if (MenuModel.Instance.IsImageQualityCustom)
			{
				return false;
			}
			EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
			if (!recommendQualityLv.HasValue)
			{
				return false;
			}
			return Array.IndexOf(OptionsValueListInternal, (int)recommendQualityLv.Value) == index;
		}
		return false;
	}

	public (string, string) GetDetailSpritePath()
	{
		string text = null;
		string text2 = null;
		text = ((GetDetailPopId() > 0) ? "SP_BtnMenuDetailPop" : "SP_BtnMenuDetailText");
		text2 = (CanClickWhenDisable ? text : "SP_BtnMenuDetailLock");
		object obj = ((text == null) ? null : UiResourceConfig.Instance?.GetResourcePath(text));
		string text3 = ((text2 == null) ? null : UiResourceConfig.Instance?.GetResourcePath(text2));
		if (obj == null)
		{
			obj = "";
		}
		return ((string)obj, text3 ?? "");
	}
}
