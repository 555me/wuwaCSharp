using System;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public class MechaRangedCollectConfig : IStaticVariableResetter
{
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

	public static EMechaRangedCollectConfigLoadState LoadState { get; private set; }

	public static bool IsDataAssetReady => false;

	public static long DefaultEffectBuffId => 71011007001L;

	public static float BatchRangedCollectRadius => 5000f;

	public static int BatchRangedCollectMaxCount => 15;

	public static string CollectBulletRowName => "200300046";

	public static RangedCollectOutboundMoveParams OutboundMoveParams => new RangedCollectOutboundMoveParams(4000f, 500f, 6000f, 150f);

	public static RangedCollectReturnMoveParams ReturnMoveParams => new RangedCollectReturnMoveParams(4000f, 500f, 6000f, 150f, 10000f);

	static MechaRangedCollectConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LoadState = EMechaRangedCollectConfigLoadState.NotStarted;
	}

	public static void ResetStaticDefaultValue()
	{
		LoadState = EMechaRangedCollectConfigLoadState.NotStarted;
	}

	public static void Preload()
	{
		LoadState = EMechaRangedCollectConfigLoadState.Failed;
	}

	public static int GetSkillIdForRelease()
	{
		return 71014601;
	}
}
