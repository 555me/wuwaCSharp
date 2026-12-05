public class ShieldEffect : BuffEffect
{
	protected int ShieldTemplateId;

	public ShieldEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			ShieldTemplateId = int.Parse(extraEffectParameters_[0]);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override string GetDebugEffectString()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		return $"{((baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent()) ? "编队buff" : "非编队buff")}添加护盾{ShieldTemplateId}(纯服务端逻辑)";
	}
}
