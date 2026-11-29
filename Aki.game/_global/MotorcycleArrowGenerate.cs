using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.LevelGamePlay.Common;
using Google.Protobuf;
using UnrealEngine;

public class MotorcycleArrowGenerate
{
	private enum EBornTrack
	{
		Left,
		Right,
		Middle
	}

	private const float DIVIDED_TEN_THOUSAND = 0.0001f;

	public List<GenerateGroup> GenerateGroupList = new List<GenerateGroup>();

	public int CurGenerateGroupIndex;

	public Vector BornPos = Vector.Create(0.0, 0.0, 0.0);

	public Rotator BornRotation = Rotator.Create(0f, 0f, 0f);

	public Vector RightDirection = Vector.Create(0.0, 0.0, 0.0);

	public Vector ForwardDirection = Vector.Create(0.0, 0.0, 0.0);

	public Dictionary<long, GenerateGroup> EntityMap = new Dictionary<long, GenerateGroup>();

	public bool IsStartGenerate;

	public float EndDistance;

	public Dictionary<int, Vector> EntityDeadLocationMap = new Dictionary<int, Vector>();

	public Dictionary<long, IDropData> DropBuffGateMap = new Dictionary<long, IDropData>();

	public readonly Dictionary<long, int> CreatureIdToSplineId = new Dictionary<long, int>();

	public Dictionary<long, IBuffGateDesc> BuffGateDescInfoMap = new Dictionary<long, IBuffGateDesc>();

	public HashSet<int> WaitCollectionSelect = new HashSet<int>();

	public bool WaitToNextSubLevel;

	public HashSet<int> BuffGateBornGroup = new HashSet<int>();

	private int Uid = 1;

	public MotorcycleArrowSubController SubController => (MotorcycleArrowSubController)KuroSimpleCombatController.Instance.CurSubController;

	public MotorcycleArrowSubModel SubModel => SubController.GetModel();

	public void SetBornRotation(float pitch, float yaw, float roll)
	{
		BornRotation.Set(pitch, yaw, roll);
		BornRotation.Quaternion((Quat)null).RotateVector(Vector.ForwardVectorProxy, ForwardDirection);
		BornRotation.Quaternion((Quat)null).RotateVector(Vector.RightVectorProxy, RightDirection);
	}

	public int GetSpawnUid()
	{
		Uid += 2;
		return Uid;
	}

