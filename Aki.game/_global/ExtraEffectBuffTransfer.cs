using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CombatMessage;
using UnrealEngine;

public class ExtraEffectBuffTransfer(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected static readonly int MaxRecordCount = 5;

	protected int AbnormalDamageType = -1;

	protected long[] BuffIds = Array.Empty<long>();

	protected int RecordDuration;

	protected int EffectInternal;

	protected List<BuffTransferRecord> BuffTransferRecords = new List<BuffTransferRecord>();

	protected BuffTransferRecord? KillRecord;

	protected double NextExecutionTime = -1.0;

	protected double RecordValidTime = -1.0;

	protected int[] BuffStack = Array.Empty<int>();

	protected long AbnormalMessageId;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		string[] array = extraEffectParameters_[0].Split('#');
		BuffIds = new long[array.Length];
		BuffStack = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
		RecordDuration = (int)(double.Parse(extraEffectParameters_[1]) * 1000.0);
		EffectInternal = (int)(double.Parse(extraEffectParameters_[2]) * 1000.0);
		AbnormalMessageId = CombatMessageModel.Instance.GenMessageId();
		AbnormalDamageType = ConfigCommonParamById.GetIntConfig("AbnormalDamageType") ?? (-1);
	}

	public override void OnCreated()
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity != null && !EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamageEvent)))
		{
			EventSystem.Instance.AddWithTarget((object)ownerEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamageEvent));
		}
		if (ownerEntity != null && !EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillEvent)))
		{
			EventSystem.Instance.AddWithTarget((object)ownerEntity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillEvent));
		}
	}

	protected (long? SkillMessageId, long? BulletMessageId, bool IsAbnormalDamage) GetEffectiveMessageIds(RequirementPayload req)
	{
		if (req.SkillMessageId.HasValue && req.BulletMessageId.HasValue)
		{
			return (SkillMessageId: req.SkillMessageId, BulletMessageId: req.BulletMessageId, IsAbnormalDamage: false);
		}
		if (req.DamageType == AbnormalDamageType)
		{
			return (SkillMessageId: AbnormalMessageId, BulletMessageId: AbnormalMessageId, IsAbnormalDamage: true);
		}
		return (SkillMessageId: null, BulletMessageId: null, IsAbnormalDamage: false);
	}

	protected void AddBuff(BaseBuffComponent buffComp, BuffTransferRecord record)
	{
		int[] buffStack = record.BuffStack;
		if (record.TransferEntity.Contains(((ObjectBase)((EntityComponent)buffComp).Entity).Id))
		{
			return;
		}
		for (int i = 0; i < BuffIds.Length; i++)
		{
			if (buffStack[i] > 0)
			{
				buffComp.AddIterativeBuff(BuffIds[i], Buff, buffStack[i], isIterable: true, "buff的82额外效果:Buff转移");
			}
		}
		record.TransferEntity.Add(((ObjectBase)((EntityComponent)buffComp).Entity).Id);
	}

	protected bool GetBuffStack(BaseBuffComponent buffComp)
	{
		bool flag = false;
		for (int i = 0; i < BuffIds.Length; i++)
		{
			int buffTotalStackById = buffComp.GetBuffTotalStackById(BuffIds[i]);
			flag = flag || buffTotalStackById > 0;
			BuffStack[i] = buffTotalStackById;
		}
		return flag;
	}

	protected bool UpdateMaxBuffStack(BaseBuffComponent buffComp, BuffTransferRecord record)
	{
		int[] buffStack = record.BuffStack;
		bool result = false;
		for (int i = 0; i < BuffIds.Length; i++)
		{
			int buffTotalStackById = buffComp.GetBuffTotalStackById(BuffIds[i]);
			if (buffTotalStackById > buffStack[i])
			{
				buffStack[i] = buffTotalStackById;
				result = true;
			}
		}
		return result;
	}

	protected void OnDamageEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble damagePosition)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!result.IsTargetKilled)
		{
			HandleDamageOrKillEvent(attacker, victim, req, result, damagePosition);
		}
	}

	protected void OnKillEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble damagePosition)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HandleDamageOrKillEvent(attacker, victim, req, result, damagePosition);
	}

	protected void HandleDamageOrKillEvent(Entity attacker, Entity victim, RequirementPayload req, DamageResult result, FVectorDouble damagePosition)
	{
		if (!CheckAuthority())
		{
			return;
		}
		var (num, num2, flag) = GetEffectiveMessageIds(req);
		if (!num.HasValue || !num2.HasValue)
		{
			return;
		}
		BaseBuffComponent component = victim.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return;
		}
		int num3 = -1;
		int num4 = -1;
		for (int i = 0; i < BuffTransferRecords.Count; i++)
		{
			BuffTransferRecord buffTransferRecord = BuffTransferRecords[i];
			if (num3 == -1 && buffTransferRecord.RecordSkillMessageId == num.Value)
			{
				num3 = i;
			}
			if (num4 == -1 && buffTransferRecord.TargetSkillMessageId == num.Value)
			{
				num4 = i;
			}
		}
		if (num4 != -1 && num4 == BuffTransferRecords.Count - 1)
		{
			AddBuff(component, BuffTransferRecords[num4]);
		}
		else
		{
			if (num3 != -1 || num4 != -1)
			{
				return;
			}
			if (KillRecord == null || Time.Instance.FlowTime > RecordValidTime)
			{
				if (!(NextExecutionTime > Time.Instance.FlowTime) && result.IsTargetKilled && GetBuffStack(component))
				{
					int[] array = new int[BuffStack.Length];
					for (int j = 0; j < BuffStack.Length; j++)
					{
						array[j] = BuffStack[j];
					}
					KillRecord = new BuffTransferRecord
					{
						BulletMessageId = num2.Value,
						RecordSkillMessageId = num.Value,
						BuffStack = array,
						TargetSkillMessageId = 0L,
						TransferEntity = new HashSet<int>(),
						IsAbnormalDamage = flag,
						VictimEntityId = ((ObjectBase)victim).Id
					};
					RecordValidTime = Time.Instance.FlowTime + (double)RecordDuration;
				}
			}
			else if ((KillRecord.RecordSkillMessageId == num.Value && KillRecord.BulletMessageId == num2.Value) | flag)
			{
				if (result.IsTargetKilled)
				{
					if (UpdateMaxBuffStack(component, KillRecord))
					{
						RecordValidTime = Time.Instance.FlowTime + (double)RecordDuration;
					}
					KillRecord.IsAbnormalDamage |= flag;
				}
			}
			else if (KillRecord.VictimEntityId != ((ObjectBase)victim).Id)
			{
				AddBuff(component, KillRecord);
				NextExecutionTime = Time.Instance.FlowTime + (double)EffectInternal;
				KillRecord.TargetSkillMessageId = num.Value;
				BuffTransferRecords.Add(KillRecord);
				if (KillRecord.IsAbnormalDamage)
				{
					AbnormalMessageId = CombatMessageModel.Instance.GenMessageId();
				}
				KillRecord = null;
				if (BuffTransferRecords.Count > MaxRecordCount)
				{
					BuffTransferRecords.RemoveAt(0);
				}
			}
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity != null && EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamageEvent)))
		{
			EventSystem.Instance.RemoveWithTarget((object)ownerEntity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnDamageEvent));
		}
		if (ownerEntity != null && EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillEvent)))
		{
			EventSystem.Instance.RemoveWithTarget((object)ownerEntity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillEvent));
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
