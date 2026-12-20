using System;
using Aki.Config;

public class RolePartyComponent : EntityComponent
{
	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		BaseTagComponent baseTagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		Nullable roleConfig = component.GetRoleConfig();
		InfluenceConfig instance = InfluenceConfig.Instance;
		RoleInfo value = roleConfig.Value;
		Nullable influenceConfig = instance.GetInfluenceConfig(value.PartyId);
		if (!influenceConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)29, "势力.xlsx配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)component.GetRoleId())));
			return true;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			Influence value2 = influenceConfig.Value;
			if (num2 >= value2.PartyTagsLength)
			{
				break;
			}
			value2 = influenceConfig.Value;
			baseTagComponent.AddTag(value2.PartyTags(num));
			num++;
		}
		return true;
	}
}
