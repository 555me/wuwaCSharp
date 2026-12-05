using Aki.Config;

public class RoleAttrListScrollData : AttrListScrollData
{
	public RoleAttrListScrollData(int id, double baseValue, double addValue, int priority, bool isRatio, CommonComponentDefine.EAttributeType attributeType)
		: base(id, baseValue, addValue, priority, isRatio, attributeType)
	{
	}

	private PropertyIndex GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return PropertyIndexConfig.Instance.GetPropertyIndexInfo(Id).Value;
	}

	public override string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex config = GetConfig();
		return config.Name;
	}

	public override string GetIcon()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex config = GetConfig();
		return config.Icon;
	}

	public override string GetDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PropertyIndex config = GetConfig();
		return config.Dec;
	}
}
