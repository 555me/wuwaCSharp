using System.Collections.Generic;

public class ModifyCd(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public HashSet<long> SkillIdOrGenres = new HashSet<long>();

	public int SkillType;

	public EModifyCdType ModifyType;

	public float ModifyValue;

	private float[]? ModifyValues;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		string[] array = extraEffectParameters_[0].Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			SkillIdOrGenres.Add(long.Parse(array[i]));
		}
		SkillType = int.Parse(extraEffectParameters_[1]);
		ModifyType = (EModifyCdType)int.Parse(extraEffectParameters_[2]);
		ModifyValues = parameters.ExtraEffectGrowParameters1;
	}

	public override void OnCreated()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseSkillCdComponent baseSkillCdComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<BaseSkillCdComponent>() : null);
		if (baseSkillCdComponent != null)
		{
			ModifyValue = AbilityUtils.GetLevelValue(ModifyValues, Level, 0f);
			if (ModifyType == EModifyCdType.Multiply || ModifyType == EModifyCdType.AddPerTenThousand)
			{
				ModifyValue *= 0.0001f;
			}
			baseSkillCdComponent.UpdateModifyCdEffect(bAdd: true, this);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<BaseSkillCdComponent>() : null)?.UpdateModifyCdEffect(bAdd: false, this);
	}
}
