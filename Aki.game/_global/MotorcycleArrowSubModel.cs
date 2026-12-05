using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

public class MotorcycleArrowSubModel : KscSubModelBase
{
	public const int TRACK_HALF_WIDTH = 500;

	public const int MOTOR_HORIZONTAL_MOVE_LIMIT = 1000;

	private const int ACTIVE_SKILL_ID = 220003;

	public MotorcycleArrowCollectionSelectViewModel ViewModeCollectionSelect;

	public float DelayShowCollectionSelectView;

	public TimerHandle? DelayShowCollectionSelectViewTimer;

	public static readonly string SceneSegmentDtPath = "/Game/Aki/Data/SimpleCombat/3_1Jianjianjian/Scene/DT_KSCSceneSegment.DT_KSCSceneSegment";

	public static readonly string SkillDtPath = "/Game/Aki/Data/SimpleCombat/3_1Jianjianjian/Player/DT_KscSkill.DT_KscSkill";

	public static readonly string EntityDtPath = "/Game/Aki/Data/SimpleCombat/3_1Jianjianjian/Player/DT_KscEntity.DT_KscEntity";

	public readonly Dictionary<int, (FKSCSceneSegmentTableRow, string)> SceneSegmentDataDt = new Dictionary<int, (FKSCSceneSegmentTableRow, string)>();

	public static readonly string BulletDtPath = "/Game/Aki/Data/SimpleCombat/3_1Jianjianjian/DT_KuroBulletData_Jianjianjian.DT_KuroBulletData_Jianjianjian";

	public UDataTable? BulletDataTable;

	public Nullable LevelConfig;

	public Vector PlayerBornPos = Vector.Create(0.0, 0.0, 0.0);

	public Vector PlayerDirect = Vector.Create(0.0, 0.0, 0.0);

	public Vector PlayerRight = Vector.Create(0.0, 0.0, 0.0);

	public Rotator PlayerBornRot = Rotator.Create();

	public int MotorPosZ;

	public int Score;

	public int LevelStartTime;

	public MotorFightRoundInfoNotify? MotorFightRoundInfo;

	public List<MotorFightRoundBuffPb> PendingPlayerBuff = new List<MotorFightRoundBuffPb>();

	public int MotorArrowDropThreshold;

	public bool IsCountDownEnd;

	public bool IsGameOver;

	public List<string> BossIconPathList = new List<string>();

	public MotorcycleArrowGenerate Generate = new MotorcycleArrowGenerate();

	public MotorFightRefreshSubLevelNotify? PendingMotorFightRefreshNotify;

	public int SubLevelIndex;

	public int CurrentSubLevelId;

	public List<int> WaveGroupCount = new List<int>();

	public int CurrentGroupWaveIndex;

	public Nullable SubLevelConfig;

	public bool InLoopSceneSegment;

	public int EndDistance;

	public bool IsInBossBattle;

	public int ActiveBossCount;

	public int BossFightTime;

	public int BossFightStartTime;

	public int BossCreatureDataId;

	public MotorcycleHeadStateManager HeadStateManager = new MotorcycleHeadStateManager();

	public Dictionary<int, MotorFightAttr> MotorPropertyConfigs = new Dictionary<int, MotorFightAttr>();

	public long MotorcycleCreatureDataId;

	public int MotorcycleKscEntityId;

	public AKSC_Entity? MotorcycleKscEntity;

	public int MotorHorizontalMoveDistance;

	public float MotorArrowAccelerateTime;

	public int MotorRollRot;

	public float MotorArrowDecelerateTime;

	public int MotorArrowCurSpeed;

	public int AudioEventHandle;

	private MotorcycleArrowBattleSkillData? MotorcycleArrowBattleSkillData;

	public MotorcycleArrowSubModel()
	{
		ViewModeCollectionSelect = MotorcycleArrowCollectionSelectViewModel.Create(this);
	}

	public override string GetSkillDtPath()
	{
		return SkillDtPath;
	}

	public override string GetEntityDtPath()
	{
		return EntityDtPath;
	}

	public string SceneSegmentDtPathMethod()
	{
		return SceneSegmentDtPath;
	}

	public void SetMotorcycleKscEntity(AKSC_Entity entity)
	{
		MotorcycleKscEntity = entity;
		MotorcycleKscEntityId = entity.EntityId_;
	}

	public MotorcycleArrowBattleSkillData GetMotorcycleArrowBattleSkillData()
	{
		if (MotorcycleArrowBattleSkillData == null)
		{
			MotorcycleArrowBattleSkillData = new MotorcycleArrowBattleSkillData(220003);
			MotorcycleArrowBattleSkillData.InitData("载具漂移");
		}
		return MotorcycleArrowBattleSkillData;
	}

	protected override bool OnInit()
	{
		HeadStateManager.Init();
		return true;
	}

	protected override bool OnClear()
	{
		SubLevelIndex = 0;
		CurrentGroupWaveIndex = 0;
		LevelConfig = null;
		SceneSegmentDataDt.Clear();
		Generate.Clear();
		HeadStateManager.Clear();
		MotorcycleCreatureDataId = 0L;
		MotorcycleKscEntityId = 0;
		MotorcycleKscEntity = null;
		Score = 0;
		LevelStartTime = 0;
		MotorFightRoundInfo = null;
		WaveGroupCount.Clear();
		PendingMotorFightRefreshNotify = null;
		MotorPropertyConfigs.Clear();
		MotorHorizontalMoveDistance = 0;
		BossFightTime = 0;
		IsInBossBattle = false;
		ActiveBossCount = 0;
		InLoopSceneSegment = false;
		SubLevelConfig = null;
		CurrentSubLevelId = 0;
		EndDistance = 0;
		BossCreatureDataId = 0;
		ViewModeCollectionSelect.Clear();
		MotorcycleArrowBattleSkillData?.Clear();
		MotorcycleArrowBattleSkillData = null;
		MotorRollRot = 0;
		IsCountDownEnd = false;
		IsGameOver = false;
		PendingPlayerBuff.Clear();
		BossIconPathList.Clear();
		DelayShowCollectionSelectViewTimer = null;
		MotorArrowCurSpeed = 0;
		AudioEventHandle = 0;
		return true;
	}
}
