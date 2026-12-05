using Aki.Protocol;

public class AddEnergyExecution : PeriodExecution
{
	public float AddValue;

	public AddEnergyExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		AddValue = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = OwnerBuffComponent?.GetAttributeComponent();
		if (baseAttributeComponent == null)
		{
			return null;
		}
		float num = baseAttributeComponent.GetCurrentValue((EAttributeType)11) / 10000f;
		EAttributeType attrId = (EAttributeType)60;
		float addValue = AddValue;
		float value = addValue * num;
		baseAttributeComponent.AddBaseValue(attrId, value);
		Entity entity = ((EntityComponent)baseAttributeComponent).Entity;
		if (entity != null && entity.CheckGetComponent<CharacterUnifiedStateComponent>()?.IsInGame == true)
		{
			int num2 = 0;
			foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
			{
				object obj;
				if (teamEntity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity2 = teamEntity.Entity;
					obj = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<CharacterUnifiedStateComponent>() : null);
				}
				CharacterUnifiedStateComponent characterUnifiedStateComponent = (CharacterUnifiedStateComponent)obj;
				object obj2;
				if (teamEntity == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity3 = teamEntity.Entity;
					obj2 = ((entity3 != null) ? ((Entity)entity3).CheckGetComponent<BaseAttributeComponent>() : null);
				}
				BaseAttributeComponent baseAttributeComponent2 = (BaseAttributeComponent)obj2;
				if (characterUnifiedStateComponent != null && characterUnifiedStateComponent.IsInGame != true && baseAttributeComponent2 != null)
				{
					float num3 = baseAttributeComponent2.GetCurrentValue((EAttributeType)11) / 10000f;
					float num4 = addValue * num3;
					baseAttributeComponent2.AddBaseValue(attrId, num4 * (float)num2);
				}
			}
		}
		return null;
	}
}
