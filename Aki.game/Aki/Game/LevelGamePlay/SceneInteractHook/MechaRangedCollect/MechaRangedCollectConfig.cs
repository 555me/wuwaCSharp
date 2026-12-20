using System;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.EMechaMd10011.Data;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public class MechaRangedCollectConfig : IStaticVariableResetter
{
	private const string CONFIG_ASSET_PATH = "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig";

	private const int DEFAULT_SKILL_ID = 71014601;

	private const long DEFAULT_EFFECT_BUFF_ID = 71011007001L;

	private const float DEFAULT_BATCH_RANGED_COLLECT_RADIUS = 5000f;

	private const int DEFAULT_BATCH_RANGED_COLLECT_MAX_COUNT = 15;

	private const string DEFAULT_COLLECT_BULLET_ROW_NAME = "200300046";

	private const float DEFAULT_OUTBOUND_INITIAL_SPEED = 4000f;

	private const float DEFAULT_OUTBOUND_ACCELERATION = 500f;

	private const float DEFAULT_OUTBOUND_MAX_SPEED = 6000f;

	private const float DEFAULT_OUTBOUND_CAPTURE_DISTANCE = 150f;

	private const float DEFAULT_RETURN_INITIAL_SPEED = 4000f;

	private const float DEFAULT_RETURN_ACCELERATION = 500f;

	private const float DEFAULT_RETURN_MAX_SPEED = 6000f;

	private const float DEFAULT_RETURN_CAPTURE_DISTANCE = 150f;

	private const float DEFAULT_RETURN_DISTANCE_LIMIT = 10000f;

	private static BP_Mecha_RangedCollectConfig_C? DataAsset;

	private static int LoadGeneration;

	private static int? ResolvedSkillId;

	public static EMechaRangedCollectConfigLoadState LoadState { get; private set; }

	public static bool IsDataAssetReady
	{
		get
		{
			if (LoadState == EMechaRangedCollectConfigLoadState.Loaded)
			{
				BP_Mecha_RangedCollectConfig_C? dataAsset = DataAsset;
				if (dataAsset == null)
				{
					return false;
				}
				return ((UnrealObject)dataAsset).IsValid();
			}
			return false;
		}
	}

	public static long DefaultEffectBuffId => ReadPositive(GetSetting()?.DefaultEffectBuffId, 71011007001L);

	public static float BatchRangedCollectRadius => ReadPositive(GetSetting()?.BatchRangedCollectRadius, 5000f);

	public static int BatchRangedCollectMaxCount => ReadPositive(GetSetting()?.BatchRangedCollectMaxCount, 15);

	public static string CollectBulletRowName
	{
		get
		{
			string text = GetSetting()?.CollectBulletRowName;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return "200300046";
		}
	}

	public static RangedCollectOutboundMoveParams OutboundMoveParams
	{
		get
		{
			BP_Mecha_RangedCollectConfig_C setting = GetSetting();
			return new RangedCollectOutboundMoveParams(ReadNonNegative(setting?.RangedCollectOutboundInitialSpeed, 4000f), ReadPositive(setting?.RangedCollectOutboundAcceleration, 500f), ReadPositive(setting?.RangedCollectOutboundMaxSpeed, 6000f), ReadPositive(setting?.RangedCollectOutboundCaptureDistance, 150f));
		}
	}

	public static RangedCollectReturnMoveParams ReturnMoveParams
	{
		get
		{
			BP_Mecha_RangedCollectConfig_C setting = GetSetting();
			return new RangedCollectReturnMoveParams(ReadPositive(setting?.RangedCollectReturnInitialSpeed, 4000f), ReadPositive(setting?.RangedCollectReturnAcceleration, 500f), ReadPositive(setting?.RangedCollectReturnMaxSpeed, 6000f), ReadPositive(setting?.RangedCollectReturnCaptureDistance, 150f), ReadPositive(setting?.RangedCollectReturnDistanceLimit, 10000f));
		}
	}

	static MechaRangedCollectConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		DataAsset = null;
		LoadGeneration = 0;
		LoadState = EMechaRangedCollectConfigLoadState.NotStarted;
		ResolvedSkillId = null;
	}

	public static void ResetStaticDefaultValue()
	{
		DataAsset = null;
		LoadGeneration++;
		LoadState = EMechaRangedCollectConfigLoadState.NotStarted;
		ResolvedSkillId = null;
	}

	public static void Preload()
	{
		EMechaRangedCollectConfigLoadState loadState = LoadState;
		if ((uint)(loadState - 1) <= 1u)
		{
			return;
		}
		int generation = ++LoadGeneration;
		LoadState = EMechaRangedCollectConfigLoadState.Loading;
		ResourceSystem.Instance.LoadAsync<BP_Mecha_RangedCollectConfig_C>("/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig", (Action<BP_Mecha_RangedCollectConfig_C, string>)((BP_Mecha_RangedCollectConfig_C? asset, string _) =>
		{
			if (generation == LoadGeneration)
			{
				if (asset != null && ((UnrealObject)asset).IsValid())
				{
					DataAsset = asset;
					LoadState = EMechaRangedCollectConfigLoadState.Loaded;
					LogSkillIdMismatchIfNeeded();
					Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] DA配置加载成功", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig")));
				}
				else
				{
					DataAsset = null;
					LoadState = EMechaRangedCollectConfigLoadState.Failed;
					Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] DA配置异步加载失败,技能释放时将同步重试", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig")));
				}
			}
		}), 100, "js_undefined");
	}

	public static int GetSkillIdForRelease()
	{
		if (ResolvedSkillId.HasValue)
		{
			return ResolvedSkillId.Value;
		}
		EnsureLoadedSynchronouslyForRelease();
		ResolvedSkillId = ReadPositive(GetSetting()?.SkillId, 71014601);
		return ResolvedSkillId.Value;
	}

	private static void EnsureLoadedSynchronouslyForRelease()
	{
		if (!IsDataAssetReady)
		{
			EMechaRangedCollectConfigLoadState loadState = LoadState;
			LoadGeneration++;
			BP_Mecha_RangedCollectConfig_C bP_Mecha_RangedCollectConfig_C = ResourceSystem.Instance.Load<BP_Mecha_RangedCollectConfig_C>("/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig", "js_undefined");
			if (bP_Mecha_RangedCollectConfig_C != null && ((UnrealObject)bP_Mecha_RangedCollectConfig_C).IsValid())
			{
				DataAsset = bP_Mecha_RangedCollectConfig_C;
				LoadState = EMechaRangedCollectConfigLoadState.Loaded;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PreviousLoadState", loadState);
				buffer[1] = ("Path", "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig");
				instance.Warn((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 技能释放时同步加载DA配置成功", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				DataAsset = null;
				LoadState = EMechaRangedCollectConfigLoadState.Failed;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("PreviousLoadState", loadState);
				buffer2[1] = ("DefaultSkillId", 71014601);
				buffer2[2] = ("Path", "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/DA_Mecha_RangedCollectConfig.DA_Mecha_RangedCollectConfig");
				instance2.Error((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 技能释放时同步加载DA配置失败,本次技能使用非DA默认配置", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	private static BP_Mecha_RangedCollectConfig_C? GetSetting()
	{
		if (!IsDataAssetReady)
		{
			return null;
		}
		return DataAsset;
	}

	private static void LogSkillIdMismatchIfNeeded()
	{
		if (ResolvedSkillId.HasValue)
		{
			int num = ReadPositive(DataAsset?.SkillId, 71014601);
			if (num != ResolvedSkillId.Value)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ResolvedSkillId", ResolvedSkillId.Value);
				buffer[1] = ("DataAssetSkillId", num);
				buffer[2] = ("LoadGeneration", LoadGeneration);
				instance.Warn((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] DA技能Id与当前生命周期已注册技能Id不一致,继续使用已注册值", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private static int ReadPositive(int? value, int defaultValue)
	{
		if (!value.HasValue || value.GetValueOrDefault() <= 0)
		{
			return defaultValue;
		}
		return value.Value;
	}

	private static long ReadPositive(long? value, long defaultValue)
	{
		if (!value.HasValue || value.GetValueOrDefault() <= 0)
		{
			return defaultValue;
		}
		return value.Value;
	}

	private static float ReadPositive(float? value, float defaultValue)
	{
		if (!value.HasValue || !float.IsFinite(value.Value) || !(value.Value > 0f))
		{
			return defaultValue;
		}
		return value.Value;
	}

	private static float ReadNonNegative(float? value, float defaultValue)
	{
		if (!value.HasValue || !float.IsFinite(value.Value) || !(value.Value >= 0f))
		{
			return defaultValue;
		}
		return value.Value;
	}
}
