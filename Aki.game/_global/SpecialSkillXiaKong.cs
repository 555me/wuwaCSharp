using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.Role.FemaleM.Xiakong.Abilities.GA;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class SpecialSkillXiaKong(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const float CHECK_DISTANCE_INTERVAL = 1000f;

	private const float MAX_DISTANCE_SQUARED = 900000000f;

	private const int ULTRA_SKILL_ID = 1407200;

	private const int ULTRA_SECOND_SKILL_ID = 1407201;

	private const int LOOP_SKILL_ID = 1407004;

	private const float LOOP_START_TIME = 4f;

	private const float LOOP_END_TIME = 22.333334f;

	private const int CIRCLE_NUM = 2;

	private const float MAX_ATRR_VALUE = 30000f;

	private const float SUCC_MAX_ATTR_VALUE = 30000f;

	private const float SUCC_MIN_ATTR_VALUE = 22857f;

	private const float SUCC_BACKSTAGE_ATRR_VALUE = 25000f;

	private const float CIRCLE_SPEED_INIT = 14.285714f;

	private const float FRIST_CIRCLE_TIME = 2332f;

	private const float SECOND_CIRCLE_TIME = 1332f;

	private const float CIRCLE_INTERVAL = 23285.7f;

	private const float ULTRA_SKILL_TOTAL_TIME = 34000f;

	private const float INPUT_START_TIME = 3664f;

	private const string FORCE_TIME_SCALE_LOCK_KEY = "SpecialSkillXiaKong.SummonedSync";

	private Entity? Entity;

	private int EntityId;

	private long CreatureDataId;

	private CharacterSkillComponent? CharacterSkillComponent;

	private CharacterTimeScaleComponent? CharacterTimeScaleComponent;

	private RoleTagComponent? TagComponent;

	private BaseAttributeComponent? AttrComponent;

	private RoleBuffComponent? BuffComponent;

	private Skill? UltraSkill;

	private bool IsUltraSkillState;

	private int StartFrame;

	private CharacterTimeScaleComponent? LastTimeScaleComp;

	private CharacterTimeScaleComponent?[]? TimeScaleCompList;

	private readonly List<EntityHandle?> SummonedEntityList = new List<EntityHandle>();

	private readonly List<int> SummonedEntityHandleIdList = new List<int>();

	private readonly List<SpecialSkillXiaKongSummoned> SummonedList = new List<SpecialSkillXiaKongSummoned>();

	private TimerHandle? Timer;

	private bool IsAutonomous;

	private readonly List<long> BuffList = new List<long>();

	private int NextGenCircleIndex;

	private int NextEndCircleIndex;

	private readonly List<long> GenBuffList = new List<long>();

	private float CircleSpeed;

	private bool IsForeground;

	private float CircleGenCountDown;

	private float TotalTime;

	private int InputType;

	private bool IsStopGenCircle;

	private float InputStartCountDown;

	private int ColorType = 1;

	private readonly Dictionary<long, int> WaitSummonedEntityMap = new Dictionary<long, int>();

	public override void OnStart()
	{
		Entity = ((EntityComponent)SpecialSkillComponent).Entity;
		EntityId = ((ObjectBase)Entity).Id;
		CreatureDataComponent component = Entity.GetComponent<CreatureDataComponent>();
		CreatureDataId = component.GetCreatureDataId();
		CharacterSkillComponent = Entity.GetComponent<CharacterSkillComponent>();
		CharacterTimeScaleComponent = Entity.GetComponent<CharacterTimeScaleComponent>();
		TagComponent = Entity.GetComponent<RoleTagComponent>();
		AttrComponent = Entity.GetComponent<BaseAttributeComponent>();
		BuffComponent = Entity.GetComponent<RoleBuffComponent>();
		TimeScaleCompList = new CharacterTimeScaleComponent[4];
		IsAutonomous = CreatureModel.Instance.GetPlayerId() == component.GetPlayerId();
		if (IsAutonomous)
		{
			EventSystem.Instance.AddWithTarget<int, int, bool>(Entity, EEventName.CharUseSkill, OnCharUseSkill);
			EventSystem.Instance.AddWithTarget<int, int>(Entity, EEventName.OnSkillEnd, OnSkillEnd);
			EventSystem.Instance.Add(EEventName.OnBeforeChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeChangeRole));
			EventSystem.Instance.Add(EEventName.OnBeforeUpdateSceneTeam, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeUpdateSceneTeam));
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
		InitSummonedEntity();
		InitSimulateEntity();
	}

	private void InitSummonedEntity()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		if (!IsAutonomous)
		{
			return;
		}
		for (int i = 1; i <= 3; i++)
		{
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(Entity, (ESummonType)2, i);
			if (summonedEntity == null || !summonedEntity.Valid)
			{
				CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, Entity, "夏空Start获取幻影实体失败", ("pos", (object)i));
				SummonedEntityList.Add(null);
				SummonedEntityHandleIdList.Add(0);
			}
			else
			{
				SummonedEntityList.Add(summonedEntity);
				int item = ((Entity)summonedEntity.Entity).GetComponent<CharacterActorComponent>().DisableActor("夏空幻影Start");
				SummonedEntityHandleIdList.Add(item);
			}
		}
		Timer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			CheckSummonedDistance();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	public override void OnActivate()
	{
		if (!IsAutonomous)
		{
			return;
		}
		for (int i = 0; i < SummonedEntityList.Count; i++)
		{
			EntityHandle entityHandle = SummonedEntityList[i];
			if (entityHandle == null)
			{
				entityHandle = PhantomUtil.GetSummonedEntity(Entity, (ESummonType)2, i + 1);
			}
			if (entityHandle == null || !entityHandle.Valid)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "夏空Activate获取幻影实体失败", ("pos", (object)(i + 1)));
				continue;
			}
			SpecialSkillXiaKongSummoned specialSkillXiaKongSummoned = new SpecialSkillXiaKongSummoned();
			specialSkillXiaKongSummoned.Init(entityHandle);
			SummonedList.Add(specialSkillXiaKongSummoned);
			CreatureController.Instance.SetEntityEnable((Entity?)(object)entityHandle.Entity, enable: true, "夏空幻影初始化", sync: true);
			CreatureController.Instance.SetActorVisible((Entity)(object)entityHandle.Entity, visible: false, collision: false, movable: false, "夏空幻影Activate", sync: true);
			if (SummonedEntityHandleIdList[i] != 0)
			{
				((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>()?.EnableActor(SummonedEntityHandleIdList[i]);
			}
		}
	}

	private void InitSimulateEntity()
	{
		if (IsAutonomous)
		{
			return;
		}
		EventSystem.Instance.AddWithTarget<int, int, int, float>(Entity, EEventName.OnSkillSimulateMontage, OnSkillSimulateMontage);
		WaitSummonedEntityMap.Clear();
		for (int i = 0; i < 3; i++)
		{
			CreatureDataComponent component = Entity.GetComponent<CreatureDataComponent>();
			long num = 0L;
			num = component.CustomServerEntityIds[i];
			EntityHandle entity = CreatureModel.Instance.GetEntity((int)num);
			if (entity == null || !entity.Valid)
			{
				WaitSummonedEntityMap[num] = i;
				SummonedEntityList.Add(null);
			}
			else
			{
				SummonedEntityList.Add(entity);
				EventSystem.Instance.AddWithTargetUseHoldKey<int, int, int, float>(this, entity.Entity, EEventName.OnSkillSimulateMontage, OnSkillSimulateMontage);
			}
		}
		if (WaitSummonedEntityMap.Count > 0)
		{
			EventSystem.Instance.Add<CreatureDataComponent, EntityHandle>(EEventName.CreateEntity, OnCreateEntity);
		}
	}

	private void OnCreateEntity(CreatureDataComponent creatureData, EntityHandle entityHandle)
	{
		long creatureDataId = creatureData.GetCreatureDataId();
		if (WaitSummonedEntityMap.TryGetValue(creatureDataId, out var value))
		{
			WaitSummonedEntityMap.Remove(creatureDataId);
			SummonedEntityList[value] = entityHandle;
			EventSystem.Instance.AddWithTargetUseHoldKey<int, int, int, float>(this, entityHandle.Entity, EEventName.OnSkillSimulateMontage, OnSkillSimulateMontage);
			if (WaitSummonedEntityMap.Count <= 0)
			{
				EventSystem.Instance.Remove(EEventName.CreateEntity, (Delegate)new Action<CreatureDataComponent, EntityHandle>(OnCreateEntity));
			}
		}
	}

	public override void OnTick(float delta)
	{
		if (IsUltraSkillState && StartFrame != Time.Instance.Frame)
		{
			OnUltraSkillTick(delta * GetTimeScale());
		}
		CharacterTimeScaleComponent characterTimeScaleComponent = UpdateSummonedTimeScale();
		if (characterTimeScaleComponent != LastTimeScaleComp)
		{
			CharacterTimeScaleComponent? lastTimeScaleComp = LastTimeScaleComp;
			if (lastTimeScaleComp != null && ((EntityComponent)lastTimeScaleComp).Valid)
			{
				LastTimeScaleComp.RemoveForceTimeScale("SpecialSkillXiaKong.SummonedSync");
			}
			LastTimeScaleComp = characterTimeScaleComponent;
		}
	}

	private CharacterTimeScaleComponent? UpdateSummonedTimeScale()
	{
		if (TimeScaleCompList == null)
		{
			return null;
		}
		int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(EntityId, "VisionId");
		if (!intValueByEntity.HasValue || intValueByEntity.Value == 0)
		{
			return null;
		}
		int value = intValueByEntity.Value;
		if (value < 0 || value >= TimeScaleCompList.Length)
		{
			return null;
		}
		CharacterTimeScaleComponent characterTimeScaleComponent = TimeScaleCompList[value];
		if (characterTimeScaleComponent == null)
		{
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(Entity, (ESummonType)2, value);
			if (summonedEntity == null || !summonedEntity.Valid)
			{
				return null;
			}
			WorldEntity? entity = summonedEntity.Entity;
			characterTimeScaleComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterTimeScaleComponent>() : null);
			if (characterTimeScaleComponent != null)
			{
				TimeScaleCompList[value] = characterTimeScaleComponent;
			}
		}
		if (characterTimeScaleComponent != null)
		{
			characterTimeScaleComponent.AddForceTimeScale(CharacterTimeScaleComponent.CurrentTimeScale, "SpecialSkillXiaKong.SummonedSync");
			return characterTimeScaleComponent;
		}
		return null;
	}

	private void CheckSummonedDistance()
	{
		if (!IsAutonomous)
		{
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		foreach (EntityHandle summonedEntity in SummonedEntityList)
		{
			if (summonedEntity != null && summonedEntity.Valid)
			{
				WorldEntity? entity = summonedEntity.Entity;
				BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
				if (baseActorComponent != null && baseActorComponent.DisableActorHandle.Empty && Vector.DistSquared(baseActorComponent.ActorLocationProxy, val) > 900000000.0)
				{
					((Entity)summonedEntity.Entity).GetComponent<CharacterSkillComponent>()?.StopAllSkills("幻影距离主体过远");
				}
			}
		}
	}

	public override void OnEnd()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
		if (IsAutonomous)
		{
			if (IsUltraSkillState)
			{
				EventSystem.Instance.Emit(EEventName.BattleUiSpecialSkillEnableChanged, ((ObjectBase)Entity).Id, 1407, p3: false);
				IsUltraSkillState = false;
			}
			EventSystem.Instance.Remove(EEventName.OnBeforeChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeChangeRole));
			EventSystem.Instance.Remove(EEventName.OnBeforeUpdateSceneTeam, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeUpdateSceneTeam));
			EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			if (Entity != null)
			{
				EventSystem.Instance.RemoveWithTarget<int, int, bool>(Entity, EEventName.CharUseSkill, OnCharUseSkill);
				EventSystem.Instance.RemoveWithTarget<int, int>(Entity, EEventName.OnSkillEnd, OnSkillEnd);
				Entity = null;
			}
			foreach (SpecialSkillXiaKongSummoned summoned in SummonedList)
			{
				summoned.Destroy();
			}
			SummonedList.Clear();
		}
		else
		{
			if (EventSystem.Instance.Has(EEventName.CreateEntity, (Delegate)new Action<CreatureDataComponent, EntityHandle>(OnCreateEntity)))
			{
				EventSystem.Instance.Remove(EEventName.CreateEntity, (Delegate)new Action<CreatureDataComponent, EntityHandle>(OnCreateEntity));
			}
			foreach (EntityHandle summonedEntity in SummonedEntityList)
			{
				if (summonedEntity?.Entity != null)
				{
					EventSystem.Instance.RemoveWithTargetUseKey<int, int, int, float>(this, summonedEntity.Entity, EEventName.OnSkillSimulateMontage, OnSkillSimulateMontage);
				}
			}
			EventSystem.Instance.RemoveAllTargetUseKey(this);
			if (Entity != null)
			{
				EventSystem.Instance.RemoveWithTarget<int, int, int, float>(Entity, EEventName.OnSkillSimulateMontage, OnSkillSimulateMontage);
				Entity = null;
			}
		}
		SummonedEntityList.Clear();
		CharacterSkillComponent = null;
		CharacterTimeScaleComponent = null;
		UltraSkill = null;
		TimeScaleCompList = null;
	}

	private void OnCharUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (skillId != 1407200)
		{
			return;
		}
		IsUltraSkillState = true;
		StartFrame = Time.Instance.Frame;
		UltraSkill = CharacterSkillComponent?.GetSkill(1407200);
		if (BuffList.Count == 0)
		{
			TArray<long> val = CharacterSkillComponent?.GetSkillInfo(1407200)?.SpecialBuffInCode;
			if (val != null && val.Num() > 0)
			{
				for (int i = 0; i < val.Num(); i++)
				{
					long num = val.Get(i);
					if (num != 0L)
					{
						BuffList.Add(num);
					}
				}
			}
		}
		OnUltraSkillBegin();
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (skillId == 1407200)
		{
			IsUltraSkillState = false;
			OnUltraSkillEnd();
		}
	}

	private void OnSkillSimulateMontage(int entityId, int skillId, int montageIndex, float startTimeSeconds)
	{
		foreach (EntityHandle summonedEntity in SummonedEntityList)
		{
			if (summonedEntity != null && ((ObjectBase)(summonedEntity.Entity?)).Id == entityId)
			{
				CreatureController.Instance.SetActorMovable((Entity)(object)summonedEntity.Entity, movable: true, "同步幻影技能动作");
				break;
			}
		}
		if (skillId == 1407004 && !(startTimeSeconds < 22.333334f))
		{
			float num = 18.333334f;
			float position = startTimeSeconds - MathF.Floor((startTimeSeconds - 4f) / num) * num;
			CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.MontageSetPosition(position);
			}
		}
	}

	private void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (newEntity != oldEntity)
		{
			StopUltraSkillBeforeChangeRole(newEntity);
		}
	}

	private void OnBeforeUpdateSceneTeam(EntityHandle? newEntity, EntityHandle? oldEntity)
	{
		if (newEntity != oldEntity)
		{
			StopUltraSkillBeforeChangeRole(newEntity);
		}
	}

	private void StopUltraSkillBeforeChangeRole(EntityHandle? newEntity)
	{
		if (IsUltraSkillState && (object)newEntity?.Entity == Entity)
		{
			float nextEndCircleAttrValue = GetNextEndCircleAttrValue();
			if (nextEndCircleAttrValue >= 22857f && nextEndCircleAttrValue < 30000f)
			{
				OnResult(isSucceed: true);
			}
			Entity? entity = Entity;
			if (entity != null)
			{
				entity.GetComponent<RoleTeamComponent>()?.DisableRoleWithoutEffect();
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		bool flag = (object)newEntity.Entity == Entity;
		if (IsForeground != flag)
		{
			IsForeground = flag;
			if (IsUltraSkillState && IsForeground)
			{
				(UltraSkill?.ActiveAbility as GA_Xiakong_Burst_C)?.SetIsInterrupt(value: true);
				CharacterSkillComponent?.EndSkill(1407200, "夏空大招从后台切回来");
			}
		}
	}

	private float GetTimeScale()
	{
		if (Entity == null || CharacterTimeScaleComponent == null)
		{
			return 1f;
		}
		return Entity.TimeDilation * CharacterTimeScaleComponent.CurrentTimeScale;
	}

	private void OnUltraSkillBegin()
	{
		NextGenCircleIndex = 0;
		NextEndCircleIndex = 0;
		GenBuffList.Clear();
		CircleSpeed = 14.285714f;
		IsForeground = TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]) ?? false;
		CircleGenCountDown = 2332f * CircleSpeed;
		TotalTime = 0f;
		InputType = 0;
		IsStopGenCircle = false;
		InputStartCountDown = 3664f;
		ColorType = 1;
		TagComponent?.TagContainer.UpdateExactTag(ETagChannel.Common, GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"], 1);
		EventSystem.Instance.Emit(EEventName.BattleUiSpecialSkillEnableChanged, ((ObjectBase)Entity).Id, 1407, p3: true);
	}

	private void OnUltraSkillTick(float delta)
	{
		if (!IsStopGenCircle)
		{
			TotalTime += delta;
			if (TotalTime > 34000f)
			{
				IsStopGenCircle = true;
			}
		}
		if (InputStartCountDown > 0f)
		{
			InputStartCountDown -= delta;
		}
		float addValue = CircleSpeed * delta;
		AddAttrValue((EAttributeType)62, addValue);
		AddAttrValue((EAttributeType)64, addValue);
		CheckInput();
		ClearInputType();
		CheckCircleGen(delta);
	}

	private void OnUltraSkillEnd()
	{
		for (int i = NextEndCircleIndex; i < NextGenCircleIndex; i++)
		{
			long buffId = GenBuffList[i];
			BuffComponent?.RemoveBuff(buffId, 1, "夏空大招结束清理", UltraSkill.CombatMessageId);
		}
		NextEndCircleIndex = NextGenCircleIndex;
		TagComponent?.TagContainer.UpdateExactTag(ETagChannel.Common, GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"], -1);
		EventSystem.Instance.Emit(EEventName.BattleUiSpecialSkillEnableChanged, ((ObjectBase)Entity).Id, 1407, p3: false);
	}

	private void CheckInput()
	{
		if (NextEndCircleIndex >= NextGenCircleIndex)
		{
			return;
		}
		float nextEndCircleAttrValue = GetNextEndCircleAttrValue();
		if (IsForeground)
		{
			int inputType = GetInputType();
			if (inputType <= 0)
			{
				if (nextEndCircleAttrValue >= 30000f)
				{
					OnResult(isSucceed: false);
				}
			}
			else if ((inputType == 1 || inputType == 2) && nextEndCircleAttrValue <= 30000f && nextEndCircleAttrValue >= 22857f)
			{
				ColorType = inputType;
				OnResult(isSucceed: true);
			}
		}
		else if (nextEndCircleAttrValue >= 25000f)
		{
			OnResult(isSucceed: true, isAuto: true);
		}
	}

	private void CheckCircleGen(float delta)
	{
		if (!IsStopGenCircle)
		{
			CircleGenCountDown -= delta * CircleSpeed;
			if (!(CircleGenCountDown > 0f) && CreateNewCircle())
			{
				CircleGenCountDown = ((NextGenCircleIndex == 1) ? (1332f * CircleSpeed) : 23285.7f);
			}
		}
	}

	private int GetAttrIndex(int circleIndex)
	{
		return circleIndex % 2;
	}

	private EAttributeType GetAttrId(int attrIndex)
	{
		return (EAttributeType)(62 + attrIndex * 2);
	}

	private long GetBuffId(int attrIndex)
	{
		List<long> buffList = BuffList;
		if (buffList.Count <= attrIndex || buffList[attrIndex] == 0L)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[SpecialSkillXiaKong]不存在对应buff", new ReadOnlySpan<(string, object)>(("index", (object)attrIndex)));
			return 0L;
		}
		return buffList[attrIndex];
	}

	private bool CreateNewCircle()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (NextGenCircleIndex - NextEndCircleIndex >= 2)
		{
			return false;
		}
		int attrIndex = GetAttrIndex(NextGenCircleIndex);
		EAttributeType attrId = GetAttrId(attrIndex);
		AttrComponent?.SetBaseValue(attrId, 0f);
		long buffId = GetBuffId(attrIndex);
		GenBuffList.Add(buffId);
		long? combatMessageId = UltraSkill.CombatMessageId;
		BuffComponent?.AddBuff(buffId, new AddBuffParam
		{
			InstigatorId = CreatureDataId,
			Reason = "夏空大招逻辑添加",
			PreMessageId = combatMessageId
		});
		NextGenCircleIndex++;
		return true;
	}

	private void DestroyNextEndCircle()
	{
		_ = NextEndCircleIndex;
		_ = NextGenCircleIndex;
		long buffId = GenBuffList[NextEndCircleIndex];
		BuffComponent?.RemoveBuff(buffId, 1, "夏空大招逻辑移除", UltraSkill.CombatMessageId);
		NextEndCircleIndex++;
	}

	public float GetNextEndCircleAttrValue(int nextIndex = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int attrIndex = GetAttrIndex(NextEndCircleIndex + nextIndex);
		EAttributeType attrId = GetAttrId(attrIndex);
		return AttrComponent?.GetCurrentValue(attrId) ?? 0f;
	}

	private void OnResult(bool isSucceed, bool isAuto = false)
	{
		DestroyNextEndCircle();
		(UltraSkill?.ActiveAbility as GA_Xiakong_Burst_C)?.判定结果(isSucceed, isAuto, ColorType);
	}

	private void AddAttrValue(EAttributeType attrId, float addValue)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (AttrComponent != null)
		{
			float value = AttrComponent.GetCurrentValue(attrId) + addValue;
			AttrComponent.SetBaseValue(attrId, value);
		}
	}

	private void ClearInputType()
	{
		InputType = 0;
	}

	private int GetInputType()
	{
		return InputType;
	}

	public void SetInputType(int inputType)
	{
		if (!IsUltraSkillState || InputStartCountDown > 0f)
		{
			return;
		}
		if (inputType == 4)
		{
			InputType = 0;
			if (UltraSkill != null && NextGenCircleIndex > 0)
			{
				(UltraSkill.ActiveAbility as GA_Xiakong_Burst_C)?.SetIsInterrupt(value: true);
				CharacterSkillComponent?.EndSkill(1407200, "夏空大招主动按键结束");
				CharacterSkillComponent?.BeginSkill(1407201, new SkillParam
				{
					Reason = "夏空主动结束大招触发"
				});
			}
		}
		else
		{
			InputType = inputType;
		}
	}

	public float GetMinAttrValue()
	{
		return 22857f;
	}

	public int GetNextGenCircleIndex()
	{
		return NextGenCircleIndex;
	}

	public int GetNextEndCircleIndex()
	{
		return NextEndCircleIndex;
	}

	public bool GetIsUltraSkillState()
	{
		return IsUltraSkillState;
	}
}
