using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class RoleAudioController : ControllerBase
{
	private List<int>? FixHookSkillList;

	private List<int>? SuperSprintStartSkillList;

	private List<int>? SuperSprintEndSkillList;

	private CharacterActorComponent? ActorComponent;

	private RoleAudioComponent? AudioComponent;

	private double LowStrengthPercentage;

	private readonly HashSet<int> SkillAudioId = new HashSet<int>();

	private readonly Dictionary<ERoleAudioType, RoleAudioCoolDownTime> IntervalCoolDownTimeMap = new Dictionary<ERoleAudioType, RoleAudioCoolDownTime>();

	private int IntervalTime = 500;

	private double LastTime;

	private bool LastSetDynamicTrace;

	private bool UpdateDynamicTrace;

	private bool ForceUpdateDynamicTrace;

	private int RoleAudioIgnoreType;

	private readonly List<string> LastAudioEvents = new List<string>();

	private readonly List<string> CacheList = new List<string>();

	private int AccelerateAudioHandle;

	private List<int>? DodgeProgressionAudioResetList;

	private List<int>? DodgeProgressionAudioTimesList;

	private List<string>? DodgeProgressionAudioEventList;

	private double LastDodgeTime;

	private int LastDodgeLevelIndex;

	private int CurrentDodgeTimes;

	private static RoleAudioController? _Instance;

	public static RoleAudioController Instance => _Instance;

	private void InitCoolDownMap()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		ERoleAudioType[] array = new ERoleAudioType[17]
		{
			ERoleAudioType.Global,
			ERoleAudioType.FastClimb,
			ERoleAudioType.Glide,
			ERoleAudioType.ClimbLeap,
			ERoleAudioType.StrengthChangeTired,
			ERoleAudioType.StrengthChangeTiredLow,
			ERoleAudioType.UseHookSkill,
			ERoleAudioType.ScanTreasureBox,
			ERoleAudioType.OpenTreasureBox,
			ERoleAudioType.VisionMorph,
			ERoleAudioType.VisionSummon,
			ERoleAudioType.Dodge,
			ERoleAudioType.Parry,
			ERoleAudioType.EnterBattle,
			ERoleAudioType.UnderAttack,
			ERoleAudioType.KnockUp,
			ERoleAudioType.Accelerate
		};
		foreach (ERoleAudioType eRoleAudioType in array)
		{
			IntervalCoolDownTimeMap[eRoleAudioType] = new RoleAudioCoolDownTime(eRoleAudioType);
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("FixHookSkillList");
		if (intArrayConfig != null)
		{
			FixHookSkillList = new List<int>();
			FixHookSkillList.AddRange(intArrayConfig);
		}
		IReadOnlyList<int> intArrayConfig2 = ConfigCommonParamById.GetIntArrayConfig("SuperSprintStartSkillList");
		if (intArrayConfig2 != null)
		{
			SuperSprintStartSkillList = new List<int>();
			SuperSprintStartSkillList.AddRange(intArrayConfig2);
		}
		IReadOnlyList<int> intArrayConfig3 = ConfigCommonParamById.GetIntArrayConfig("SuperSprintEndSkillList");
		if (intArrayConfig3 != null)
		{
			SuperSprintEndSkillList = new List<int>();
			SuperSprintEndSkillList.AddRange(intArrayConfig3);
		}
		IReadOnlyList<SkillAudioEvent> configList = ConfigSkillAudioEventAll.GetConfigList(true);
		if (configList == null || configList.Count <= 0)
		{
			return;
		}
		foreach (SkillAudioEvent item in configList)
		{
			SkillAudioEvent current = item;
			SkillAudioId.Add(current.Id);
		}
	}

	protected override bool OnInit()
	{
		InitCoolDownMap();
		InitDodgeProgressionParams();
		LowStrengthPercentage = (double)ConfigCommonParamById.GetIntConfig("LowEndurancePercent").GetValueOrDefault() / 10000.0;
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<int>(EEventName.OpenTreasureBox, OnOpenTreasureBox);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.Strength, OnStrengthChanged);
		Net.Instance.Register((ENotifyMessageId)23430, (Action<IMessage, CallbackStatus>)OnUpdateAudioIgnoreNotify);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (UpdateDynamicTrace)
		{
			UpdateAudioDynamicTrace();
			LastTime = Time.Instance.Now;
		}
		else if (Global.BaseCharacter != null && ActorComponent != null && GameModeModel.Instance.WorldDone && !GameModeModel.Instance.IsTeleport)
		{
			BaseMoveComponent? moveComp = ActorComponent.MoveComp;
			if (moveComp != null && moveComp.IsMoving)
			{
				IntervalTime = 50;
			}
			else
			{
				IntervalTime = 500;
			}
			if (!(Time.Instance.Now - LastTime < (double)IntervalTime))
			{
				LastTime = Time.Instance.Now;
				SetUpdateAudioDynamicTrace();
			}
		}
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OpenTreasureBox, (Delegate)new Action<int>(OnOpenTreasureBox));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.Strength, OnStrengthChanged);
		Net.Instance.UnRegister((ENotifyMessageId)23430);
		return true;
	}

	public void SetUpdateAudioDynamicTrace(bool force = false)
	{
		ForceUpdateDynamicTrace = force;
		if (!UpdateDynamicTrace)
		{
			UpdateDynamicTrace = true;
			LastSetDynamicTrace = false;
		}
	}

	private void UpdateAudioDynamicTrace()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null)
		{
			LastSetDynamicTrace = false;
			UpdateDynamicTrace = false;
		}
		else if (!LastSetDynamicTrace)
		{
			if (ActorComponent != null)
			{
				FVectorDouble actorLocation = ActorComponent.ActorLocation;
				audioEnvironmentSubsystem.D_DynamicReverbTrace(ref actorLocation, ForceUpdateDynamicTrace);
				ForceUpdateDynamicTrace = false;
				LastSetDynamicTrace = true;
			}
			else
			{
				UpdateDynamicTrace = false;
			}
		}
		else
		{
			audioEnvironmentSubsystem.DynamicReverbApply();
			LastSetDynamicTrace = false;
			UpdateDynamicTrace = false;
			if (ForceUpdateDynamicTrace)
			{
				SetUpdateAudioDynamicTrace(force: true);
			}
		}
	}

	public int PlayRoleAudio(Entity entity, ERoleAudioType type, Action<EAkCallbackType, UAkCallbackInfo?>? callback = null)
	{
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		RoleAudioComponent roleAudioComponent = ((entity != null) ? entity.GetComponent<RoleAudioComponent>() : null);
		UAkComponent val = roleAudioComponent?.GetAkComponent();
		if (entity == null || characterActorComponent == null || roleAudioComponent == null || val == null || !roleAudioComponent.IsConfig())
		{
			return 0;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.禁止播放功能语音"]))
		{
			return 0;
		}
		if (type == ERoleAudioType.Dodge)
		{
			UpdateDodgeAudioEvent(entity);
		}
		if (type == ERoleAudioType.VisionMorph || type == ERoleAudioType.VisionSummon)
		{
			BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
			if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["幻象.Common.禁止播放语音"]))
			{
				return 0;
			}
		}
		return OnPlayRoleAudio(characterActorComponent.CreatureData.GetPbDataId(), ((ObjectBase)entity).Id, val, type, GetRoleAudioConfig(type, roleAudioComponent.GetConfig()), callback);
	}

	private int OnPlayRoleAudio(int roleId, int entityId, UAkComponent akComponent, ERoleAudioType type, string eventName, Action<EAkCallbackType, UAkCallbackInfo?>? callback = null)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && val.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.禁止播放功能语音"]) == true)
		{
			return 0;
		}
		if (!IntervalCoolDownTimeMap.TryGetValue(ERoleAudioType.Global, out RoleAudioCoolDownTime value) || !value.CheckCoolDownTime(roleId, entityId, update: false, log: false))
		{
			return 0;
		}
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && ((EntityComponent)actorComponent).Entity.GetComponent<BaseMoveComponent>()?.IsInRoll() == true)
		{
			return 0;
		}
		if (!IntervalCoolDownTimeMap.TryGetValue(type, out RoleAudioCoolDownTime value2))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[RoleAudio] IntervalCoolDownTimeMap没注册音频配置数据", new ReadOnlySpan<(string, object)>(("AudioType", (object)GetRoleAudioTypeDesc(type))));
			return 0;
		}
		if ((value2.GroupId & RoleAudioIgnoreType) != 0)
		{
			return 0;
		}
		if (string.IsNullOrEmpty(eventName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("RoleId", roleId);
			buffer[1] = ("Event", eventName);
			buffer[2] = ("Owner", ((UActorComponent)akComponent).GetOwner());
			buffer[3] = ("AudioType", GetRoleAudioTypeDesc(type));
			instance.Warn((ELogModule)34, (ELogAuthor)43, "[RoleAudio] event为空 在尝试播放角色未配置的语音", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (value2.CheckCoolDownTime(roleId, entityId))
		{
			value.RefreshCoolDownTime(entityId);
			if (callback != null)
			{
				return AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)new PostEventArgs
				{
					CallbackMask = (ECallbackMask)1,
					CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						callback(callbackType, callbackInfo);
					}
				});
			}
			return AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)null);
		}
		return 0;
	}

	public void RefreshPlayAudioCooldownTime(ERoleAudioType type, int entityId)
	{
		if (!IntervalCoolDownTimeMap.TryGetValue(type, out RoleAudioCoolDownTime value))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[RoleAudio] IntervalCoolDownTimeMap没注册音频配置数据", new ReadOnlySpan<(string, object)>(("AudioType", (object)GetRoleAudioTypeDesc(type))));
		}
		else
		{
			value.RefreshCoolDownTime(entityId);
		}
	}

	private void OnUpdateAudioIgnoreNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RoleSceneVoiceSwitchNotify val = (RoleSceneVoiceSwitchNotify)msg;
		RoleAudioIgnoreType = val.VoiceGroupData;
	}

	private void OnUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		Entity val = EntitySystem.Instance.Get(charId);
		if (val != null)
		{
			List<int>? fixHookSkillList = FixHookSkillList;
			if ((fixHookSkillList != null && fixHookSkillList.Contains(skillId)) || skillId == 210001)
			{
				PlayRoleAudio(val, ERoleAudioType.UseHookSkill);
			}
			List<int>? superSprintStartSkillList = SuperSprintStartSkillList;
			if (superSprintStartSkillList != null && superSprintStartSkillList.Contains(skillId))
			{
				OnPlayAccelerateAudio(val, ECharMoveState.Sprint, ECharPositionState.Ground);
			}
			List<int>? superSprintEndSkillList = SuperSprintEndSkillList;
			if (superSprintEndSkillList != null && superSprintEndSkillList.Contains(skillId))
			{
				RefreshPlayAudioCooldownTime(ERoleAudioType.Global, ((ObjectBase)val).Id);
			}
		}
	}

	private void OnUpdateSceneTeam()
	{
		CacheList.Clear();
		CacheList.AddRange(LastAudioEvents);
		LastAudioEvents.Clear();
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			WorldEntity? entity = teamEntity.Entity;
			RoleAudioComponent roleAudioComponent = ((entity != null) ? ((Entity)entity).CheckGetComponent<RoleAudioComponent>() : null);
			if (roleAudioComponent != null && roleAudioComponent.IsConfig())
			{
				string text = roleAudioComponent?.GetFootstepEvent();
				if (text != null && !LastAudioEvents.Contains(text))
				{
					LastAudioEvents.Add(text);
				}
				string text2 = roleAudioComponent?.GetFoleyEvent();
				if (text2 != null && !LastAudioEvents.Contains(text2))
				{
					LastAudioEvents.Add(text2);
				}
			}
		}
		foreach (string cache in CacheList)
		{
			if (!LastAudioEvents.Contains(cache))
			{
				AudioSystem.Instance.ReleaseAudioEvent(cache);
			}
		}
		foreach (string lastAudioEvent in LastAudioEvents)
		{
			if (!CacheList.Contains(lastAudioEvent))
			{
				AudioSystem.Instance.PreloadAudioEvent(lastAudioEvent);
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		WorldEntity? entity = newEntity.Entity;
		ActorComponent = ((entity != null) ? ((Entity)entity).CheckGetComponent<CharacterActorComponent>() : null);
		WorldEntity? entity2 = newEntity.Entity;
		AudioComponent = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<RoleAudioComponent>() : null);
		RoleAudioComponent? audioComponent = AudioComponent;
		if (audioComponent != null && audioComponent.IsConfig())
		{
			AudioSystem.Instance.SetState("role_name", AudioComponent.GetConfigName(), true);
		}
		UAkComponent val = AudioComponent?.GetAkComponent();
		if (val != null)
		{
			AudioSystem.Instance.PostEvent("scene_role_switched_front", val, (Nullable)null);
		}
	}

	private void OnOpenTreasureBox(int entityId)
	{
		if (ActorComponent != null)
		{
			PlayRoleAudio(((EntityComponent)ActorComponent).Entity, ERoleAudioType.OpenTreasureBox);
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attrId, float newValue, float oldValue)
	{
		if (attrId != EFormationAttributeId.Strength || newValue > oldValue)
		{
			return;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance != null && instance.ChangingRole)
		{
			return;
		}
		double num = FormationAttributeController.Instance.GetMax(EFormationAttributeId.Strength);
		if ((double)newValue / num > LowStrengthPercentage)
		{
			return;
		}
		UAkComponent val = AudioComponent?.GetAkComponent();
		string text = AudioComponent?.GetLowStrengthEvent();
		if (ActorComponent == null || val == null || text == null || !IntervalCoolDownTimeMap.TryGetValue(ERoleAudioType.StrengthChangeTired, out RoleAudioCoolDownTime value) || !IntervalCoolDownTimeMap.TryGetValue(ERoleAudioType.StrengthChangeTiredLow, out RoleAudioCoolDownTime value2))
		{
			return;
		}
		int pbDataId = ActorComponent.CreatureData.GetPbDataId();
		int id = ((ObjectBase)((EntityComponent)ActorComponent).Entity).Id;
		if (value.CheckCoolDownTime(pbDataId, id, update: false, log: false) && value2.CheckCoolDownTime(pbDataId, id, update: false, log: false))
		{
			bool flag = false;
			if ((!((double)oldValue / num > LowStrengthPercentage)) ? value2.CheckCoolDownTime(pbDataId, id) : value.CheckCoolDownTime(pbDataId, id))
			{
				OnPlayRoleAudio(ActorComponent.CreatureData.GetPbDataId(), id, val, ERoleAudioType.StrengthChangeTired, text);
			}
		}
	}

	public void OnPlayerIsHit(Entity entity)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		ResetDodgeAudioLevel();
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			PlayRoleAudio(entity, ERoleAudioType.UnderAttack);
		}), (Stat)null, (string)null);
	}

	public void OnPlayerEnterFight(Entity entity, double distance)
	{
		if (!(distance < 1000.0) && ((ObjectBase)entity).Id == Global.BaseCharacter?.EntityId)
		{
			PlayRoleAudio(entity, ERoleAudioType.EnterBattle);
		}
	}

	public void OnMoveStateChange(ECharMoveState state, Entity entity)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		switch (state)
		{
		case ECharMoveState.Glide:
			PlayRoleAudio(entity, ERoleAudioType.Glide);
			break;
		case ECharMoveState.KnockUp:
			PlayRoleAudio(entity, ERoleAudioType.KnockUp);
			break;
		case ECharMoveState.FastClimb:
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				PlayRoleAudio(entity, ERoleAudioType.FastClimb);
			}), (Stat)null, (string)null);
			break;
		}
		InterruptAccelerateAudio(state, entity);
	}

	public void OnPlayerDies(Entity entity)
	{
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		RoleAudioComponent roleAudioComponent = ((entity != null) ? entity.GetComponent<RoleAudioComponent>() : null);
		UAkComponent val = roleAudioComponent?.GetAkComponent();
		if (entity != null && characterActorComponent != null && roleAudioComponent != null && val != null && roleAudioComponent.IsConfig() && ((ObjectBase)entity).Id == Global.BaseCharacter?.EntityId)
		{
			AudioSystem.Instance.PostEvent(roleAudioComponent.GetDeathEvent(), val, (Nullable)null);
		}
	}

	public void OnPlayAccelerateAudio(Entity entity, ECharMoveState moveState, ECharPositionState positionState, int? movementMode = null, int? customMode = null)
	{
		if (!FormationDataController.Instance.GlobalIsInFight && moveState == ECharMoveState.Sprint)
		{
			AccelerateAudioHandle = PlayRoleAudio(entity, ERoleAudioType.Accelerate, (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				AccelerateAudioHandle = 0;
			});
		}
	}

	private void InterruptAccelerateAudio(ECharMoveState state, Entity entity)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (AccelerateAudioHandle != 0 && AccelerateAudioHandle == 0)
		{
			_ = entity.GetComponent<BaseUnifiedStateComponent>().PositionState;
			if (state != ECharMoveState.Sprint)
			{
				AudioSystem.Instance.ExecuteAction(AccelerateAudioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 1000
				});
				AccelerateAudioHandle = 0;
			}
		}
	}

	private void InitDodgeProgressionParams()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("DodgeProgressionAudioResetList");
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("DodgeProgressionAudioEventList");
		IReadOnlyList<int> intArrayConfig2 = ConfigCommonParamById.GetIntArrayConfig("DodgeProgressionAudioTimesList");
		if (stringArrayConfig != null && intArrayConfig2 != null && intArrayConfig != null)
		{
			DodgeProgressionAudioResetList = new List<int>();
			DodgeProgressionAudioEventList = new List<string>();
			DodgeProgressionAudioTimesList = new List<int>();
			DodgeProgressionAudioResetList.AddRange(intArrayConfig);
			DodgeProgressionAudioEventList.AddRange(stringArrayConfig);
			DodgeProgressionAudioTimesList.AddRange(intArrayConfig2);
		}
	}

	private void UpdateDodgeAudioEvent(Entity entity)
	{
		if (DodgeProgressionAudioResetList == null || DodgeProgressionAudioResetList.Count == 0 || DodgeProgressionAudioEventList == null || DodgeProgressionAudioEventList.Count == 0 || DodgeProgressionAudioTimesList == null || DodgeProgressionAudioTimesList.Count == 0)
		{
			return;
		}
		RoleAudioComponent roleAudioComponent = ((entity != null) ? entity.GetComponent<RoleAudioComponent>() : null);
		UAkComponent val = roleAudioComponent?.GetAkComponent();
		if (entity == null || roleAudioComponent == null || val == null)
		{
			return;
		}
		double now = Time.Instance.Now;
		double num = now - LastDodgeTime;
		int num2 = ((LastDodgeLevelIndex < DodgeProgressionAudioResetList.Count) ? DodgeProgressionAudioResetList[LastDodgeLevelIndex] : DodgeProgressionAudioResetList[0]);
		if (LastDodgeTime > 0.0 && num >= (double)num2)
		{
			CurrentDodgeTimes = 0;
		}
		int num3 = 0;
		for (int num4 = DodgeProgressionAudioTimesList.Count - 1; num4 >= 0; num4--)
		{
			if (CurrentDodgeTimes >= DodgeProgressionAudioTimesList[num4])
			{
				num3 = num4;
				break;
			}
		}
		string text = DodgeProgressionAudioEventList[num3];
		AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
		CurrentDodgeTimes++;
		LastDodgeLevelIndex = num3;
		LastDodgeTime = now;
	}

	public void ResetDodgeAudioLevel()
	{
		CurrentDodgeTimes = 0;
	}

	public bool CheckSkillAudioId(long id)
	{
		return SkillAudioId.Contains((int)id);
	}

	public string GetRoleAudioConfig(ERoleAudioType type, Nullable config)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (!config.HasValue)
		{
			return "";
		}
		RoleSkinAudio value;
		switch (type)
		{
		case ERoleAudioType.FastClimb:
			value = config.Value;
			return value.FastClimbEvent;
		case ERoleAudioType.Glide:
			value = config.Value;
			return value.EnterGlideEvent;
		case ERoleAudioType.ClimbLeap:
			value = config.Value;
			return value.ClimbLeapEvent;
		case ERoleAudioType.UseHookSkill:
			value = config.Value;
			return value.UseExploreHookEvent;
		case ERoleAudioType.ScanTreasureBox:
			value = config.Value;
			return value.ScanTreasureBoxEvent;
		case ERoleAudioType.OpenTreasureBox:
			value = config.Value;
			return value.OpenTreasureBoxEvent;
		case ERoleAudioType.VisionMorph:
			value = config.Value;
			return value.VisionMorphEvent;
		case ERoleAudioType.VisionSummon:
			value = config.Value;
			return value.VisionSummonEvent;
		case ERoleAudioType.Dodge:
			value = config.Value;
			return value.ExtremeDodgeEvent;
		case ERoleAudioType.Parry:
			value = config.Value;
			return value.ParryEvent;
		case ERoleAudioType.EnterBattle:
			value = config.Value;
			return value.EnterBattleEvent;
		case ERoleAudioType.UnderAttack:
			value = config.Value;
			return value.UnderAttackEvent;
		case ERoleAudioType.KnockUp:
			value = config.Value;
			return value.KnockUpEvent;
		case ERoleAudioType.Accelerate:
			value = config.Value;
			return value.AccelerateEvent;
		default:
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[RoleAudio] 错误的类型", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return "";
		}
	}

	public string GetRoleAudioTypeDesc(ERoleAudioType type)
	{
		switch (type)
		{
		case ERoleAudioType.Global:
			return "全局";
		case ERoleAudioType.FastClimb:
			return "快速攀爬";
		case ERoleAudioType.Glide:
			return "滑翔";
		case ERoleAudioType.ClimbLeap:
			return "跨越";
		case ERoleAudioType.StrengthChangeTired:
		case ERoleAudioType.StrengthChangeTiredLow:
			return "体力变化";
		case ERoleAudioType.UseHookSkill:
			return "使用钩锁技能";
		case ERoleAudioType.ScanTreasureBox:
			return "扫描到宝箱";
		case ERoleAudioType.OpenTreasureBox:
			return "开宝箱";
		case ERoleAudioType.VisionMorph:
			return "幻象变身";
		case ERoleAudioType.VisionSummon:
			return "幻象召唤";
		case ERoleAudioType.Dodge:
			return "闪避";
		case ERoleAudioType.Parry:
			return "弹反";
		case ERoleAudioType.EnterBattle:
			return "进战";
		case ERoleAudioType.UnderAttack:
			return "受击";
		case ERoleAudioType.KnockUp:
			return "被击飞";
		case ERoleAudioType.Accelerate:
			return "加速";
		default:
			return "未定义";
		}
	}

	public static RoleAudioController GetOrCreateInstance()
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
		_Instance = new RoleAudioController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleAudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
