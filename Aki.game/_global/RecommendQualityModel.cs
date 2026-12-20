using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Model(0)]
public class RecommendQualityModel : ModelBase
{
	public Dictionary<EGameQualityRange, List<EGameQualitySettingLevel>>? QualityRangeMap;

	private List<IRecommendQualityItemData>? QualityList;

	private int RecommendQualityIndex;

	private bool IsFinishRecommendQuality;

	public bool IsNeedApply;

	public EGameQualitySettingLevel NeedApplyQuality = EGameQualitySettingLevel.Middle;

	private static RecommendQualityModel? _Instance;

	public static RecommendQualityModel Instance => _Instance;

	protected override bool OnInit()
	{
		if (CloudGameManager.Instance.IsCloudGame)
		{
			IsFinishRecommendQuality = true;
			EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
			if (!recommendQualityLv.HasValue)
			{
				return false;
			}
			SaveApply(recommendQualityLv.Value);
			return true;
		}
		string consoleModelName = UKuroStaticLibrary.GetConsoleModelName();
		if ((consoleModelName == "PS5" || consoleModelName == "XSS") ? true : false)
		{
			IsFinishRecommendQuality = true;
			return true;
		}
		IsFinishRecommendQuality = LocalStorage.GetGlobal(ELocalStorageGlobalKey.IsFinishRecommendQuality, defaultValue: false);
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public void InitQualityRangeMap()
	{
		QualityRangeMap = new Dictionary<EGameQualityRange, List<EGameQualitySettingLevel>>
		{
			{
				EGameQualityRange.Zero2Two,
				new List<EGameQualitySettingLevel>
				{
					EGameQualitySettingLevel.VeryLow,
					EGameQualitySettingLevel.Low,
					EGameQualitySettingLevel.Middle
				}
			},
			{
				EGameQualityRange.One2Three,
				new List<EGameQualitySettingLevel>
				{
					EGameQualitySettingLevel.Low,
					EGameQualitySettingLevel.Middle,
					EGameQualitySettingLevel.High
				}
			},
			{
				EGameQualityRange.Zero2One,
				new List<EGameQualitySettingLevel>
				{
					EGameQualitySettingLevel.Low,
					EGameQualitySettingLevel.High
				}
			},
			{
				EGameQualityRange.One,
				new List<EGameQualitySettingLevel> { EGameQualitySettingLevel.High }
			},
			{
				EGameQualityRange.Two2Four,
				new List<EGameQualitySettingLevel>
				{
					EGameQualitySettingLevel.Middle,
					EGameQualitySettingLevel.High,
					EGameQualitySettingLevel.VeryHigh
				}
			},
			{
				EGameQualityRange.Three2Five,
				new List<EGameQualitySettingLevel>
				{
					EGameQualitySettingLevel.High,
					EGameQualitySettingLevel.VeryHigh,
					EGameQualitySettingLevel.Highest
				}
			}
		};
	}

	public void InitQualityList()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (QualityRangeMap == null)
		{
			InitQualityRangeMap();
		}
		QualityList = new List<IRecommendQualityItemData>();
		RecommendQualityIndex = 0;
		EGameQualityRange qualityRange = GameSettingsDeviceRender.Instance.GetQualityRange();
		if (QualityRangeMap == null || !QualityRangeMap.TryGetValue(qualityRange, out List<EGameQualitySettingLevel> value))
		{
			return;
		}
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)GameSettingsManager.Instance.ValidApplyConfigMap, EFunction.IMAGEQUALITY);
		object obj;
		MenuConfig valueOrDefault;
		if (!valueOrNull.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = valueOrNull.GetValueOrDefault();
			obj = valueOrDefault.OptionsName();
		}
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		string[] array = (string[])obj;
		object obj2;
		if (!valueOrNull.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = valueOrNull.GetValueOrDefault();
			obj2 = valueOrDefault.OptionsValue();
		}
		if (obj2 == null)
		{
			obj2 = Array.Empty<int>();
		}
		int[] array2 = (int[])obj2;
		EGameQualitySettingLevel? resourceCap = GameSettingsManager.Instance.GetMaxQualityLevelByResourceTier();
		if (resourceCap.HasValue && value.Exists((EGameQualitySettingLevel quality) => quality > resourceCap.Value))
		{
			List<EGameQualitySettingLevel> list = new List<EGameQualitySettingLevel>();
			int[] array3 = array2;
			for (int num = 0; num < array3.Length; num++)
			{
				EGameQualitySettingLevel eGameQualitySettingLevel = (EGameQualitySettingLevel)array3[num];
				if (eGameQualitySettingLevel <= resourceCap.Value && GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(eGameQualitySettingLevel).HasValue)
				{
					list.Add(eGameQualitySettingLevel);
				}
			}
			list.Sort();
			if (list.Count > value.Count)
			{
				list.RemoveRange(0, list.Count - value.Count);
			}
			value = list;
		}
		EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		for (int num2 = 0; num2 < value.Count; num2++)
		{
			EGameQualitySettingLevel eGameQualitySettingLevel2 = value[num2];
			string resourceId = "T_LoginSetQuality" + (int)(eGameQualitySettingLevel2 + 1);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			int num3 = Array.IndexOf(array2, (int)eGameQualitySettingLevel2);
			RecommendQualityItemData recommendQualityItemData = new RecommendQualityItemData
			{
				Quality = eGameQualitySettingLevel2,
				Name = ((num3 >= 0 && num3 < array.Length) ? array[num3] : ((array.Length != 0) ? array[0] : "")),
				IsRecommend = (recommendQualityLv.HasValue && recommendQualityLv.Value == eGameQualitySettingLevel2),
				Bg = (resourcePath ?? "")
			};
			QualityList.Add(recommendQualityItemData);
			if (recommendQualityItemData.IsRecommend)
			{
				RecommendQualityIndex = num2;
			}
		}
	}

	public List<IRecommendQualityItemData> GetQualityList()
	{
		return QualityList ?? new List<IRecommendQualityItemData>();
	}

	public int GetRecommendQualityIndex()
	{
		return RecommendQualityIndex;
	}

	public void SaveApply(EGameQualitySettingLevel quality)
	{
		IsNeedApply = true;
		NeedApplyQuality = quality;
	}

	public void FinishRecommendQualityShow()
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsFinishRecommendQuality, value: true);
	}

	public void CheckOpenRecommendQuality()
	{
		if (IsFinishRecommendQuality || GameSettingsManager.HasImageQualityOrSubSettingLoginOverride())
		{
			UiManager.Instance.CloseView(EUiViewName.CreateCharacterView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RecommendQualityView);
		}
	}

	public static RecommendQualityModel GetOrCreateInstance()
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
		_Instance = new RecommendQualityModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RecommendQualityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
