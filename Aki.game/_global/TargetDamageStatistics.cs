using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;

public class TargetDamageStatistics
{
	private int DamageTotal;

	private readonly bool IsMonster;

	private readonly bool IsRole;

	private readonly int ConfigId;

	public readonly int TargetId;

	private readonly string TargetName;

	public bool IsValid = true;

	public TargetDamageStatistics(int inTargetId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		TargetId = inTargetId;
		CreatureDataComponent component = EntitySystem.Instance.Get(TargetId).GetComponent<CreatureDataComponent>();
		EEntityType entityType = component.GetEntityType();
		IsMonster = (int)entityType == 2;
		IsRole = (int)entityType == 0;
		ConfigId = 0;
		TargetName = "";
		if (IsMonster)
		{
			ConfigId = component.GetPbDataId();
			TargetName = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
		}
		else if (IsRole)
		{
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId != 0)
			{
				ConfigId = baseRoleId;
				RoleInfo value = RoleConfig.Instance.GetRoleConfig(ConfigId).Value;
				TargetName = RoleConfig.Instance.GetRoleName(value.Name);
			}
			else
			{
				IsValid = false;
			}
		}
	}

	public void AddDamageValue(int damage)
	{
		DamageTotal += damage;
	}

	public override string ToString()
	{
		return StringUtils.Format(",{0},{1},{2},{3},{4}", new string[5]
		{
			IsMonster ? "怪物" : (IsRole ? "角色" : "出错？？"),
			TargetName,
			ConfigId.ToString(),
			TargetId.ToString(),
			DamageTotal.ToString()
		});
	}
}
