public class ReviveExecution : PeriodExecution
{
	public float HealRate;

	public float HealValue;

	public ReviveExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		HealRate = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? (float.Parse(extraEffectParameters_[0]) * 0.0001f) : 0f);
		HealValue = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 1) ? float.Parse(extraEffectParameters_[1]) : 0f);
	}

	public override object? OnExecute(params object[] args)
	{
		Entity val = OwnerBuffComponent?.GetEntity();
		int valueOrDefault = ((val == null) ? ((int?)null) : val.GetComponent<CreatureDataComponent>()?.GetPlayerId()).GetValueOrDefault();
		if (SceneTeamModel.Instance.GetCurrentGroupLivingState(valueOrDefault) == ETeamLivingState.Dead)
		{
			return null;
		}
		((val != null) ? val.CheckGetComponent<RoleDeathComponent>() : null)?.ExecuteRevive();
		return null;
	}
}
