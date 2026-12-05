using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Utils;
using UnrealEngine;

public class CharacterPassiveSkillCustomAction : IStaticVariableResetter
{
	private static Dictionary<string, Func<TFormulaValue[], TFormulaValue>>? _builtinFunc;

	private static Dictionary<string, Func<TFormulaValue[], TFormulaValue>> BuiltinFunc => _builtinFunc;

	static CharacterPassiveSkillCustomAction()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static ContextParam? GetContext(TFormulaValue value)
	{
		if (value.TryGetContext(out ContextParam value2) && value2 != null)
		{
			return value2;
		}
		return null;
	}

	private static Entity? GetEntityOrNull(TFormulaValue value)
	{
		if (value.TryGetEntity(out Entity value2))
		{
			return value2;
		}
		return null;
	}

	private static TFormulaValue FromJsonElement(JsonElement json)
	{
		switch (json.ValueKind)
		{
		case JsonValueKind.String:
			return TFormulaValue.FromString(json.GetString() ?? string.Empty);
		case JsonValueKind.True:
		case JsonValueKind.False:
			return TFormulaValue.FromBool(json.GetBoolean());
		case JsonValueKind.Number:
		{
			if (json.TryGetInt32(out var value2))
			{
				return TFormulaValue.FromInt(value2);
			}
			if (json.TryGetInt64(out var value3))
			{
				return TFormulaValue.FromLong(value3);
			}
			if (json.TryGetSingle(out var value4))
			{
				return TFormulaValue.FromFloat(value4);
			}
			break;
		}
		case JsonValueKind.Array:
		{
			int arrayLength = json.GetArrayLength();
			long[] array = new long[arrayLength];
			bool flag = true;
			int num = 0;
			foreach (JsonElement item in json.EnumerateArray())
			{
				if (item.ValueKind != JsonValueKind.Number || !item.TryGetInt64(out var value))
				{
					flag = false;
					break;
				}
				array[num++] = value;
			}
			if (flag)
			{
				return TFormulaValue.FromLongArray(array);
			}
			string[] array2 = new string[arrayLength];
			num = 0;
			foreach (JsonElement item2 in json.EnumerateArray())
			{
				if (item2.ValueKind != JsonValueKind.String)
				{
					return default;
				}
				array2[num++] = item2.GetString() ?? string.Empty;
			}
			return TFormulaValue.FromStringArray(array2);
		}
		}
		return default;
	}

	private static long GetInstigatorId(Entity? instigator, CharacterBuffComponent buffComp)
	{
		long? num = ((instigator != null) ? instigator.GetComponent<CreatureDataComponent>() : null)?.GetCreatureDataId();
		if (num.HasValue)
		{
			return num.Value;
		}
		return buffComp.CreatureDataId;
	}

	private static bool AddCustomBuff(ContextParam context, Entity? targetEntity, long buffId, int stackCount, Entity? instigator)
	{
		PassiveSkillData sKill = context.PassiveSkillComp.GetSKill(context.SkillId);
		if (targetEntity == null || sKill == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity owner = context.Owner;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("skillId", context.SkillId);
			buffer[1] = ("targetEntity", ((ObjectBase)(targetEntity?)).Id);
			buffer[2] = ("Instigator", ((ObjectBase)(instigator?)).Id);
			instance.Warn(CombatLog.EDebugModule.PassiveSkill, owner, "被动技能添加buff失败", buffer);
			return false;
		}
		CharacterBuffComponent component = targetEntity.GetComponent<CharacterBuffComponent>();
		if (component == null)
		{
			return false;
		}
		string reason = $"被动技能{context.SkillId}添加";
		component.AddBuff(buffId, new AddBuffParam
		{
			InstigatorId = GetInstigatorId(instigator, context.BuffComp),
			PreMessageId = sKill.CombatMessageId,
			Reason = reason,
			OuterStackCount = stackCount
		});
		return true;
	}

