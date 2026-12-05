using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Debug;
using Google.Protobuf;

namespace CSharpScript.Game.Module.CombatMessage;

public class SkillMessageController : ControllerBase
{
	private const int SKILL_PLAY_MONTAGE = 1;

	public bool CloseMonsterServerLogic;

	public bool ClosePrintDebugFightErrInfo = true;

	private readonly HashSet<long> SkillCombatMessageSet = new HashSet<long>();

	private static SkillMessageController? _Instance;

	public static SkillMessageController Instance => _Instance;

	public void AddSkillMessageId(long message)
	{
		SkillCombatMessageSet.Add(message);
	}

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)28626, (Action<IMessage, CallbackStatus>)GetDebugFightErrInfo);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28626);
		SkillCombatMessageSet.Clear();
		return true;
	}

	[CombatPreprocess(/*Could not decode attribute arguments.*/)]
	public static bool PreUseSkillNotify(Entity? entity, UseSkillNotify notify, CombatCommon? combatCommon = null)
	{
		CharacterFightStateComponent characterFightStateComponent = ((entity != null) ? entity.GetComponent<CharacterFightStateComponent>() : null);
		if (characterFightStateComponent != null)
		{
			UseSkillInformation useSkillInfo = notify.UseSkillInfo;
			if (!characterFightStateComponent.PreSwitchRemoteFightState((useSkillInfo != null) ? useSkillInfo.FightState : 0))
			{
				return false;
			}
		}
		return true;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void UseSkillNotify(Entity? entity, UseSkillNotify? data, CombatCommon? combatCommon = null)
	{
		if (entity == null || data == null || data.UseSkillInfo == null || data.UseSkillInfo.SkillId == 0L)
		{
			Log.Instance.Error((ELogModule)143, (ELogAuthor)14, "[CreatureController.UseSkillNotify] 服务器返回参数有误。", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long messageId = combatCommon.MessageId;
		BaseSkillComponent component = entity.GetComponent<BaseSkillComponent>();
		long targetId = data.UseSkillInfo.TargetId;
		if (component != null && component.SimulatedBeginSkill((int)data.UseSkillInfo.SkillId, targetId, data.UseSkillInfo.IsSpecialSkill, (float)data.UseSkillInfo.Duration * 0.001f, messageId))
		{
			Instance.SkillCombatMessageSet.Add(messageId);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void SkillNotify(Entity? entity, SkillNotify data, CombatCommon? combatCommon = null)
	{
		BaseSkillComponent baseSkillComponent = ((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null);
		if (baseSkillComponent == null)
		{
			Log.Instance.Error((ELogModule)143, (ELogAuthor)14, "[CreatureController.SkillNotify] 不存在skillComponent。", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long preMessageId = combatCommon.PreMessageId;
		if (!Instance.SkillCombatMessageSet.Contains(preMessageId))
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, entity, "技能释放未被确认，拒绝其后续行为", ("技能Id", (object)data.UseSkillInfo.SkillId));
		}
		else if (data.SkillNodeInfos.SubProtocol == 1)
		{
			long messageId = combatCommon.MessageId;
			baseSkillComponent.SimulatePlayMontage((int)data.UseSkillInfo.SkillId, data.SkillNodeInfos.MontageIndex, data.SkillNodeInfos.SpeedRatio, data.SkillNodeInfos.StartSection, data.SkillNodeInfos.StartTimeSeconds, messageId);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void EndSkillNotify(Entity? entity, EndSkillNotify? data, CombatCommon? combatCommon = null)
	{
		if (data.UseSkillInfo == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[CreatureController.EndSkillNotify] 服务器返回参数有误。", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long preMessageId = combatCommon.PreMessageId;
		Instance.SkillCombatMessageSet.Remove(preMessageId);
		((entity != null) ? entity.GetComponent<BaseSkillComponent>() : null)?.SimulateEndSkill((int)data.UseSkillInfo.SkillId);
	}

	public bool UseSkillRequest(Entity entity, Skill skill, int targetId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		BaseSkillComponent skillComp = entity.GetComponent<BaseSkillComponent>();
		if (skillComp == null)
		{
			return false;
		}
		int skillId = skill.SkillId;
		bool isSpecialSkill = skill.SkillInfo?.AutonomouslyBySimulate ?? false;
		float num = skill.SkillInfo?.MoveControllerTime ?? 0f;
		int interruptLevel = skill.InterruptLevel;
		long? preContextId = skill.PreContextId;
		long? combatMessageId = skill.CombatMessageId;
		UseSkillRequest val = new UseSkillRequest();
		val.UseSkillInfo = new UseSkillInformation
		{
			SkillId = skillId,
			TargetId = CreatureModel.Instance.GetCreatureDataId(targetId),
			TimeStamp = (float)Time.Instance.NowSeconds,
			IsSpecialSkill = isSpecialSkill,
			Duration = (int)(num * 1000f),
			SkillInterruptLevel = interruptLevel
		};
		if (skill.BattleContext?.BattleFlags != null)
		{
			foreach (string battleFlag in skill.BattleContext.BattleFlags)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(battleFlag);
				val.BattleFlags.Add(tagIdByName);
			}
		}
		int fightStateHandle = skill.FightStateHandle;
		if (fightStateHandle != 0)
		{
			val.UseSkillInfo.FightState = skillComp.FightStateComp?.GetFightState() ?? 0;
		}
		CombatNet.Instance.Call((ERequestMessageId)15873, entity, (IMessage)(object)val, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			UseSkillResponse val2 = (UseSkillResponse)msg;
			if (!entity.IsEnd)
			{
				if (val2 != null && (int)val2.ErrorCode == 0)
				{
					if (fightStateHandle != 0)
					{
						skillComp.FightStateComp?.ConfirmState(fightStateHandle);
					}
				}
				else
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity2 = entity;
					long? num2;
					if (val2 == null)
					{
						num2 = null;
					}
					else
					{
						UseSkillInformation useSkillInfo = val2.UseSkillInfo;
						num2 = ((useSkillInfo != null) ? new long?(useSkillInfo.SkillId) : ((long?)null));
					}
					long? num3 = num2;
					(string, object) reference = ("技能Id", num3.GetValueOrDefault());
					instance.Info(CombatLog.EDebugModule.Skill, entity2, "技能释放服务器拒绝，技能终止", new ReadOnlySpan<(string, object)>(in reference));
					BaseSkillComponent baseSkillComponent = skillComp;
					long? num4;
					if (val2 == null)
					{
						num4 = null;
					}
					else
					{
						UseSkillInformation useSkillInfo2 = val2.UseSkillInfo;
						num4 = ((useSkillInfo2 != null) ? new long?(useSkillInfo2.SkillId) : ((long?)null));
					}
					num3 = num4;
					baseSkillComponent.EndSkill((int)num3.GetValueOrDefault(), "SkillMessageController.UseSkillRequest");
				}
			}
		}, preContextId, combatMessageId);
		return true;
	}

	public bool EndSkillRequest(Entity entity, int skillId, EndSkillInfo endSkillInfo)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_0095: Expected Obj, but got Unknown
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)143, (ELogAuthor)14, "[CreatureController.EndSkillRequest] entityId无效。", new ReadOnlySpan<(string, object)>(("EntityId", (object)null)));
			return false;
		}
		EndSkillPush message = new EndSkillPush
		{
			UseSkillInfo = new UseSkillInformation
			{
				SkillId = skillId,
				TimeStamp = (float)Time.Instance.NowSeconds
			},
			Reason = endSkillInfo.Reason,
			InterruptSkillInfo = new InterruptSkillInfo
			{
				EntityId = endSkillInfo.EntityId,
				SkillId = endSkillInfo.SkillId,
				BulletId = endSkillInfo.BulletId
			}
		};
		CombatNet.Instance.Send((EPushMessageId)18120, entity, (IMessage)(object)message);
		return true;
	}

	public void MontageRequest(Entity entity, int subProtocol, int skillId, long targetId, int montageIndex, float speedRatio = 1f, string startSection = "", float startTimeSeconds = 0f, long? preCombatMessageId = null, long? combatMessageId = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		UseSkillInformation useSkillInfo = new UseSkillInformation
		{
			SkillId = skillId,
			TargetId = targetId,
			TimeStamp = (float)Time.Instance.NowSeconds
		};
		SkillNodeInfo skillNodeInfos = new SkillNodeInfo
		{
			SubProtocol = subProtocol,
			MontageIndex = montageIndex,
			SpeedRatio = speedRatio,
			StartSection = startSection,
			StartTimeSeconds = startTimeSeconds
		};
		SkillRequest data = new SkillRequest
		{
			UseSkillInfo = useSkillInfo,
			SkillNodeInfos = skillNodeInfos
		};
		CombatNet.Instance.Call((ERequestMessageId)28732, entity, (IMessage)(object)data, (IMessage? msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			SkillResponse val = (SkillResponse)msg;
			if (!entity.IsEnd)
			{
				ErrorCode errorCode = val.ErrorCode;
				if ((int)errorCode != 0 && (int)errorCode != 1600000)
				{
					CombatLog instance = CombatLog.Instance;
					Entity entity2 = entity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("技能Id", skillId);
					buffer[1] = ("ErrorCode", val.ErrorCode);
					instance.Error(CombatLog.EDebugModule.Skill, entity2, "播放蒙太奇请求失败", buffer);
				}
			}
		}, preCombatMessageId, combatMessageId);
	}

	public void AnimNotifyRequest(Entity entity, int skillId, int montageIndex, int animNotifyIndex, long? preCombatMessageId = null, long? combatMessageId = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		ANStartPush message = new ANStartPush
		{
			AnIndex = animNotifyIndex,
			MontageIndex = montageIndex,
			SkillId = skillId
		};
		CombatNet.Instance.Send((EPushMessageId)19776, entity, (IMessage)(object)message, preCombatMessageId, combatMessageId);
	}

	public long PassiveSkillAddRequest(Entity entity, long skillId, long? preCombatMessageId = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, entity, "添加被动Request", ("被动技能Id", (object)skillId));
		PassiveSkillAddPush message = new PassiveSkillAddPush
		{
			PassiveSkillId = skillId,
			TargetEntityId = (entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0)
		};
		long num = CombatMessageModel.Instance.GenMessageId();
		if (preCombatMessageId == 0)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("entity", ((object)entity)?.GetType().Name ?? "null");
			buffer[1] = ("skillId", skillId);
			buffer[2] = ("preCombatMessageId", preCombatMessageId.GetValueOrDefault());
			buffer[3] = ("combatMessageId", num);
			instance.Error(CombatLog.EDebugModule.Message, entity, "请求服务器添加被动技能时，发送的PreMessageId无效", buffer);
		}
		CombatNet.Instance.Send((EPushMessageId)19744, entity, (IMessage)(object)message, preCombatMessageId, num);
		return num;
	}

	public void PassiveSkillRemoveRequest(Entity entity, long skillId, long? preCombatMessageId = null, long? combatMessageId = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, entity, "移除被动Request", ("被动技能Id", (object)skillId));
		PassiveSkillRemovePush message = new PassiveSkillRemovePush
		{
			PassiveSkillId = skillId,
			TargetEntityId = (entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0)
		};
		CombatNet.Instance.Send((EPushMessageId)21698, entity, (IMessage)(object)message, preCombatMessageId, combatMessageId);
	}

	private void GetDebugFightErrInfo(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		DebugFightErrInfoNotify val = (DebugFightErrInfoNotify)msg;
		ErrorCode errorCode = val.ErrorCode;
		if ((int)errorCode <= 1600020)
		{
			if ((int)errorCode == 1500098)
			{
				PrintDebugFightErrInfo("技能上下文校验报错", val.ExtraInfo ?? "");
				return;
			}
			switch (errorCode - 1500150)
			{
			case 0:
				PrintDebugFightErrInfo("蒙太奇配置未找到", val.ExtraInfo ?? "");
				return;
			case 1:
				PrintDebugFightErrInfo("AN配置未找到", val.ExtraInfo ?? "");
				return;
			case 2:
				PrintDebugFightErrInfo("子弹配置未找到", val.ExtraInfo ?? "");
				return;
			}
			if ((int)errorCode == 1600020)
			{
				PrintDebugFightErrInfo("BUFF配置未找到", val.ExtraInfo ?? "");
				return;
			}
		}
		else
		{
			if ((int)errorCode == 1700021)
			{
				PrintDebugFightErrInfo("技能配置未找到", val.ExtraInfo ?? "");
				return;
			}
			if ((int)errorCode == 1700030)
			{
				PrintDebugFightErrInfo("技能CD中", val.ExtraInfo ?? "");
				return;
			}
			if ((int)errorCode == 1700033)
			{
				PrintDebugFightErrInfo("蒙太奇对应的技能未释放成功", val.ExtraInfo ?? "");
				return;
			}
		}
		PrintDebugFightErrInfo("未支持的ErrorCode", val.ExtraInfo ?? "");
	}

	private void PrintDebugFightErrInfo(string reason, string info)
	{
		if (!ClosePrintDebugFightErrInfo)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Message, null, reason, ("info", (object)info));
		}
	}

	public static SkillMessageController GetOrCreateInstance()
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
		_Instance = new SkillMessageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkillMessageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
