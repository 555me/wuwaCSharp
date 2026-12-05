using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;

[Config(0)]
public class CommonConfig : ConfigBase
{
	private IReadOnlySet<string>? UiModelEffectReflectionBlacklist;

	private static CommonConfig? _Instance;

	public static CommonConfig Instance => _Instance;

	public int? GetSelectablePropItemTickMaxTime()
	{
		return ConfigCommonParamById.GetIntConfig("additem_accumulate_initialtime");
	}

	public int? GetSelectablePropItemTickMinTime()
	{
		return ConfigCommonParamById.GetIntConfig("additem_accumulate_mintime");
	}

	public int? GetSelectablePropItemTickIntervalTime()
	{
		return ConfigCommonParamById.GetIntConfig("additem_accumulate_deltaspeed");
	}

	public float? GetAutoAttachVelocityTime()
	{
		return ConfigCommonParamById.GetFloatConfig("AutoAttachVelocityTime");
	}

	public float? GetAutoAttachInertiaTime()
	{
		return ConfigCommonParamById.GetFloatConfig("AutoAttachInertiaTime");
	}

	public string? GetNetGoodSprite()
	{
		return ConfigCommonParamById.GetStringConfig("NetGood");
	}

	public string? GetNetMiddleSprite()
	{
		return ConfigCommonParamById.GetStringConfig("NetMiddle");
	}

	public string? GetNetBadSprite()
	{
		return ConfigCommonParamById.GetStringConfig("NetBad");
	}

	public string? GetNetGoodSpriteMobile()
	{
		return ConfigCommonParamById.GetStringConfig("NetGoodMobile");
	}

	public string? GetNetMiddleSpriteMobile()
	{
		return ConfigCommonParamById.GetStringConfig("NetMiddleMobile");
	}

	public string? GetNetBadSpriteMobile()
	{
		return ConfigCommonParamById.GetStringConfig("NetBadMobile");
	}

	public List<QualityInfo>? GetItemQualityList()
	{
		List<QualityInfo> list = ConfigCommon.ToList<QualityInfo>(ConfigQualityInfoAll.GetConfigList(true));
		list?.Sort((QualityInfo a, QualityInfo b) => a.Id - b.Id);
		return list;
	}

	public Nullable GetItemQualityById(int id)
	{
		return ConfigQualityInfoById.GetConfig(id, true);
	}

