using System;
using Aki.Config;

public class FormationAttrListScrollData : AttrListScrollData
{
	public FormationAttrListScrollData(int id, double baseValue, double addValue, int priority, bool isRatio, CommonComponentDefine.EAttributeType attributeType)
		: base(id, baseValue, addValue, priority, isRatio, attributeType)
	{
	}

	private Nullable GetFormationPropertyConfig()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFormationPropertyById.GetConfig(Id, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public override string GetName()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable formationPropertyConfig = GetFormationPropertyConfig();
		if (!formationPropertyConfig.HasValue)
		{
			return "";
		}
		FormationProperty value = formationPropertyConfig.Value;
		return value.Name;
	}

	public override string GetIcon()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable formationPropertyConfig = GetFormationPropertyConfig();
		if (!formationPropertyConfig.HasValue)
		{
			return "";
		}
		FormationProperty value = formationPropertyConfig.Value;
		return value.Icon;
	}

	public override string GetDesc()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable formationPropertyConfig = GetFormationPropertyConfig();
		if (!formationPropertyConfig.HasValue)
		{
			return "";
		}
		FormationProperty value = formationPropertyConfig.Value;
		return value.Dec;
	}
}