	private static bool AddCustomBulletInternal(Entity owner, Entity attacker, Entity target, long bulletId, string[] hitCaseArray, int hitCaseIndex, long skillId, long? combatMessageId)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (!((ObjectBase)attacker).Valid || !((ObjectBase)target).Valid)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.PassiveSkill, owner, "被动技能添加子弹失败,实体不合法", ("skillId", (object)skillId));
			return false;
		}
		CharacterActorComponent component = target.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.PassiveSkill, owner, "被动技能添加子弹失败", ("skillId", (object)skillId));
			return false;
		}
		Nullable initialTransform = null;
		if (hitCaseArray != null && hitCaseIndex >= 0 && hitCaseIndex < hitCaseArray.Length)
		{
			initialTransform = SkillUtils.GetTargetSocketTransform(target, hitCaseArray[hitCaseIndex], (ERelativeTransformSpace)0, $"被动技能{skillId}");
		}
		if (!initialTransform.HasValue)
		{
			initialTransform = component.ActorTransform;
		}
		BulletController.Instance.CreateBulletCustomTarget(attacker, bulletId.ToString(), initialTransform, null, combatMessageId);
		return true;
	}

	private static TFormulaValue RefreshBuffDuration(TFormulaValue[] args)
	{
		ContextParam context = GetContext(args[0]);
		Entity entityOrNull = GetEntityOrNull(args[1]);
		long[] buffIds = args[2];
		if (entityOrNull == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = context?.Owner;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillId", context?.SkillId);
			buffer[1] = ("target", entityOrNull);
			instance.Warn(CombatLog.EDebugModule.PassiveSkill, entity, "被动技能刷新buff持续时间失败", buffer);
			return TFormulaValue.FromBool(value: false);
		}
		entityOrNull.GetComponent<CharacterBuffComponent>()?.RefreshBuffDuration(buffIds, "被动技能行为刷新buff时长");
		return TFormulaValue.FromBool(value: true);
	}

	private static TFormulaValue UpdateTag(TFormulaValue[] args)
	{
		ContextParam context = GetContext(args[0]);
		Entity entityOrNull = GetEntityOrNull(args[1]);
		string[] array = (string[])args[2];
		int num = (int)args[3];
		int deltaCount = (int)args[4];
		if (context == null || entityOrNull == null || num < 0 || num >= array.Length)
		{
			return TFormulaValue.FromBool(value: false);
		}
		BaseTagComponent component = entityOrNull.GetComponent<BaseTagComponent>();
		int tagIdByName = GameplayTagUtils.GetTagIdByName(array[num]);
		bool flag = entityOrNull.GetComponent<BaseBuffComponent>()?.HasBuffAuthority() ?? false;
		if (component == null || tagIdByName == 0 || !flag)
		{
			CombatLog instance = CombatLog.Instance;
			Entity owner = context.Owner;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("skillId", context.SkillId);
			buffer[1] = ("index", num);
			buffer[2] = ("target", ((ObjectBase)entityOrNull).Id);
			instance.Warn(CombatLog.EDebugModule.PassiveSkill, owner, "被动技能本地更新tag失败", buffer);
			return TFormulaValue.FromBool(value: false);
		}
		component.TagContainer.UpdateExactTag(ETagChannel.PassiveSkill, tagIdByName, deltaCount);
		return TFormulaValue.FromBool(value: true);
	}

	private static TFormulaValue AddBuffByArray(TFormulaValue[] args)
	{
		ContextParam context = GetContext(args[0]);
		Entity entityOrNull = GetEntityOrNull(args[1]);
		long[] array = args[2];
		int num = (int)args[3];
		int stackCount = (int)args[4];
		Entity instigator = ((args.Length > 5) ? GetEntityOrNull(args[5]) : null);
		if (context == null || entityOrNull == null || num < 0 || num >= array.Length)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.PassiveSkill, context.Owner, "被动技能添加buff失败", ("index", (object)num));
			return TFormulaValue.FromBool(value: false);
		}
		return TFormulaValue.FromBool(AddCustomBuff(context, entityOrNull, array[num], stackCount, instigator));
	}

	private static TFormulaValue EndAbilityVision(TFormulaValue[] args)
	{
		Entity? entityOrNull = GetEntityOrNull(args[1]);
		EVisionType visionType = (EVisionType)(int)args[2];
		CharacterVisionComponent characterVisionComponent = ((entityOrNull != null) ? entityOrNull.GetComponent<CharacterVisionComponent>() : null);
		if (characterVisionComponent != null && ((EntityComponent)characterVisionComponent).Valid)
		{
			characterVisionComponent.EndAbilityVision(visionType);
		}
		return TFormulaValue.FromBool(value: true);
	}

	private static TFormulaValue AddCustomBullet(TFormulaValue[] args)
	{
		ContextParam context = GetContext(args[0]);
		Entity attacker = GetEntityOrNull(args[1]);
		Entity target = GetEntityOrNull(args[2]);
		long bulletId = (long)args[3];
		string[] hitCaseArray = (string[])args[4];
		int hitCaseIndex = (int)args[5];
		int delayMsAtPlayerQueue = ((args.Length > 6) ? ((int)args[6]) : 0);
		if (context == null || attacker == null || target == null)
		{
			return TFormulaValue.FromBool(value: false);
		}
		Entity owner = context.Owner;
		long skillId = context.SkillId;
		long? combatMessageId = context.PassiveSkillComp.GetSKill(context.SkillId)?.CombatMessageId;
		bool flag = attacker.GetComponent<CreatureDataComponent>()?.IsRole() ?? false;
		if (delayMsAtPlayerQueue <= 0 || !flag)
		{
			AddCustomBulletInternal(owner, attacker, target, bulletId, hitCaseArray, hitCaseIndex, skillId, combatMessageId);
		}
		else
		{
			PassiveSkillPlayerQueueController.Instance.DoAction(Action);
		}
		return TFormulaValue.FromBool(value: true);
		int Action()
		{
			AddCustomBulletInternal(owner, attacker, target, bulletId, hitCaseArray, hitCaseIndex, skillId, combatMessageId);
			return delayMsAtPlayerQueue;
		}
	}

	private static TFormulaValue ExecDamage(TFormulaValue[] args)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		ContextParam context = GetContext(args[0]);
		Entity entityOrNull = GetEntityOrNull(args[1]);
		long damageDataId = (long)args[2];
		if (context == null)
		{
			return TFormulaValue.FromBool(value: false);
		}
		PassiveSkillData sKill = context.PassiveSkillComp.GetSKill(context.SkillId);
		if (entityOrNull == null || sKill == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.PassiveSkill, context.Owner, "被动技能触发结算失败", ("skillId", (object)context.SkillId));
			return TFormulaValue.FromBool(value: false);
		}
		BaseDamageComponent baseDamageComponent = entityOrNull.CheckGetComponent<BaseDamageComponent>();
		Nullable val = entityOrNull.CheckGetComponent<BaseActorComponent>()?.ActorLocation;
		Entity owner = context.Owner;
		if (baseDamageComponent == null || !val.HasValue)
		{
			return TFormulaValue.FromBool(value: false);
		}
		baseDamageComponent.ExecuteBuffDamage(new BuffDamageParam
		{
			DamageDataId = damageDataId,
			SkillLevel = 1,
			Attacker = owner,
			HitPosition = val.Value
		}, new Partial_RequirementPayload(), sKill.CombatMessageId.Value);
		return TFormulaValue.FromBool(value: true);
	}

	private static TFormulaValue RemoveBuffStack(TFormulaValue[] args)
	{
		ContextParam context = GetContext(args[0]);
		Entity entityOrNull = GetEntityOrNull(args[1]);
		long buffId = (long)args[2];
		int num = (int)args[3];
		if (num == 0)
		{
			return TFormulaValue.FromBool(value: true);
		}
		if (context == null || entityOrNull == null)
		{
			return TFormulaValue.FromBool(value: false);
		}
		BaseBuffComponent component = entityOrNull.GetComponent<BaseBuffComponent>();
		if (component == null || !component.HasBuffAuthority())
		{
			CombatLog instance = CombatLog.Instance;
			Entity owner = context.Owner;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillId", context.SkillId);
			buffer[1] = ("targetEntity", ((ObjectBase)entityOrNull).Id);
			instance.Warn(CombatLog.EDebugModule.PassiveSkill, owner, "被动技能移除buff失败", buffer);
			return TFormulaValue.FromBool(value: false);
		}
		string reason = $"被动技能{context.SkillId}";
		component.RemoveBuff(buffId, num, reason);
		return TFormulaValue.FromBool(value: true);
	}

	public static Formula? AddCustomAction(Nullable config, Entity owner, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> buildInFunctions)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)86, "被动自定义行为创建失败", new ReadOnlySpan<(string, object)>(("owner", (object)((ObjectBase)owner).Id)));
			return null;
		}
		Dictionary<string, Func<TFormulaValue[], TFormulaValue>> builtinFunctions = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>(buildInFunctions);
		PassiveSkill value = config.Value;
		Formula formula = new Formula(value.SkillActionScript).SetBuiltinFunctions(builtinFunctions).SetContextBuiltinFunctions(BuiltinFunc);
		value = config.Value;
		return formula.SetDefaultParams(value.ActionScriptParams).SetDefaultParam("Owner", TFormulaValue.FromEntity(owner));
	}

	public static void CreateStaticDefaultValue()
	{
		_builtinFunc = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>
		{
			["AddBuff2"] = (TFormulaValue[] args) =>
			{
				ContextParam context = GetContext(args[0]);
				return (context == null) ? TFormulaValue.FromBool(value: false) : TFormulaValue.FromBool(AddCustomBuff(context, GetEntityOrNull(args[1]), (long)args[2], (int)args[3], (args.Length > 4) ? GetEntityOrNull(args[4]) : null));
			},
			["RefreshBuffDuration"] = RefreshBuffDuration,
			["UpdateTag"] = UpdateTag,
			["AddBuffByArray"] = AddBuffByArray,
			["EndAbilityVision"] = EndAbilityVision,
			["AddCustomBullet"] = AddCustomBullet,
			["ExecDamage"] = ExecDamage,
			["RemoveBuffStack"] = RemoveBuffStack
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_builtinFunc = null;
	}
}
