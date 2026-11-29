using System;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

public class TipsCharacterData : ItemTipsData
{
	private readonly string RoleName = "";

	private readonly Nullable ElementConfig;

	private readonly string RoleHeadTexturePath = "";

	private readonly string RoleIntroduction = "";

	public TipsCharacterData(ItemTipsParam data)
		: base(data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		ItemType = EItemTipsType.Character;
		RoleConfig instance = RoleConfig.Instance;
		Nullable roleConfig = instance.GetRoleConfig(ConfigId);
		RoleInfo value = roleConfig.Value;
		int parentId = value.ParentId;
		if (parentId > 0)
		{
			roleConfig = instance.GetRoleConfig(parentId);
		}
		value = roleConfig.Value;
		int elementId = value.ElementId;
		value = roleConfig.Value;
		RoleName = value.Name;
		ElementConfig = ElementInfoConfig.Instance.GetElementInfo(elementId);
		value = roleConfig.Value;
		RoleHeadTexturePath = value.RoleHeadIconBig;
		value = roleConfig.Value;
		RoleIntroduction = value.Introduction;
	}

	public string GetRoleName()
	{
		return RoleName;
	}

	public ElementInfo GetElementConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ElementConfig.Value;
	}

	public string GetHeadTexutePath()
	{
		return RoleHeadTexturePath;
	}

	public string GetRoleIntroduction()
	{
		return RoleIntroduction;
	}
}
