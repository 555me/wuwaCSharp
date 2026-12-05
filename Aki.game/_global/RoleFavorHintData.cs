using System;
using Aki.Config;

public class RoleFavorHintData
{
	public Nullable RoleConfig;

	public int Exp;

	public RoleFavorHintData(RoleInfo roleConfig, int exp)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RoleConfig = roleConfig;
		Exp = exp;
	}
}