	public string? GetItemQualityValueByParam(Nullable config, Nullable param)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!config.HasValue)
		{
			return null;
		}
		QualityInfo value;
		switch (param)
		{
		case (EQualityIconType)0L:
			value = config.Value;
			return value.BackgroundSprite;
		case (EQualityIconType)1L:
			value = config.Value;
			return value.VerticalGradientSprite;
		case (EQualityIconType)2L:
			value = config.Value;
			return value.TipsSprite;
		case (EQualityIconType)3L:
			value = config.Value;
			return value.MediumItemGridQualitySpritePath;
		case (EQualityIconType)4L:
			value = config.Value;
			return value.TypeAGridQualitySpritePath;
		default:
			return null;
		}
	}

	public Nullable GetElementConfig(int elementId)
	{
		return ConfigElementInfoById.GetConfig(elementId, true);
	}

	public Nullable GetLongPressConfig(int configId)
	{
		return ConfigLongPressConfigById.GetConfig(configId, true);
	}

	public string? GetDebugGmViewPath(EUiViewName name)
	{
		if (name == EUiViewName.GmView)
		{
			if (Info.Instance.IsInTouch())
			{
				return ConfigCommonParamById.GetStringConfig("GmViewPath");
			}
			return ConfigCommonParamById.GetStringConfig("GmPcViewPath");
		}
		if (name == EUiViewName.LoginDebugView)
		{
			if (Info.Instance.IsInTouch())
			{
				return ConfigCommonParamById.GetStringConfig("GmLoginViewPath");
			}
			return ConfigCommonParamById.GetStringConfig("GmPcLoginViewPath");
		}
		return null;
	}

	public int? GetNewMailGap()
	{
		return ConfigCommonParamById.GetIntConfig("NewMailGap");
	}

	public int? GetPingUnChangeValue()
	{
		return ConfigCommonParamById.GetIntConfig("PingUnChangeValue");
	}

	public bool? GetBetaBlockRecharge()
	{
		return ConfigCommonParamById.GetBoolConfig("BlockPay");
	}

	public bool? GetPioneerFlag()
	{
		return ConfigCommonParamById.GetBoolConfig("PioneerFlag");
	}

	public int? GetShareGap()
	{
		return ConfigCommonParamById.GetIntConfig("ShareGap");
	}

	public IReadOnlyList<int>? GetIosReviewShieldMenuArray()
	{
		return ConfigCommonParamById.GetIntArrayConfig("BlockOnIosCheckServer");
	}

	public string? GetKoShopRuleUrl()
	{
		return ConfigCommonParamById.GetStringConfig("KoShopRuleUrl");
	}

	public string? GetJaShopRuleUrl()
	{
		return ConfigCommonParamById.GetStringConfig("JaShopRuleUrl");
	}

	public int? GetReviewCd()
	{
		return ConfigCommonParamById.GetIntConfig("ReviewCd");
	}

	public int? OpenReviewDelay()
	{
		return ConfigCommonParamById.GetIntConfig("OpenReviewDelay");
	}

	public float GetPlayPointTrackRange()
	{
		return ConfigCommonParamById.GetFloatConfig("PlayPointTrackExtraRadius").GetValueOrDefault();
	}

	public int GetDiceItemId()
	{
		return ConfigCommonParamById.GetIntConfig("DangoMonopolyDiceItemId").GetValueOrDefault();
	}

	public IReadOnlyList<float> GetDangoMonopolyRangeSpeed()
	{
		return ConfigCommonParamById.GetFloatArrayConfig("DangoMonopolySpeed") ?? new _003C_003Ez__ReadOnlyArray<float>(new float[2] { 1f, 2f });
	}

	public int GetAutoOpenNoticePatchSize()
	{
		return ConfigCommonParamById.GetIntConfig("AutoOpenNotifyPatchSize").GetValueOrDefault();
	}

	public string GetGameIntroductionUrl()
	{
		return ConfigCommonParamById.GetStringConfig("GameIntroductionUrl") ?? string.Empty;
	}

	public string GetGameIntroductionGlobalUrl()
	{
		return ConfigCommonParamById.GetStringConfig("GameIntroductionGlobalUrl") ?? string.Empty;
	}

	public string GetGuideMainlandLinkUrl()
	{
		return ConfigCommonParamById.GetStringConfig("GuideMainlandLink") ?? string.Empty;
	}

	public string GetGuideOverseaLinkUrl()
	{
		return ConfigCommonParamById.GetStringConfig("GuideOverseaLink") ?? string.Empty;
	}

	public IReadOnlyList<float> GetPhantomArenaBattleSpeed()
	{
		return ConfigCommonParamById.GetFloatArrayConfig("PhantomArenaBattleSpeed") ?? new _003C_003Ez__ReadOnlyArray<float>(new float[3] { 1f, 1.5f, 2f });
	}

	public int GetGiftMaxNineNineNine()
	{
		return ConfigCommonParamById.GetIntConfig("GiftMaxNineNineNine").GetValueOrDefault();
	}

	public IReadOnlyList<string> GetPioneerPkgIdList()
	{
		return ConfigCommonParamById.GetStringArrayConfig("PioneerPkgIdList");
	}

	public int GetGachaJumpShopTabId()
	{
		return ConfigCommonParamById.GetIntConfig("GachaJumpShopTabId").GetValueOrDefault();
	}

	public IReadOnlySet<string> GetUiModelEffectReflectionBlacklist()
	{
		return UiModelEffectReflectionBlacklist ?? (UiModelEffectReflectionBlacklist = new HashSet<string>(ConfigCommonParamById.GetStringArrayConfig("UiModelEffectReflectionBlacklist") ?? Array.Empty<string>()));
	}

	public IReadOnlyList<string> GetPanoramicUiDeferWhiteList()
	{
		return ConfigCommonParamById.GetStringArrayConfig("PanoramicUiDeferWhiteList") ?? Array.Empty<string>();
	}

	public int GetConsoleParallelPackageGap()
	{
		return ConfigCommonParamById.GetIntConfig("ConsoleParallelPackageGap").GetValueOrDefault();
	}

	public static CommonConfig GetOrCreateInstance()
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
		_Instance = new CommonConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
