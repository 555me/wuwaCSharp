using System.Collections.Generic;
using System.Text;

public class DamageStatisticsData
{
	private readonly Dictionary<int, TargetDamageStatistics> TargetTotalDamage = new Dictionary<int, TargetDamageStatistics>();

	public readonly int RoleId;

	public readonly string RoleName;

	public readonly string DamageType;

	public readonly bool IsHeal;

	public DamageStatisticsData(int roleId, string roleName, string damageType, bool isHeal)
	{
		RoleId = roleId;
		RoleName = roleName;
		DamageType = damageType;
		IsHeal = isHeal;
	}

	public void AddDamageValue(int targetId, int damage)
	{
		if (!TargetTotalDamage.TryGetValue(targetId, out TargetDamageStatistics value))
		{
			value = new TargetDamageStatistics(targetId);
			if (!value.IsValid)
			{
				return;
			}
			TargetTotalDamage[targetId] = value;
		}
		value.AddDamageValue(damage);
	}

	public int GetTargetCount()
	{
		return TargetTotalDamage.Count;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TargetDamageStatistics value in TargetTotalDamage.Values)
		{
			stringBuilder.Append(value.ToString());
		}
		return StringUtils.Format("{0},{1},{2},{3}{4}\n", new string[5]
		{
			RoleId.ToString(),
			RoleName,
			IsHeal ? "治疗" : "伤害",
			DamageType,
			stringBuilder.ToString()
		});
	}
}
