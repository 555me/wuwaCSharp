using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Controller(0)]
public class BattleLogicController : ControllerBase
{
	[StaticVariableRuleIgnore]
	private static readonly Stat BroadcastDeadStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat DisableEntityStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteDeadLogicStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteReviveLogicStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteDyingStat;

	private static BattleLogicController? _Instance;

	public static BattleLogicController Instance => _Instance;

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ExecuteEntityLivingStatus(Entity entity, EntityLivingStatusNotify notify, CombatCommon? combatCommon = null)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(((ObjectBase)entity).Id);
		if (entityById == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)20, "[CreatureController.EntityLivingStatusNotify] EntityLivingStatusNotify失败, Entity无效或不存在。", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)notify.Id)));
			return;
		}
		long value = MathUtils.Instance.LongToBigInt((combatCommon != null) ? combatCommon.MessageId : 0);
		MathUtils.Instance.LongToBigInt((combatCommon != null) ? combatCommon.PreMessageId : 0);
		LivingStatus livingStatus = notify.LivingStatus;
		switch ((int)livingStatus)
		{
		case 1:
		{
			BroadcastDead(entityById);
			bool flag = false;
			for (int i = 0; i < notify.DropVisionItem.Count; i++)
			{
				DropVisionItemResult val = notify.DropVisionItem[i];
				if (val.Drop && val.PlayerId == PlayerInfoModel.Instance.GetId())
				{
					entity.GetComponent<CharacterAttachComponent>()?.DetachFromHost(isDetachFollower: true, isRecursion: false, isNotifyServer: false);
					entity.Disable("[BattleLogicController.BattleLogicController] 被收服的Entity先隐藏");
					flag = true;
					EventSystem.Instance.Emit(EEventName.CharOnRoleDead, ((ObjectBase)entity).Id);
					EventSystem.Instance.EmitWithTarget(entity, EEventName.CharOnRoleDeadTargetSelf);
				}
			}
			if (!flag)
			{
				entity.GetComponent<BaseDeathComponent>()?.ExecuteDeath(value);
			}
			break;
		}
		case 0:
			ExecuteReviveLogic(entityById);
			break;
		case 3:
			entity.GetComponent<BaseDeathComponent>()?.ExecuteDying(value);
			break;
		case 2:
			break;
		}
	}

	public static void OnEntityLivingStatusNotify(EntityLivingStatusNotify notify)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(notify.Id));
		if (entity == null || !entity.Valid || entity.Entity == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)20, "[CreatureController.EntityLivingStatusNotify] EntityLivingStatusNotify失败, Entity无效或不存在。", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)notify.Id)));
		}
		else
		{
			ExecuteEntityLivingStatus((Entity)(object)entity.Entity, notify);
		}
	}

	private static void ExecuteReviveLogic(EntityHandle handle)
	{
		if (!handle.Valid)
		{
			return;
		}
		if (!handle.IsInit)
		{
			WorldEntity? entity = handle.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null)?.SetLivingStatus((LivingStatus)0);
			return;
		}
		WorldEntity? entity2 = handle.Entity;
		if (entity2 != null)
		{
			((Entity)entity2).GetComponent<RoleDeathComponent>()?.ExecuteRevive();
		}
	}

	private static void BroadcastDead(EntityHandle handle)
	{
		AActor val = ((Entity)handle.Entity).GetComponent<BaseActorComponent>()?.Owner;
		GlobalData.BpEventManager?.当有角色死亡时?.Broadcast(val as TsBaseCharacter);
	}

	public static BattleLogicController GetOrCreateInstance()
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
		_Instance = new BattleLogicController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleLogicController()
	{
		BroadcastDeadStat = Stat.Create("BattleLogicController.BroadcastDeadStat", "", "STATGROUP_KuroBattle");
		DisableEntityStat = Stat.Create("BattleLogicController.DisableEntityStat", "", "STATGROUP_KuroBattle");
		ExecuteDeadLogicStat = Stat.Create("BattleLogicController.ExecuteDeadLogicStat", "", "STATGROUP_KuroBattle");
		ExecuteReviveLogicStat = Stat.Create("BattleLogicController.ExecuteReviveLogicStat", "", "STATGROUP_KuroBattle");
		ExecuteDyingStat = Stat.Create("BattleLogicController.ExecuteDyingStat", "", "STATGROUP_KuroBattle");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
