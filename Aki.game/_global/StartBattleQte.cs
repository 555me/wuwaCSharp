public class StartBattleQte : PeriodExecution
{
	protected int? BattleQteId;

	public StartBattleQte(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			BattleQteId = int.Parse(extraEffectParameters_[0]);
		}
	}

	public override object? OnExecute(params object[] args)
	{
		if (!BattleQteId.HasValue)
		{
			return null;
		}
		Entity? obj = Buff?.GetOwner();
		if (obj == null || obj.GetComponent<CharacterActorComponent>()?.IsAutonomousProxy != true)
		{
			return null;
		}
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(Buff?.GetInstigator());
		long? num = Buff?.MessageId;
		if (handleByEntity != null && num.HasValue)
		{
			BattleQteController.Instance.StartBattleQte(BattleQteId.Value, num.Value, handleByEntity, EBattleQteSource.Buff);
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"buff{BuffId} 触发战斗QTE{BattleQteId}";
	}
}