	public void Clear()
	{
		GenerateGroupList.Clear();
		CurGenerateGroupIndex = 0;
		EntityMap.Clear();
		BuffGateDescInfoMap.Clear();
		DropBuffGateMap.Clear();
		EntityDeadLocationMap.Clear();
		WaitCollectionSelect.Clear();
		WaitToNextSubLevel = false;
		BuffGateBornGroup.Clear();
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			UKSC_SceneMovement sceneMovement = kscWorld.SceneMovement;
			if (sceneMovement != null)
			{
				((FScriptDelegate)sceneMovement.OnSceneMoveThreshold).Unbind();
			}
		}
		StopGenerate();
	}

	public bool IsGenerateFinish()
	{
		return CurGenerateGroupIndex >= GenerateGroupList.Count;
	}

	public bool IsFinish()
	{
		if (IsGenerateFinish())
		{
			return EntityMap.Count == 0;
		}
		return false;
	}

	public GenerateGroup? GetLastGenerateGroup()
	{
		if (GenerateGroupList.Count <= 0)
		{
			return null;
		}
		return GenerateGroupList[GenerateGroupList.Count - 1];
	}

	public float? GetStartDistance()
	{
		if (GenerateGroupList.Count <= 0)
		{
			return null;
		}
		return GenerateGroupList[0].GroupStartDistance;
	}

	public GenerateGroup CreateGenerateGroup()
	{
		GenerateGroup generateGroup = new GenerateGroup();
		GenerateGroupList.Add(generateGroup);
		return generateGroup;
	}

	private void UpdateNextGenerateDistance(UKSC_SceneMovement sceneMovement)
	{
		GenerateGroup generateGroup = GenerateGroupList[CurGenerateGroupIndex];
		float moveDistanceThreshold = generateGroup.GenerateList[generateGroup.CurGenerateIndex].BornDistance + generateGroup.GroupStartDistance;
		sceneMovement.MoveDistanceThreshold = moveDistanceThreshold;
	}

	public void StartGenerate()
	{
		if (!IsStartGenerate && !IsGenerateFinish())
		{
			IsStartGenerate = true;
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			UKSC_SceneMovement val = ((kscWorld != null) ? kscWorld.SceneMovement : null);
			if (val == null)
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]场景移动组件为空", default(ReadOnlySpan<(string, object)>));
				return;
			}
			val.OnSceneMoveThreshold.Bind((Action)OnSceneMoveThreshold);
			UpdateNextGenerateDistance(val);
			NotifyFightRefreshNextWaveGroup();
		}
	}

	public void StopGenerate()
	{
		if (!IsStartGenerate)
		{
			return;
		}
		IsStartGenerate = false;
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			UKSC_SceneMovement sceneMovement = kscWorld.SceneMovement;
			if (sceneMovement != null)
			{
				((FScriptDelegate)sceneMovement.OnSceneMoveThreshold).Unbind();
			}
		}
	}

	public void OnSceneMoveThreshold()
	{
		UKSC_SceneMovement sceneMovement = KscEnv.Instance.KscWorld.SceneMovement;
		float moveDistance = sceneMovement.MoveDistance;
		GenerateByDistance(moveDistance);
		if (IsGenerateFinish())
		{
			StopGenerate();
		}
		else
		{
			UpdateNextGenerateDistance(sceneMovement);
		}
	}

	public void GenerateByDistance(float distance)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		if (IsGenerateFinish())
		{
			return;
		}
		GenerateGroup generateGroup = GenerateGroupList[CurGenerateGroupIndex];
		for (int i = generateGroup.CurGenerateIndex; i < generateGroup.GenerateList.Count; i++)
		{
			IGenerate generate = generateGroup.GenerateList[i];
			float num = generate.BornDistance + generateGroup.GroupStartDistance;
			if (!(num <= distance))
			{
				break;
			}
			int num2 = 0;
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			ForwardDirection.Multiply((double)(distance - num), commonTempVector);
			int num3 = ((generate.BornTrack != 2) ? ((generate.BornTrack != 1) ? 1 : (-1)) : 0);
			RightDirection.Multiply((double)(num3 * 500), MathUtils.Instance.CommonTempVector2);
			if (generate.GenerateType == EGenerateType.Boss)
			{
				commonTempVector.FromUeVector(SubController.GetModel().PlayerDirect);
				Nullable motorFightWaveGroupById = MotorcycleArrowConfig.Instance.GetMotorFightWaveGroupById(generateGroup.WaveGroupId);
				int num4;
				if (!motorFightWaveGroupById.HasValue)
				{
					num4 = 0;
				}
				else
				{
					MotorFightWaveGroup valueOrDefault = motorFightWaveGroupById.GetValueOrDefault();
					num4 = valueOrDefault.BossFightDistance;
				}
				commonTempVector.MultiplyEqual((double)num4);
				commonTempVector.AdditionEqual(SubController.GetModel().PlayerBornPos);
				FRotator val = BornRotation.ToUeRotator();
				FVectorDouble val2 = commonTempVector.ToUeVector(false);
				FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
				FTransformDouble transform = new FTransformDouble(ref val, ref val2, ref val3);
				num2 = SpawnMonsterBoss(generate, transform, generateGroup);
			}
			else
			{
				commonTempVector.AdditionEqual(MathUtils.Instance.CommonTempVector2).AdditionEqual(BornPos);
				FRotator val = BornRotation.ToUeRotator();
				FVectorDouble val2 = commonTempVector.ToUeVector(false);
				FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
				FTransformDouble transform2 = new FTransformDouble(ref val, ref val2, ref val3);
				if (generate.GenerateType == EGenerateType.Monster)
				{
					num2 = SpawnMonster(generate, transform2, generateGroup);
				}
				else if (generate.GenerateType == EGenerateType.Elite)
				{
					num2 = SpawnMonster(generate, transform2, generateGroup, isElite: true);
				}
				else if (generate.GenerateType == EGenerateType.Buff)
				{
					num2 = SpawnBuffGate(generate.RefreshId, transform2, generateGroup.WaveGroupId);
				}
			}
			EntityMap[num2] = generateGroup;
			generateGroup.AliveEntityMap[num2] = i;
			generateGroup.CurGenerateIndex++;
			SendBossBornNotify(generate);
		}
		if (generateGroup.IsGenerateFinish())
		{
			CurGenerateGroupIndex++;
			NotifyFightRefreshNextWaveGroup();
		}
	}

	public int SpawnMonster(IGenerate curGenerate, FTransformDouble transform, GenerateGroup curGroup, bool isElite = false)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		int spawnUid = GetSpawnUid();
		Nullable val = null;
		Nullable val2 = null;
		if (isElite)
		{
			val = MotorcycleArrowConfig.Instance.GetBossRefreshById(curGenerate.RefreshId);
		}
		else
		{
			val2 = MotorcycleArrowConfig.Instance.GetMonsterRefreshById(curGenerate.RefreshId);
		}
		if (isElite && !val.HasValue)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", curGenerate.RefreshId);
			buffer[1] = ("isElite", isElite);
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]怪物刷新配置不存在", buffer);
			return 0;
		}
		if (!isElite && !val2.HasValue)
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", curGenerate.RefreshId);
			buffer2[1] = ("isElite", isElite);
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld2, "[摩托战斗]怪物刷新配置不存在", buffer2);
			return 0;
		}
		int monsterId;
		if (!isElite)
		{
			MotorFightMonsterRefresh value = val2.Value;
			monsterId = value.MonsterId;
		}
		else
		{
			MotorFightBossRefresh value2 = val.Value;
			monsterId = value2.MonsterId;
		}
		int monsterId2 = monsterId;
		if (!SpawnMonsterByMonsterId(spawnUid, monsterId2, transform, curGroup))
		{
			return 0;
		}
		return spawnUid;
	}

	public bool SpawnMonsterByMonsterId(int creatureId, int monsterId, FTransformDouble transform, GenerateGroup curGroup)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterConfigById = MotorcycleArrowConfig.Instance.GetMonsterConfigById(monsterId);
		if (!monsterConfigById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]怪物配置不存在", ("monsterId", (object)monsterId));
			return false;
		}
		MotorMonster value = monsterConfigById.Value;
		int monsterTemptId = value.MonsterTemptId;
		int attrConfig = value.AttrConfig;
		string entityPathById = KuroSimpleCombatController.Instance.CurSubModel.GetEntityPathById(monsterTemptId);
		if (entityPathById == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]实体资产路径不存在", ("simpleCombatId", (object)monsterTemptId));
			return false;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.Set(0.0, 0.0, (double)value.Height);
		FVectorDouble val = commonTempVector.ToUeVector(false);
		transform.AddToTranslation(ref val);
		HashSet<int> monsterExtraBuffs = SubController.GetMonsterExtraBuffs();
		KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = creatureId,
			SimpleCombatId = monsterTemptId,
			AssetPath = entityPathById,
			PropertyId = attrConfig,
			Transform = transform,
			Buffs = KscUtil.ToBuffParam(value.GetBornBuffArray(), monsterExtraBuffs),
			AttributeMap = SubController.GetOverrideAttrs(curGroup, attrConfig)
		});
		return true;
	}

	public int SpawnMonsterBoss(IGenerate curGenerate, FTransformDouble transform, GenerateGroup curGroup)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		int spawnUid = GetSpawnUid();
		Nullable bossRefreshById = MotorcycleArrowConfig.Instance.GetBossRefreshById(curGenerate.RefreshId);
		if (!bossRefreshById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]Boss刷新配置不存在", ("Id", (object)curGenerate.RefreshId));
			return 0;
		}
		MotorcycleArrowConfig instance = MotorcycleArrowConfig.Instance;
		MotorFightBossRefresh value = bossRefreshById.Value;
		Nullable monsterConfigById = instance.GetMonsterConfigById(value.MonsterId);
		if (!monsterConfigById.HasValue)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			value = bossRefreshById.Value;
			(string, object) reference = ("monsterId", value.MonsterId);
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]Boss配置不存在", new ReadOnlySpan<(string, object)>(in reference));
			return 0;
		}
		MotorMonster value2 = monsterConfigById.Value;
		int monsterTemptId = value2.MonsterTemptId;
		int attrConfig = value2.AttrConfig;
		string entityPathById = KuroSimpleCombatController.Instance.CurSubModel.GetEntityPathById(monsterTemptId);
		if (entityPathById == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]实体资产路径不存在", ("simpleCombatId", (object)monsterTemptId));
			return 0;
		}
		USplineComponent val = null;
		if (value2.SplineId != 0)
		{
			val = GameSplineModel.Instance.LoadAndGetSplineComponent(value2.SplineId, spawnUid, EIdType.SimpleCombatId);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				CreatureIdToSplineId[spawnUid] = value2.SplineId;
			}
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.Set(0.0, 0.0, (double)value2.Height);
		FVectorDouble val2 = commonTempVector.ToUeVector(false);
		transform.AddToTranslation(ref val2);
		HashSet<int> monsterExtraBuffs = SubController.GetMonsterExtraBuffs();
		KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = spawnUid,
			SimpleCombatId = monsterTemptId,
			AssetPath = entityPathById,
			PropertyId = attrConfig,
			Transform = transform,
			Buffs = KscUtil.ToBuffParam(value2.GetBornBuffArray(), monsterExtraBuffs),
			AttributeMap = SubController.GetOverrideAttrs(curGroup, attrConfig),
			Spline = val,
			FinishCallback = (AKSC_Entity kscEntity) =>
			{
				UKSC_Move moveComponent = kscEntity.GetMoveComponent();
				if (SubController.Model?.KscPlayerEntity == null)
				{
					KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)kscEntity, "Boss设置玩家为目标时玩家还未创建???", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					UKSC_Move_MultiStage val3 = (UKSC_Move_MultiStage)(object)((moveComponent is UKSC_Move_MultiStage) ? moveComponent : null);
					if (val3 != null)
					{
						val3.SetTargetEntity(SubController.Model.KscPlayerEntity);
					}
					else
					{
						KscLog.Error(KscLog.EModule.Load, (ELogAuthor)21, (UObject?)(object)kscEntity, "Boss移动组件不是MultiStage", default(ReadOnlySpan<(string, object)>));
					}
				}
			}
		});
		SubController.OnBossCreate(spawnUid, curGroup.BossFightTime, value2.Desc);
		return spawnUid;
	}

	public int SpawnBuffGate(int buffGateRefreshId, FTransformDouble transform, int? waveGroupId = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		int spawnUid = GetSpawnUid();
		Nullable buffRefreshByRefreshId = MotorcycleArrowConfig.Instance.GetBuffRefreshByRefreshId(buffGateRefreshId);
		if (!buffRefreshByRefreshId.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]buff门刷新配置不存在", ("Id", (object)buffGateRefreshId));
			return 0;
		}
		MotorcycleArrowConfig instance = MotorcycleArrowConfig.Instance;
		MotorFightBuffGateRefresh value = buffRefreshByRefreshId.Value;
		Nullable buffGateConfigById = instance.GetBuffGateConfigById(value.BuffGateId);
		if (!buffGateConfigById.HasValue)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			value = buffRefreshByRefreshId.Value;
			(string, object) reference = ("BuffGateId", value.BuffGateId);
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]buff门配置不存在", new ReadOnlySpan<(string, object)>(in reference));
			return 0;
		}
		MotorFightBuffGate value2 = buffGateConfigById.Value;
		int gateTemptId = value2.GateTemptId;
		string entityPathById = KuroSimpleCombatController.Instance.CurSubModel.GetEntityPathById(gateTemptId);
		if (entityPathById == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]实体资产路径不存在", ("simpleCombatId", (object)gateTemptId));
			return 0;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.Set(0.0, 0.0, (double)value2.Height);
		ref FTransformDouble reference2 = ref transform;
		FVectorDouble val = commonTempVector.ToUeVector(false);
		reference2.AddToTranslation(ref val);
		UKSC_SceneMovement sceneMove = KscEnv.Instance.KscWorld.SceneMovement;
		float startDistance = sceneMove.MoveDistance;
		KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = spawnUid,
			SimpleCombatId = gateTemptId,
			AssetPath = entityPathById,
			PropertyId = 0,
			Transform = transform,
			Buffs = KscUtil.ToBuffParam(value2.GetBornBuffArray()),
			FinishCallback = (AKSC_Entity kscEntity) =>
			{
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Unknown result type (might be due to invalid IL or missing references)
				UKSC_Move moveComponent = kscEntity.GetMoveComponent();
				UKSC_Move_Approach val2 = (UKSC_Move_Approach)(object)((moveComponent is UKSC_Move_Approach) ? moveComponent : null);
				if (val2 != null)
				{
					AKSC_Entity val3 = SubController.Model?.KscPlayerEntity;
					if (val3 != null)
					{
						val2.SetTargetEntity(val3);
					}
				}
				if (((UnrealObject)sceneMove).IsValid())
				{
					float moveDistance = sceneMove.MoveDistance;
					if (!(moveDistance - startDistance <= 0f))
					{
						Vector commonTempVector2 = MathUtils.Instance.CommonTempVector;
						ForwardDirection.Multiply((double)(moveDistance - startDistance), commonTempVector2);
						ref FTransformDouble reference3 = ref transform;
						FVectorDouble val4 = commonTempVector2.ToUeVector(false);
						reference3.AddToTranslation(ref val4);
						kscEntity.SetTransformByWorld(ref transform);
					}
				}
			}
		});
		if (value2.AffectedByRate != 0 && waveGroupId.HasValue)
		{
			Nullable motorFightWaveGroupById = MotorcycleArrowConfig.Instance.GetMotorFightWaveGroupById(waveGroupId.Value);
			List<string> strings = new List<string>(value2.DescArgs());
			int multiplier;
			if (!motorFightWaveGroupById.HasValue)
			{
				multiplier = 0;
			}
			else
			{
				MotorFightWaveGroup valueOrDefault = motorFightWaveGroupById.GetValueOrDefault();
				multiplier = valueOrDefault.Amplify;
			}
			List<string> item = MultiplyStringValues(strings, multiplier);
			BuffGateDescInfoMap[spawnUid] = new BuffGateDesc
			{
				Desc = (value2.Desc, item),
				BuffGateId = value2.Id,
				IsDropBuffGate = !waveGroupId.HasValue
			};
		}
		else
		{
			BuffGateDescInfoMap[spawnUid] = new BuffGateDesc
			{
				Desc = (value2.Desc, new List<string>(value2.DescArgs())),
				BuffGateId = value2.Id,
				IsDropBuffGate = !waveGroupId.HasValue
			};
		}
		return spawnUid;
	}

	public void SendBossBornNotify(IGenerate curGenerate)
	{
		if (curGenerate.GenerateType == EGenerateType.Boss || curGenerate.GenerateType == EGenerateType.Elite)
		{
			MotorFightRefreshBossPush val = MotorFightRefreshBossPush.Create();
			val.WaveGroupIndex = CurGenerateGroupIndex;
			val.RefreshId = curGenerate.RefreshId;
			val.SubLevelIndex = SubController.GetModel().SubLevelIndex;
			Net.Instance.Send((EPushMessageId)19925, (IMessage)(object)val);
		}
	}

	public List<string> MultiplyStringValues(List<string> strings, int multiplier)
	{
		float num = (float)multiplier * 0.0001f;
		if ((double)Math.Abs(num - 1f) < 1E-06)
		{
			return strings;
		}
		List<string> list = new List<string>();
		foreach (string @string in strings)
		{
			bool flag = @string.Contains("%");
			int value = (int)Math.Ceiling((float)int.Parse(flag ? @string.Split('%')[0] : @string) * num);
			list.Add(flag ? $"{value}%" : value.ToString());
		}
		return list;
	}

	public void NotifyFightRefreshNextWaveGroup()
	{
		if (IsGenerateFinish())
		{
			return;
		}
		MotorFightRefreshNextWaveGroupRequest request = MotorFightRefreshNextWaveGroupRequest.Create();
		request.WaveGroupIndex = CurGenerateGroupIndex;
		Net.Instance.Call((ERequestMessageId)16293, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			MotorFightRefreshNextWaveGroupResponse val = (MotorFightRefreshNextWaveGroupResponse)msg;
			if (val != null && (int)val.ErrCode != 0)
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ErrCode", val.ErrCode);
				buffer[1] = ("GroupIndex", request.WaveGroupIndex);
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]通知服务端刷新下一波次组失败", buffer);
			}
		}), 0);
	}

	public void OnEntityRemove(long creatureId, FName reasonName, Vector location)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		OnBuffDropGateRemove(creatureId);
		if (!EntityMap.TryGetValue(creatureId, out GenerateGroup value))
		{
			return;
		}
		EntityMap.Remove(creatureId);
		var (eGenerateType, num, buffGateBornGroup) = value.OnEntityRemove(creatureId);
		UpdateCurrentGroupWaveIndex(value);
		switch (eGenerateType)
		{
		case EGenerateType.Boss:
		{
			SubController.OnBossRemove();
			RequestMotorFightKill(value, num, isBoss: true, reasonName != KscEntityRemoveReason.Destroy, location);
			if (CreatureIdToSplineId.TryGetValue(creatureId, out var value2))
			{
				GameSplineModel.Instance.ReleaseSpline(value2, creatureId, EIdType.SimpleCombatId);
				CreatureIdToSplineId.Remove(creatureId);
			}
			break;
		}
		case EGenerateType.Elite:
			RequestMotorFightKill(value, num, isBoss: true, reasonName != KscEntityRemoveReason.Destroy, location);
			break;
		case EGenerateType.Monster:
			RequestMotorFightKill(value, num, isBoss: false, reasonName == KscEntityRemoveReason.Dead, location);
			break;
		case EGenerateType.Buff:
			SubController.EffectManager.UpdateWaveDamageAmplify(value.WaveGroupId);
			AddBuffByBuffGate(BuffGateDescInfoMap[creatureId], value.WaveGroupIndex, num, reasonName, SubController.GetModel().SubLevelIndex, buffGateBornGroup);
			break;
		case EGenerateType.None:
			return;
		}
		BuffGateDescInfoMap.Remove(creatureId);
		if (IsFinish() && !SubController.GetModel().IsGameOver)
		{
			UKSC_SceneMovement sceneMovement = KscEnv.Instance.KscWorld.SceneMovement;
			sceneMovement.OnSceneMoveThreshold.Bind((Action)OnSceneMoveEnd);
			WaitToNextSubLevel = true;
			sceneMovement.MoveDistanceThreshold = sceneMovement.MoveDistance + EndDistance;
		}
	}

	public void RequestMotorFightKill(GenerateGroup group, int refreshId, bool isBoss, bool isKill, Vector location)
	{
		MotorFightKillRequest val = MotorFightKillRequest.Create();
		val.EntityId = refreshId;
		val.WaveGroupIndex = group.WaveGroupIndex;
		val.IsBoss = isBoss;
		val.IsKilled = isKill;
		int subLevelIndex = SubController.GetModel().SubLevelIndex;
		int num = GenerateUniqueId(subLevelIndex, group.WaveGroupIndex, refreshId);
		EntityDeadLocationMap[num] = Vector.Create(location.X, location.Y, location.Z);
		if (isBoss)
		{
			WaitCollectionSelect.Add(num);
		}
		Net.Instance.Call((ERequestMessageId)24663, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			MotorFightKillResponse val2 = (MotorFightKillResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]通知服务端怪物死亡失败", ("ErrCode", (object)val2.ErrCode));
			}
		}), 0);
	}

	public void AddBuffByBuffGate(IBuffGateDesc descInfo, int waveGroupIndex, int buffGateId, FName reasonName, int subLevelIndex, int buffGateBornGroup = 0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (reasonName != KscEntityRemoveReason.Dead)
		{
			return;
		}
		int worldAttr = KscEnv.Instance.KscWorld.GetWorldAttr((EKSC_WorldAttrType)5);
		if (buffGateBornGroup != 0 && worldAttr <= 0)
		{
			if (BuffGateBornGroup.Contains(buffGateBornGroup))
			{
				return;
			}
			BuffGateBornGroup.Add(buffGateBornGroup);
		}
		Nullable buffGateByRefreshId = MotorcycleArrowConfig.Instance.GetBuffGateByRefreshId(buffGateId);
		if (!buffGateByRefreshId.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]buff门刷新配置不存在", ("BuffGateId", (object)buffGateId));
			return;
		}
		MotorFightBuffGate value = buffGateByRefreshId.Value;
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]请求选择buff门", ("buffGateId", (object)buffGateId));
		int[] buffEffectArray = value.GetBuffEffectArray();
		MotorFightSelectBuffGateRequest val = MotorFightSelectBuffGateRequest.Create();
		val.WaveGroupIndex = waveGroupIndex;
		val.BuffIds.Add((IEnumerable<int>)buffEffectArray);
		val.BuffGateId = buffGateId;
		val.SubLevelIndex = subLevelIndex;
		Net.Instance.Call((ERequestMessageId)21579, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			MotorFightSelectBuffGateResponse val2 = (MotorFightSelectBuffGateResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ErrCode", val2.ErrCode);
					buffer[1] = ("buffGateId", buffGateId);
					KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)kscWorld, "[摩托战斗]请求选择buff门失败", buffer);
				}
				else
				{
					KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]请求选择buff门成功", ("buffGateId", (object)buffGateId));
					SubModel?.HeadStateManager.CreateMotorcycleBuffItem(descInfo);
				}
			}
		}), 0);
	}

	public void UpdateCurrentGroupWaveIndex(GenerateGroup group)
	{
		if (group.IsFinish() && GetLastGenerateGroup() != group)
		{
			SubController.GetModel().CurrentGroupWaveIndex = group.WaveGroupIndex + 1;
			SubController.EffectManager.OnEnterNextWaveGroup();
		}
	}

	public void OnSceneMoveEnd()
	{
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		if (kscWorld != null)
		{
			UKSC_SceneMovement sceneMovement = kscWorld.SceneMovement;
			if (sceneMovement != null)
			{
				((FScriptDelegate)sceneMovement.OnSceneMoveThreshold).Unbind();
			}
		}
		WaitToNextSubLevel = false;
		if (WaitCollectionSelect.Count != 0)
		{
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]等待藏品选择完毕再进入下一个子关卡", ("Wait", (object)WaitCollectionSelect));
		}
		else
		{
			SubController.EnterNextSubLevel();
		}
	}

	public int GenerateUniqueId(int subLevelIndex, int waveGroupIndex, int monsterId)
	{
		return monsterId * 1000000 + subLevelIndex * 1000 + waveGroupIndex;
	}

	public void CreateBuffDropGate(int subLevelIndex, int waveGroupIndex, int monsterId, int buffGateIdRefreshId)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		int num = GenerateUniqueId(subLevelIndex, waveGroupIndex, monsterId);
		if (!EntityDeadLocationMap.TryGetValue(num, out Vector value))
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "[摩托战斗]buff门位置不存在", ("RecordId", (object)num));
			return;
		}
		MotorcycleArrowSubModel model = SubController.GetModel();
		Vector playerBornPos = model.PlayerBornPos;
		Vector playerDirect = SubController.GetModel().PlayerDirect;
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.Set(value.X - playerBornPos.X, value.Y - playerBornPos.Y, value.Z - playerBornPos.Z);
		double num2 = MathUtils.Instance.DotProduct((IVector)(object)playerDirect, (IVector)(object)commonTempVector);
		Vector val;
		if (num2 < (double)model.MotorArrowDropThreshold)
		{
			playerDirect.Multiply((double)model.MotorArrowDropThreshold - num2, MathUtils.Instance.CommonTempVector2);
			val = MathUtils.Instance.CommonTempVector2;
			val.AdditionEqual(value);
		}
		else
		{
			val = Vector.Create(value.X, value.Y, value.Z);
		}
		val.Z = playerBornPos.Z;
		FRotator val2 = BornRotation.ToUeRotator();
		FVectorDouble val3 = val.ToUeVector(false);
		FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble transform = new FTransformDouble(ref val2, ref val3, ref val4);
		int num3 = SpawnBuffGate(buffGateIdRefreshId, transform);
		DropBuffGateMap[num3] = new DropData
		{
			SubLevelIndex = subLevelIndex,
			WaveGroupIndex = waveGroupIndex,
			MonsterId = monsterId,
			BuffGateId = buffGateIdRefreshId
		};
	}

	public void OnBuffDropGateRemove(long creatureId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (DropBuffGateMap.TryGetValue(creatureId, out IDropData value))
		{
			AddBuffByBuffGate(BuffGateDescInfoMap[creatureId], value.WaveGroupIndex, value.BuffGateId, KscEntityRemoveReason.Dead, value.SubLevelIndex);
			DropBuffGateMap.Remove(creatureId);
		}
	}

	public GenerateGroup? GetCurGenerateGroup()
	{
		if (CurGenerateGroupIndex >= GenerateGroupList.Count)
		{
			return null;
		}
		return GenerateGroupList[CurGenerateGroupIndex];
	}
}
