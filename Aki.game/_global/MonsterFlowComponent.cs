using Aki.TDConfigMgr.Action;

public class MonsterFlowComponent : CharacterFlowComponent
{
	private PawnSensoryInfoComponent? SensoryComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		UnifiedStateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		SensoryComp = ((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>();
		base.OnStart();
		return true;
	}

	protected override bool InitFlowLogicRange(float? enterRange, float? leaveRange, IBubbleRangeCylinderConfig? config)
	{
		if (!base.InitFlowLogicRange(enterRange, leaveRange, config))
		{
			return false;
		}
		SensoryComp?.SetLogicRange(leaveRange ?? 1500f);
		return true;
	}

	protected override bool CheckCondition(bool ignoreFlowSource = false)
	{
		if (!base.CheckCondition(ignoreFlowSource))
		{
			return false;
		}
		if (SensoryComp == null)
		{
			return false;
		}
		if (!SensoryComp.IsInLogicRange)
		{
			ForceStopFlow();
			return false;
		}
		if (UnifiedStateComp.IsInFightState())
		{
			ForceStopFlow();
			return false;
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterFlowComponent monsterFlowComponent = (MonsterFlowComponent)(object)componentTemplate;
		if (monsterFlowComponent.SensoryComp == null)
		{
			SensoryComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SensoryComp), "SensoryComp"))
		{
			return false;
		}
		if (monsterFlowComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		return true;
	}
}
