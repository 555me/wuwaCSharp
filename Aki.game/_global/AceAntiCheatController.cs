using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

[TickController(0)]
public class AceAntiCheatController : ControllerBase
{
	private const int POSTICKTIME = 1000;

	private const int POSTICKCOUNT = 120;

	private const int MINSPEEDINIT = 999999;

	private long SecFbRoundLogId = -1L;

	private long SecRoleFightFlowBigWorldLogId = -1L;

	private long SecRoleFightFlowInstLogId = -1L;

	private long SecWorldInfoFlowLogId = -1L;

	private long SecWorldFlowLogId = -1L;

	private List<InputLayer>? InputLayers;

	private double SecFbRoundStartTime;

	private int AvgSpeed;

	private int MinSpeed;

	private int MaxSpeed;

	private int CurSpeedCount;

	private bool NeedColletSpeed;

	private bool NeedColletPos;

	private float PosTickTime;

	private List<SceneTeamRole>? FightRoleList;

	private Dictionary<long, SecRoleFightFlowData>? FightRoleInfoMap;

	private double ChangeRoleTimeStamp;

	private long? CurGlobalRoleCreatureId;

	private TimerHandle? EndSecWorldInfoFlowTimerId;

	private static AceAntiCheatController? _Instance;

	public static AceAntiCheatController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)22474, (Action<IMessage, CallbackStatus>)BattleAntiCheatingLogNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22474);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (NeedColletSpeed)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			double? num;
			if (baseCharacter == null)
			{
				num = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				num = ((characterActorComponent != null) ? new double?(characterActorComponent.ActorVelocityProxy.Size()) : ((double?)null));
			}
			double? num2 = num;
			int num3 = (int)num2.GetValueOrDefault();
			if (num3 > 0)
			{
				AvgSpeed = (CurSpeedCount * AvgSpeed + num3) / (CurSpeedCount + 1);
				CurSpeedCount++;
				if (num3 < MinSpeed)
				{
					MinSpeed = num3;
				}
				if (num3 > MaxSpeed)
				{
					MaxSpeed = num3;
				}
			}
		}
		if (!NeedColletPos || FightRoleInfoMap == null)
		{
			return;
		}
		PosTickTime += delta;
		if (!(PosTickTime > 1000f))
		{
			return;
		}
		PosTickTime -= 1000f;
		foreach (long key in FightRoleInfoMap.Keys)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(key);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<BaseActorComponent>()?.ActorLocationProxy);
			}
			Vector val = (Vector)obj;
			if (val != null)
			{
				RepeatedField<Vector> posList = FightRoleInfoMap[key].PosList;
				posList.Add(val.ToProtocolVector());
				if (posList.Count > 120)
				{
					NeedColletPos = false;
				}
			}
		}
	}

	private void BattleAntiCheatingLogNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		BattleAntiCheatingLogNotify val = (BattleAntiCheatingLogNotify)msg;
		long logId = val.LogId;
		AceBattleAntiCheatingLogType val2 = (AceBattleAntiCheatingLogType)val.LogType;
		switch ((int)val2)
		{
		case 1:
			StartSecFbRound(logId);
			break;
		case 2:
			EndSecFbRound(logId);
			break;
		case 3:
			StartSecRoleFightFlowBigWorld(logId);
			break;
		case 4:
			EndSecRoleFightFlowBigWorld(logId);
			break;
		case 5:
			StartSecRoleFightFlowInst(logId);
			break;
		case 6:
			EndSecRoleFightFlowInst(logId);
			break;
		case 7:
			StartSecWorldInfoFlow(logId, val.TimoutSpan);
			break;
		case 8:
			EndSecWorldInfoFlow(logId);
			break;
		case 9:
			StartSecWorldFlow(logId);
			break;
		case 10:
			EndSecWorldFlow(logId);
			break;
		default:
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "UnknownAntiCheatingLogType", new ReadOnlySpan<(string, object)>(("Type", (object)val.LogType)));
			break;
		case 0:
			break;
		}
	}

	private List<SceneTeamRole>? GetRoleList()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		if (id == 0)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "StartSecFbRound playerId Error", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return SceneTeamModel.Instance?.GetTeamPlayerData(id.GetValueOrDefault())?.GetGroup(ETeamGroupType.Battle)?.GetRoleList();
	}

	private void StartSecFbRound(long logId)
	{
		if (SecFbRoundLogId > 0)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartSecFbRound repeat", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		SecFbRoundLogId = logId;
		SecFbRoundStartTime = Time.Instance.WorldTime;
		SecFBRoundStartFlowRequest val = SecFBRoundStartFlowRequest.Create();
		val.LogId = logId;
		val.ClientStartTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		List<SceneTeamRole> roleList = GetRoleList();
		if (roleList == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "StartSecFbRound roleList Error", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		val.SrvFighter1Info = ((roleList.Count > 0) ? GetSrvFighterInfo(roleList[0]) : null);
		val.SrvFighter2Info = ((roleList.Count > 1) ? GetSrvFighterInfo(roleList[1]) : null);
		val.SrvFighter3Info = ((roleList.Count > 2) ? GetSrvFighterInfo(roleList[2]) : null);
		val.SrvFighter4Info = ((roleList.Count > 3) ? GetSrvFighterInfo(roleList[3]) : null);
		SetCollectSpeed(isStart: true);
		Net.Instance.Call((ERequestMessageId)28159, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private SrvFighterInfo GetSrvFighterInfo(SceneTeamRole sceneTeamRole)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected I4, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		SrvFighterInfo val = SrvFighterInfo.Create();
		RoleInstance roleInstance = RoleModel.Instance?.GetRoleInstanceById(sceneTeamRole.RoleId);
		RoleLevelData roleLevelData = roleInstance?.GetLevelData();
		val.Breakthrough = roleLevelData?.GetBreachLevel() ?? 0;
		val.Level = roleLevelData?.GetLevel() ?? 0;
		val.Exp = roleLevelData?.GetExp() ?? 0;
		val.RoleId = sceneTeamRole.RoleId;
		EntityHandle? entity = CreatureModel.Instance.GetEntity(sceneTeamRole.CreatureDataId);
		object obj;
		if (entity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAttributeComponent>() : null);
		}
		BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
		if (baseAttributeComponent != null)
		{
			List<PropConfig> list = new List<PropConfig>();
			foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
			{
				PropConfig val2 = PropConfig.Create();
				val2.Id = (int)allAttributeId;
				val2.Value = baseAttributeComponent.GetCurrentValue(allAttributeId);
				list.Add(val2);
			}
			val.PropDataList.AddRange((IEnumerable<PropConfig>)list);
		}
		RoleSkillData roleSkillData = roleInstance?.GetSkillData();
		Skill[] array = roleSkillData?.GetSkillList();
		if (roleSkillData != null && array != null)
		{
			List<SrvFighterSkillInfo> list2 = new List<SrvFighterSkillInfo>();
			Skill[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Skill val3 = array2[i];
				SrvFighterSkillInfo val4 = SrvFighterSkillInfo.Create();
				val4.SkillId = val3.Id;
				val4.Level = roleSkillData.GetSkillLevel(val3.Id);
				list2.Add(val4);
			}
			val.SrvFighterSkillInfo.AddRange((IEnumerable<SrvFighterSkillInfo>)list2);
		}
		return val;
	}

	private void SetCollectSpeed(bool isStart)
	{
		NeedColletSpeed = isStart;
		CurSpeedCount = 0;
		AvgSpeed = 0;
		MaxSpeed = 0;
		MinSpeed = 999999;
	}

	private void EndSecFbRound(long logId)
	{
		if (SecFbRoundLogId != logId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("logId", logId);
			buffer[1] = ("SecFbRoundLogId", SecFbRoundLogId);
			instance.Error((ELogModule)18, (ELogAuthor)36, "EndSecFbRound logId Error", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SecFBRoundEndFlowReportRequest val = SecFBRoundEndFlowReportRequest.Create();
		val.LogId = logId;
		val.ClientEndTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		val.RoundTimeUse = (long)(Time.Instance.WorldTime - SecFbRoundStartTime);
		val.SpeedMax = MaxSpeed;
		val.SpeedMin = ((MinSpeed != 999999) ? MinSpeed : 0);
		val.SpeedAvg = AvgSpeed;
		SetCollectSpeed(isStart: false);
		Net.Instance.Call((ERequestMessageId)18687, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		SecFbRoundLogId = -1L;
	}

	private void StartSecRoleFightFlowBigWorld(long logId)
	{
		if (SecRoleFightFlowBigWorldLogId > 0)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartSecRoleFightFlowBigWorld repeat", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		StartColletRoleFightFlow();
		SecRoleFightFlowBigWorldLogId = logId;
	}

	private void EndSecRoleFightFlowBigWorld(long logId)
	{
		if (SecRoleFightFlowBigWorldLogId != logId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("logId", logId);
			buffer[1] = ("SecRoleFightFlowBigWorldLogId", SecRoleFightFlowBigWorldLogId);
			instance.Error((ELogModule)18, (ELogAuthor)36, "EndSecRoleFightFlowBigWorld logId Error", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SendRoleFightFlowRequest(logId, (AceBattleAntiCheatingLogType)4);
			SecRoleFightFlowBigWorldLogId = -1L;
		}
	}

	private void OnAnyCurrentValueChange(EAttributeType attrId, float oldValue, float newValue)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected I4, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between I4 and Unknown
		if (FightRoleInfoMap == null)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "SetNewAttrMaxValue FightRoleInfoMap nil", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (long key in FightRoleInfoMap.Keys)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(key);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAttributeComponent>() : null);
			}
			float num = ((BaseAttributeComponent)obj)?.GetCurrentValue(attrId) ?? 0f;
			SrvFighterInfo fighterInfoMax = FightRoleInfoMap[key].FighterInfoMax;
			PropConfig val = ((fighterInfoMax != null) ? fighterInfoMax.PropDataList[attrId - 1] : null);
			if (val != null && val.Id == (int)attrId && val.Value < num)
			{
				val.Value = num;
			}
		}
	}

	private void OnDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		if (FightRoleInfoMap == null)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "OnDamage FightRoleInfoMap nil", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float damage = damageResult.Damage;
		if (damage == 0f)
		{
			return;
		}
		int num = (int)(0f - damage);
		foreach (long key in FightRoleInfoMap.Keys)
		{
			if (attacker.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() != key)
			{
				continue;
			}
			SecRoleFightFlowData val = FightRoleInfoMap[key];
			val.RoundFighterDpsTotal = num + val.RoundFighterDpsTotal;
			val.RoundFighterDpsCount += 1;
			val.RoundFighterAtkMissTotal += ((requirements.IsImmune == true) ? 1 : 0);
			if (requirements.IsCritical == true)
			{
				val.RoundFighterPlayerCritCount += 1;
				if (num > val.RoundFighterDamage2Max)
				{
					val.RoundFighterDamage2Max = num;
				}
				if (num < val.RoundFighterDamage2Min)
				{
					val.RoundFighterDamage2Min = num;
				}
			}
			else
			{
				if (num > val.RoundFighterDamage1Max)
				{
					val.RoundFighterDamage1Max = num;
				}
				if (num < val.RoundFighterDamage1Min)
				{
					val.RoundFighterDamage1Min = num;
				}
			}
		}
	}

	private void OnCharInputPress(EInputAction action, float time)
	{
		if (CurGlobalRoleCreatureId.HasValue && FightRoleInfoMap != null && FightRoleInfoMap.TryGetValue(CurGlobalRoleCreatureId.Value, out SecRoleFightFlowData value))
		{
			switch (action)
			{
			case 4:
			{
				SecRoleFightFlowData val6 = value;
				val6.RoundFighterButtonClickCountATK += 1;
				break;
			}
			case 5:
			{
				SecRoleFightFlowData val5 = value;
				val5.RoundFighterButtonClickCountDodge += 1;
				break;
			}
			case 1:
			{
				SecRoleFightFlowData val4 = value;
				val4.RoundFighterButtonClickCountJump += 1;
				break;
			}
			case 8:
			{
				SecRoleFightFlowData val3 = value;
				val3.RoundFighterButtonClickCount1 += 1;
				break;
			}
			case 9:
			{
				SecRoleFightFlowData val2 = value;
				val2.RoundFighterButtonClickCount2 += 1;
				break;
			}
			case 6:
			{
				SecRoleFightFlowData val = value;
				val.RoundFighterButtonClickCount3 += 1;
				break;
			}
			case 2:
			case 3:
			case 7:
				break;
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (oldEntityHandle != null && FightRoleInfoMap != null)
		{
			WorldEntity? entity = oldEntityHandle.Entity;
			long? num = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
			if (num.HasValue && FightRoleInfoMap.TryGetValue(num.Value, out SecRoleFightFlowData value))
			{
				long residentTimeTotal = value.ResidentTimeTotal;
				value.ResidentTimeTotal = (long)(Time.Instance.WorldTime - ChangeRoleTimeStamp + (double)residentTimeTotal);
			}
			ChangeRoleTimeStamp = Time.Instance.WorldTime;
			WorldEntity? entity2 = newEntityHandle.Entity;
			CurGlobalRoleCreatureId = ((entity2 == null) ? ((long?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		}
	}

	private void StartColletRoleFightFlow()
	{
		List<SceneTeamRole> roleList = GetRoleList();
		if (roleList == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "StartColletRoleFightFlow roleList Error", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FightRoleList = roleList;
		foreach (SceneTeamRole item in roleList)
		{
			if (FightRoleInfoMap == null)
			{
				FightRoleInfoMap = new Dictionary<long, SecRoleFightFlowData>();
			}
			if (!FightRoleInfoMap.ContainsKey(item.CreatureDataId))
			{
				SecRoleFightFlowData val = SecRoleFightFlowData.Create();
				val.SrvFighterID = item.RoleId;
				FightRoleInfoMap[item.CreatureDataId] = val;
			}
			SrvFighterInfo srvFighterInfo = GetSrvFighterInfo(item);
			FightRoleInfoMap[item.CreatureDataId].FighterInfoMax = srvFighterInfo;
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(item.CreatureDataId)?.Entity;
			if (worldEntity == null)
			{
				Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartColletRoleFightFlow roleEntity Error", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			((Entity)worldEntity).GetComponent<BaseAttributeComponent>()?.AddGeneralListener(OnAnyCurrentValueChange);
			if (!EventSystem.Instance.HasWithTarget((object)worldEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamage)))
			{
				EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(worldEntity, EEventName.CharDamage, OnDamage);
			}
			NeedColletPos = true;
			AddAceAntiCheatInputLayer(((ObjectBase)worldEntity).Id);
		}
		ChangeRoleTimeStamp = Time.Instance.WorldTime;
		EntityHandle handle = CharacterModel.Instance.GetHandle(Global.BaseCharacter?.EntityId ?? 0);
		long? curGlobalRoleCreatureId;
		if (handle == null)
		{
			curGlobalRoleCreatureId = null;
		}
		else
		{
			WorldEntity? entity = handle.Entity;
			curGlobalRoleCreatureId = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		}
		CurGlobalRoleCreatureId = curGlobalRoleCreatureId;
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	private void SendRoleFightFlowRequest(long logId, AceBattleAntiCheatingLogType logType)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (FightRoleList == null || FightRoleInfoMap == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "SendRoleFightFlowRequest List Error", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SecRoleFightFlowRequest val = SecRoleFightFlowRequest.Create();
		val.LogId = logId;
		val.ClientTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		List<SecRoleFightFlowData> list = new List<SecRoleFightFlowData>();
		EntityHandle? handle = CharacterModel.Instance.GetHandle(Global.BaseCharacter?.EntityId ?? 0);
		long? num;
		if (handle == null)
		{
			num = null;
		}
		else
		{
			WorldEntity? entity = handle.Entity;
			num = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		}
		long? num2 = num;
		if (num2.HasValue && FightRoleInfoMap.TryGetValue(num2.Value, out SecRoleFightFlowData value))
		{
			long residentTimeTotal = value.ResidentTimeTotal;
			value.ResidentTimeTotal = (long)(Time.Instance.WorldTime - ChangeRoleTimeStamp + (double)residentTimeTotal);
		}
		foreach (SecRoleFightFlowData value2 in FightRoleInfoMap.Values)
		{
			list.Add(value2);
		}
		val.SecRoleFightFlowDataList.AddRange((IEnumerable<SecRoleFightFlowData>)list);
		val.LogType = logType;
		Net.Instance.Call((ERequestMessageId)17828, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		foreach (SceneTeamRole fightRole in FightRoleList)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(fightRole.CreatureDataId)?.Entity;
			if (worldEntity == null)
			{
				Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartColletRoleFightFlow roleEntity Error", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			((Entity)worldEntity).GetComponent<BaseAttributeComponent>()?.RemoveGeneralListener(OnAnyCurrentValueChange);
			EventSystem.Instance.RemoveWithTarget((object)worldEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamage));
			NeedColletPos = false;
		}
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		RemoveAceAntiCheatInputLayer();
		FightRoleInfoMap = null;
		FightRoleList = null;
	}

	private void StartSecRoleFightFlowInst(long logId)
	{
		if (SecRoleFightFlowInstLogId > 0)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartSecRoleFightFlowInst repeat", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		StartColletRoleFightFlow();
		SecRoleFightFlowInstLogId = logId;
	}

	private void EndSecRoleFightFlowInst(long logId)
	{
		if (SecRoleFightFlowInstLogId != logId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("logId", logId);
			buffer[1] = ("SecRoleFightFlowInstLogId", SecRoleFightFlowInstLogId);
			instance.Error((ELogModule)18, (ELogAuthor)36, "EndSecRoleFightFlowInst logId Error", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SendRoleFightFlowRequest(logId, (AceBattleAntiCheatingLogType)6);
			SecRoleFightFlowInstLogId = -1L;
		}
	}

	private void StartSecWorldInfoFlow(long logId, int endTime)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (SecWorldInfoFlowLogId > 0)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartSecFbRound repeat", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		SecWorldInfoFlowLogId = logId;
		SetCollectSpeed(isStart: true);
		EndSecWorldInfoFlowTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EndSecWorldInfoFlowTimerId = null;
			EndSecWorldInfoFlow(SecWorldInfoFlowLogId);
		}), (float)endTime, (Stat)null, (string)null, true, 1f);
	}

	private void EndSecWorldInfoFlow(long logId)
	{
		if (SecWorldInfoFlowLogId != logId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("logId", logId);
			buffer[1] = ("SecWorldInfoFlowLogId", SecWorldInfoFlowLogId);
			instance.Error((ELogModule)18, (ELogAuthor)36, "EndSecWorldInfoFlow logId Error", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (EndSecWorldInfoFlowTimerId != null)
		{
			TimerSystem.Instance.Remove(EndSecWorldInfoFlowTimerId);
			EndSecWorldInfoFlowTimerId = null;
		}
		SecWorldInfoFlowRequest val = SecWorldInfoFlowRequest.Create();
		val.LogId = logId;
		val.ClientTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		val.SpeedMax = MaxSpeed;
		val.SpeedMin = ((MinSpeed != 999999) ? MinSpeed : 0);
		val.SpeedAvg = AvgSpeed;
		SetCollectSpeed(isStart: false);
		Net.Instance.Call((ERequestMessageId)29234, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		SecWorldInfoFlowLogId = -1L;
	}

	private void StartSecWorldFlow(long logId)
	{
		if (SecWorldFlowLogId > 0)
		{
			Log.Instance.Warn((ELogModule)18, (ELogAuthor)36, "StartSecFbRound repeat", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		SecWorldFlowLogId = logId;
		SecFbRoundStartTime = Time.Instance.WorldTime;
		SecWorldStartFlowRequest val = SecWorldStartFlowRequest.Create();
		val.LogId = logId;
		val.ClientStartTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		List<SceneTeamRole> roleList = GetRoleList();
		if (roleList == null)
		{
			Log.Instance.Error((ELogModule)18, (ELogAuthor)36, "StartSecWorldFlow roleList Error", new ReadOnlySpan<(string, object)>(("logId", (object)logId)));
			return;
		}
		val.SrvFighter1Info = ((roleList.Count > 0) ? GetSrvFighterInfo(roleList[0]) : null);
		val.SrvFighter2Info = ((roleList.Count > 1) ? GetSrvFighterInfo(roleList[1]) : null);
		val.SrvFighter3Info = ((roleList.Count > 2) ? GetSrvFighterInfo(roleList[2]) : null);
		val.SrvFighter4Info = ((roleList.Count > 3) ? GetSrvFighterInfo(roleList[3]) : null);
		SetCollectSpeed(isStart: true);
		Net.Instance.Call((ERequestMessageId)18932, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private void EndSecWorldFlow(long logId)
	{
		if (SecWorldFlowLogId != logId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("logId", logId);
			buffer[1] = ("SecWorldFlowLogId", SecWorldFlowLogId);
			instance.Error((ELogModule)18, (ELogAuthor)36, "EndSecWorldFlow logId Error", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SecWorldFlowLogId = -1L;
		SecWorldSEndFlowRequest val = SecWorldSEndFlowRequest.Create();
		val.LogId = logId;
		val.ClientEndTime = TimeUtil.Instance.DateFormat2(DateTime.Now);
		val.RoundTimeUse = (int)(Time.Instance.WorldTime - SecFbRoundStartTime);
		val.SpeedMax = MaxSpeed;
		val.SpeedMin = ((MinSpeed != 999999) ? MinSpeed : 0);
		val.SpeedAvg = AvgSpeed;
		SetCollectSpeed(isStart: false);
		Net.Instance.Call((ERequestMessageId)16446, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}

	private void AddAceAntiCheatInputLayer(int entityId)
	{
		if (InputController.Instance.CreateInputLayer(EInputLayer.AceAntiCheat) is AceAntiCheatInputLayer aceAntiCheatInputLayer)
		{
			InputController.Instance.AddInputLayer(entityId, aceAntiCheatInputLayer);
			if (InputLayers == null)
			{
				InputLayers = new List<InputLayer>();
			}
			InputLayers.Add(aceAntiCheatInputLayer);
		}
	}

	private void RemoveAceAntiCheatInputLayer()
	{
		if (InputLayers == null)
		{
			return;
		}
		foreach (InputLayer inputLayer in InputLayers)
		{
			inputLayer.Clear();
			InputController.Instance.RemoveInputLayer(inputLayer);
		}
		InputLayers = null;
	}

	public void HandlePress(EInputAction action, float time)
	{
		OnCharInputPress(action, time);
	}

	public static AceAntiCheatController GetOrCreateInstance()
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
		_Instance = new AceAntiCheatController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AceAntiCheatController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
