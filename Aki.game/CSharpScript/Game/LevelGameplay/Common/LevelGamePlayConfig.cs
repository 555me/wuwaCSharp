using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.Common;

[Config(0)]
public class LevelGamePlayConfig : ConfigBase
{
	private Dictionary<int, GamePlayScan>? ScanInfoCache;

	public int ScanMaxDistance;

	public int ScanShowInteractionEffectMaxDistance;

	public int ScanDetectConcealedDistance;

	public int InteractInputCacheTime;

	public int GenExtraGuideEffectMaxDist;

	public int GenExtraGuideEffectMinDist;

	public int ExtraGuideEffectRaiseDist;

	private static LevelGamePlayConfig? _Instance;

	public static LevelGamePlayConfig Instance => _Instance;

	protected override bool OnInit()
	{
		ScanInfoCache = new Dictionary<int, GamePlayScan>();
		ScanMaxDistance = ConfigCommonParamById.GetIntConfig("scan_max_distance").GetValueOrDefault();
		ScanShowInteractionEffectMaxDistance = ConfigCommonParamById.GetIntConfig("scan_interaction_effect_max_distance").GetValueOrDefault();
		ScanDetectConcealedDistance = ConfigCommonParamById.GetIntConfig("scan_detect_concealed_distance").GetValueOrDefault();
		InteractInputCacheTime = ConfigCommonParamById.GetIntConfig("interact_input_cache_time").GetValueOrDefault();
		GenExtraGuideEffectMaxDist = ConfigCommonParamById.GetIntConfig("MaxNavigateToGuideEffectDist").GetValueOrDefault();
		GenExtraGuideEffectMinDist = ConfigCommonParamById.GetIntConfig("MinNavigateToGuideEffectDist").GetValueOrDefault();
		ExtraGuideEffectRaiseDist = ConfigCommonParamById.GetIntConfig("GuideEffectRaiseDist").GetValueOrDefault();
		return true;
	}

	protected override bool OnClear()
	{
		ScanInfoCache = null;
		return true;
	}

	public Nullable GetScanInfoById(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		GamePlayScan value = default;
		Dictionary<int, GamePlayScan>? scanInfoCache = ScanInfoCache;
		if (scanInfoCache != null && scanInfoCache.TryGetValue(id, out value))
		{
			return value;
		}
		Nullable config = ConfigGamePlayScanByUid.GetConfig(id, true);
		if (config.HasValue)
		{
			value = config.Value;
			ScanInfoCache[id] = value;
		}
		return value;
	}

	public static LevelGamePlayConfig GetOrCreateInstance()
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
		_Instance = new LevelGamePlayConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelGamePlayConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
