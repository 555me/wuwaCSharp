using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Debug;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Launcher.NetworkDetection;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class LogController : ControllerBase
{
	private const bool LOG_SWITCH = false;

	private const int FRAMING_LOG_NUM = 20;

	private int LogReportFramingTimer = -1;

	private readonly List<CommonLogData> LogReportFramingQueue = new List<CommonLogData>();

	private readonly int FramingLogNum = 20;

	private readonly Stat LogOnBattleEndFramingReport = Stat.Create("LogOnBattleEnd_Framing", "", "");

	private string CustomServiceLogId = "";

	private static LogController? _Instance;

	public static LogController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)26742, (Action<IMessage, CallbackStatus>)OutputDebugInfoNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26742);
		return true;
	}

	private void LogReportFramingHandle(float _)
	{
		int framingLogNum = FramingLogNum;
		int num = 0;
		CommonLogData commonLogData = null;
		if (LogReportFramingQueue.Count > 0)
		{
			commonLogData = LogReportFramingQueue[0];
			LogReportFramingQueue.RemoveAt(0);
		}
		while (num < framingLogNum && commonLogData != null)
		{
			LogReportController.Instance.LogReport(commonLogData);
			num++;
			if (LogReportFramingQueue.Count > 0)
			{
				commonLogData = LogReportFramingQueue[0];
				LogReportFramingQueue.RemoveAt(0);
			}
			else
			{
				commonLogData = null;
			}
		}
		if (LogReportFramingQueue.Count == 0)
		{
			TickSystem.Instance.Remove(LogReportFramingTimer);
			LogReportFramingTimer = -1;
		}
	}

	private void PushLogDataInFramingQueue(CommonLogData logData)
	{
		if (LogReportFramingTimer == -1)
		{
			Ticker val = TickSystem.Instance.Add((Action<float>)LogReportFramingHandle, "LogReportFraming", (ETickingGroup)2, false, 0, false);
			if (val != null)
			{
				LogReportFramingTimer = val.Id;
			}
		}
		LogReportFramingQueue.Add(logData);
	}

	public void LogBattleStartPush(BattleStartLogData logData, bool isFraming = false)
	{
		if (isFraming)
		{
			PushLogDataInFramingQueue(logData);
		}
		else
		{
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void LogBattleEndPush(BattleEndLogData logData, bool isFraming = false)
	{
		if (isFraming)
		{
			PushLogDataInFramingQueue(logData);
		}
		else
		{
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void LogSingleCharacterStatusPush(RoleStateRecord logData, bool isFraming = false)
	{
		if (isFraming)
		{
			PushLogDataInFramingQueue(logData);
		}
		else
		{
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void LogSingleMonsterStatusPush(MonsterStateRecord logData, bool isFraming = false)
	{
		if (isFraming)
		{
			PushLogDataInFramingQueue(logData);
		}
		else
		{
			LogReportController.Instance.LogReport(logData);
		}
	}

	public void LogCharacterDeathPush(int roleId, int result, bool isFraming = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		DeathRecord deathRecord = new DeathRecord();
		Area value = AreaModel.Instance.AreaInfo.Value;
		deathRecord.i_area_id = value.AreaId;
		value = AreaModel.Instance.AreaInfo.Value;
		deathRecord.i_area_level = value.Level;
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "日志上报-单机大世界死亡，当前不存在Global.BaseCharacter", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return;
		}
		FVectorDouble val = ((AActor)Global.BaseCharacter).D_K2_GetActorLocation();
		deathRecord.f_x = (float)val.X;
		deathRecord.f_y = (float)val.Y;
		deathRecord.f_z = (float)val.Z;
		deathRecord.i_death_reason = result;
		deathRecord.i_death_role_id = roleId;
		if (isFraming)
		{
			PushLogDataInFramingQueue(deathRecord);
		}
		else
		{
			LogReportController.Instance.LogReport(deathRecord);
		}
	}

	public void LogRoleSkillReportPush(RoleSkillReportLog reportData, List<RoleSkillRecord> data, bool isFraming = false)
	{
		reportData.s_reports = JsonSerializer.Serialize(data);
		if (isFraming)
		{
			PushLogDataInFramingQueue(reportData);
		}
		else
		{
			LogReportController.Instance.LogReport(reportData);
		}
	}

	public void LogMonsterSkillReportPush(MonsterSkillReportLog reportData, List<MonsterSkillRecord> data, bool isFraming = false)
	{
		reportData.s_reports = JsonSerializer.Serialize(data);
		if (isFraming)
		{
			PushLogDataInFramingQueue(reportData);
		}
		else
		{
			LogReportController.Instance.LogReport(reportData);
		}
	}

	public void LogDoubleBallReport(ReactionLogRecord reportData, Dictionary<string, ReactionRecord> data, bool isFraming = false)
	{
		reportData.s_reports = JsonSerializer.Serialize(new List<ReactionRecord>(data.Values));
		if (isFraming)
		{
			PushLogDataInFramingQueue(reportData);
		}
		else
		{
			LogReportController.Instance.LogReport(reportData);
		}
	}

	public void LogTriggerBuffDamagePush(IBuffRecord buffRecord)
	{
		TriggerBuffDamageRecord triggerBuffDamageRecord = new TriggerBuffDamageRecord();
		triggerBuffDamageRecord.i_area_id = buffRecord.AreaId.ToString();
		triggerBuffDamageRecord.s_buff_id = buffRecord.BuffId.ToString();
		triggerBuffDamageRecord.f_time = buffRecord.TimeStamp.ToString("F2");
		triggerBuffDamageRecord.f_player_pos_x = buffRecord.Location.X.ToString("F2");
		triggerBuffDamageRecord.f_player_pos_y = buffRecord.Location.Y.ToString("F2");
		triggerBuffDamageRecord.f_player_pos_z = buffRecord.Location.Z.ToString("F2");
		triggerBuffDamageRecord.i_damage = buffRecord.Damage.ToString();
		LogReportController.Instance.LogReport(triggerBuffDamageRecord);
	}

	public void LogElevatorUsedPush(ElevatorUsedRecord logData)
	{
		LogReportController.Instance.LogReport(logData);
	}

	public void LogInstFightStartPush(InstFightStartRecord logData)
	{
		LogReportController.Instance.LogReport(logData);
	}

	public void LogInstFightEndPush(InstFightEndRecord logData)
	{
		LogReportController.Instance.LogReport(logData);
	}

	public void LogRoleDevPush(RoleDevLogEvent logData)
	{
		LogReportController.Instance.LogReport(logData);
	}

	public void SetCurrentUploadLogId(string logId)
	{
		CustomServiceLogId = logId;
	}

	public void LogCustomServiceReport(ESendState result)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CustomServiceLogEvent customServiceLogEvent = new CustomServiceLogEvent();
		customServiceLogEvent.s_trace_id = CustomServiceLogId;
		customServiceLogEvent.log_status = LauncherNetworkDetectionDefine.SendStateToCustomServiceLogMap.GetValueOrDefault(result, 0);
		LogReportController.Instance.LogReport(customServiceLogEvent);
	}

	public List<SkillButtonDebugInfo> GetSkillButtonDebugInfo()
	{
		List<SkillButtonDebugInfo> list = new List<SkillButtonDebugInfo>();
		foreach (SkillButtonEntityData allSkillButtonEntityDatum in SkillButtonUiModel.Instance.GetAllSkillButtonEntityData())
		{
			SkillButtonDebugInfo skillButtonDebugInfo = new SkillButtonDebugInfo(allSkillButtonEntityDatum.EntityHandle?.Id ?? 0, new List<string>());
			if (allSkillButtonEntityDatum.SkillButtonDataMap != null)
			{
				foreach (SkillButtonData value in allSkillButtonEntityDatum.SkillButtonDataMap.Values)
				{
					skillButtonDebugInfo.Button.Add(value.GetDebugInfo());
				}
			}
			list.Add(skillButtonDebugInfo);
		}
		SkillButtonFollowerEntityData curSkillButtonFollowerEntityData = SkillButtonUiModel.Instance.GetCurSkillButtonFollowerEntityData();
		if (curSkillButtonFollowerEntityData != null && curSkillButtonFollowerEntityData.IsEnable && curSkillButtonFollowerEntityData.SkillButtonDataMap != null)
		{
			SkillButtonDebugInfo skillButtonDebugInfo2 = new SkillButtonDebugInfo(curSkillButtonFollowerEntityData.EntityHandle?.Id ?? 0, new List<string>());
			foreach (SkillButtonData value2 in curSkillButtonFollowerEntityData.SkillButtonDataMap.Values)
			{
				skillButtonDebugInfo2.Button.Add(value2.GetDebugInfo());
			}
			list.Add(skillButtonDebugInfo2);
		}
		return list;
	}

	public string OutputDebugInfo(bool log = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		string? 场景模式 = ((object)GameModeModel.Instance.InstanceType/*cast due to constrained. prefix*/).ToString();
		bool isMyTeam = OnlineModel.Instance.GetIsMyTeam();
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int 场景号;
		if (!instanceDungeon.HasValue)
		{
			场景号 = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			场景号 = valueOrDefault.MapConfigId;
		}
		string text = Json.Encode((object)new DebugInfo(场景模式, isMyTeam, 场景号, Time.Instance.TimeDilation, CreatureModel.Instance.GetPlayerId(), new _003C_003Ez__ReadOnlyArray<string>(new string[3]
		{
			Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.X.ToString("F2"),
			Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.Y.ToString("F2"),
			Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.Z.ToString("F2")
		}), GameModeModel.Instance.IsMulti, OnlineModel.Instance.GetAllWorldTeamPlayer(), GetPlayerBuffIds(), CharacterGasDebugComponent.GetFormationAttributeDebugStrings().Replace("\n", ",").Replace(" ", ""), GetFormationRoleInfos(), GetSkillButtonDebugInfo()), (JsonSerializerOptions)null);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			WorldEntity entity = allEntity.Entity;
			CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			BaseBuffComponent baseBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null);
			if (entity != null && characterActorComponent != null && baseBuffComponent != null)
			{
				CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
				BaseTagComponent component2 = ((Entity)entity).GetComponent<BaseTagComponent>();
				BaseAttributeComponent component3 = ((Entity)entity).GetComponent<BaseAttributeComponent>();
				BaseUnifiedStateComponent component4 = ((Entity)entity).GetComponent<BaseUnifiedStateComponent>();
				text += $"\n***********\n实体信息: EntityHandleId: {allEntity.Id}, CreatureDataId: {component?.GetCreatureDataId()}, PbDataId: {component?.GetPbDataId()}, Type: {component?.GetEntityType()}, 位置: [{characterActorComponent?.ActorLocationProxy.X.ToString("F2")}, {characterActorComponent?.ActorLocationProxy.Y.ToString("F2")}, {characterActorComponent?.ActorLocationProxy.Z.ToString("F2")}], IsInFighting: {component4?.IsInFighting}\nBuff信息: {string.Join("|", GetBuffInfoTexts(baseBuffComponent))}\n属性信息: {component3?.GetDebugString()}\nTag信息: {component2?.TagContainer.GetExactTagsDebugString().Replace("\n", ",").Replace(" ", "")}";
			}
		}
		return text + $"\n***********\n战斗协议信息: MessagePackDataLength: {CombatMessageModel.Instance.MessagePack.Data.Count}, SystemNowSeconds: {Time.Instance.SystemNowSeconds}, CombatMessageSendLastTime: {CombatMessageModel.Instance.CombatMessageSendLastTime}";
	}

	private static string[] GetPlayerBuffIds()
	{
		IActiveBuff[] allBuffs = ((Entity)FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId())).GetComponent<PlayerBuffComponent>().GetAllBuffs();
		string[] array = new string[allBuffs.Length];
		for (int i = 0; i < allBuffs.Length; i++)
		{
			array[i] = allBuffs[i].Id.ToString();
		}
		return array;
	}

	private static List<FormationRoleInfo> GetFormationRoleInfos()
	{
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		List<FormationRoleInfo> list = new List<FormationRoleInfo>(teamItems.Count);
		for (int i = 0; i < teamItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamItems[i];
			list.Add(new FormationRoleInfo
			{
				EntityHandleId = sceneTeamItem.EntityHandle?.Id,
				ConfigId = sceneTeamItem.GetConfigId,
				IsMyRole = sceneTeamItem.IsMyRole(),
				IsControl = sceneTeamItem.IsControl(),
				IsDead = sceneTeamItem.IsDead()
			});
		}
		return list;
	}

	private static string[] GetBuffInfoTexts(BaseBuffComponent? buffComp)
	{
		IActiveBuff[] array = buffComp?.GetAllBuffs();
		if (array == null)
		{
			return Array.Empty<string>();
		}
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			IActiveBuff activeBuff = array[i];
			array2[i] = $"{activeBuff.Id} {activeBuff.Handle} {activeBuff.StackCount}" + (activeBuff.IsActive() ? "" : "(非激活)");
		}
		return array2;
	}

	private void OutputDebugInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		RequestOutputDebugInfo();
	}

	public void RequestOutputDebugInfo()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		if (!LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.EnterGameRet))
		{
			return;
		}
		OutputDebugInfoRequest val = new OutputDebugInfoRequest();
		val.ClientInfo = OutputDebugInfo();
		Net.Instance.Call((ERequestMessageId)20551, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)(OutputDebugInfoResponse)msg != 0)
			{
				Log.Instance.Info((ELogModule)6, (ELogAuthor)38, "[Debug]服务器端战斗状态信息打印", default(ReadOnlySpan<(string, object)>));
			}
		}), 0);
	}

	public static LogController GetOrCreateInstance()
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
		_Instance = new LogController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LogController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
