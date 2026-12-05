using CSharpScript.Game.Common.Event;

public class PlayerLifeCycleComponent : EntityComponent
{
	protected int PlayerId;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		PlayerId = creatureDataComponent?.GetPlayerId() ?? 0;
		if (PlayerId == 0)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("creatureDataId", creatureDataComponent?.GetCreatureDataId());
			buffer[1] = ("PlayerId", PlayerId);
			buffer[2] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			instance.Error(CombatLog.EDebugModule.Actor, entity, "初始化PlayerEntity时找不到合法的PlayerId", buffer);
			return false;
		}
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerId);
		if (playerEntity != null)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PlayerId", PlayerId);
			buffer2[1] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[2] = ("oldEntityId", ((ObjectBase)playerEntity).Id);
			instance2.Error(CombatLog.EDebugModule.Actor, entity2, "PlayerId已经存在", buffer2);
		}
		FormationDataController.Instance.RegisterPlayerEntity(PlayerId, ((EntityComponent)this).Entity as WorldEntity);
		return true;
	}

	protected override bool OnStart()
	{
		EventSystem.Instance.Emit<int, Entity>(EEventName.PlayerEntityStarted, PlayerId, ((EntityComponent)this).Entity);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Emit<int, Entity>(EEventName.PlayerEntityEnded, PlayerId, ((EntityComponent)this).Entity);
		return true;
	}

	protected override bool OnClear()
	{
		FormationDataController.Instance.UnRegisterPlayerEntity(PlayerId);
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerLifeCycleComponent playerLifeCycleComponent = (PlayerLifeCycleComponent)(object)componentTemplate;
		PlayerId = playerLifeCycleComponent.PlayerId;
		return true;
	}
}
