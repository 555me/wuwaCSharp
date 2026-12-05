using Aki.TDConfigMgr.Component;

public class VisionBuffComponent : CharacterBuffComponent
{
	private bool? NeedNeedTransferFlag;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	private bool NeedTransfer()
	{
		if (NeedNeedTransferFlag.HasValue)
		{
			return NeedNeedTransferFlag.Value;
		}
		Entity val = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>()?.GetAttributeHolder();
		if (val == null)
		{
			return false;
		}
		if (val == ((EntityComponent)this).Entity)
		{
			return false;
		}
		VisionComponent visionComponent = CreatureDataComponent.GetVisionComponent();
		if (visionComponent != null)
		{
			NeedNeedTransferFlag = PhantomUtil.GetVisionData(visionComponent.VisionId)?.buff是否转移 ?? false;
		}
		return NeedNeedTransferFlag == true;
	}

	public override void AddBuff(long buffId, AddBuffParam buffParams)
	{
		if (CreatureDataId != buffParams.InstigatorId && NeedTransfer())
		{
			Entity? obj = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>()?.GetAttributeHolder();
			CharacterBuffComponent characterBuffComponent = ((obj != null) ? obj.GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent != null && characterBuffComponent != this)
			{
				characterBuffComponent.AddBuff(buffId, buffParams);
				return;
			}
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", buffId);
			buffer[1] = ("reason", buffParams?.Reason);
			instance.Error(CombatLog.EDebugModule.Buff, entity, "添加幻象buff时无法获取到合法的召唤者", buffer);
		}
		else
		{
			base.AddBuff(buffId, buffParams);
		}
	}

	public override void RemoveBuff(long buffId, int stackCount, string reason, long? preMessageId = null, bool? isServerRequest = null, long? instigatorId = null)
	{
		if (NeedTransfer())
		{
			Entity? obj = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>()?.GetAttributeHolder();
			CharacterBuffComponent characterBuffComponent = ((obj != null) ? obj.GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent != null && characterBuffComponent != this)
			{
				characterBuffComponent.RemoveBuff(buffId, stackCount, reason, preMessageId, isServerRequest, instigatorId);
			}
			else
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("buffId", buffId);
				buffer[1] = ("reason", reason);
				instance.Error(CombatLog.EDebugModule.Buff, entity, "移除幻象buff时无法获取到合法的召唤者", buffer);
			}
		}
		base.RemoveBuff(buffId, stackCount, reason, preMessageId, isServerRequest, instigatorId);
	}

	public override BaseBuffComponent? GetBuffApplyTarget(long buffId, long instigatorId)
	{
		if (CreatureDataId != instigatorId && NeedTransfer())
		{
			Entity? obj = ((EntityComponent)this).Entity.GetComponent<CharacterFollowComponent>()?.GetAttributeHolder();
			CharacterBuffComponent characterBuffComponent = ((obj != null) ? obj.GetComponent<CharacterBuffComponent>() : null);
			if (characterBuffComponent != null && characterBuffComponent != this)
			{
				return characterBuffComponent.GetBuffApplyTarget(buffId, instigatorId);
			}
			return null;
		}
		return this;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VisionBuffComponent visionBuffComponent = (VisionBuffComponent)(object)componentTemplate;
		NeedNeedTransferFlag = visionBuffComponent.NeedNeedTransferFlag;
		return true;
	}
}
