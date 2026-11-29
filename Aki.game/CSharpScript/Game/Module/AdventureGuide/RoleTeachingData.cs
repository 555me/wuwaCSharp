using Aki.Config;

namespace CSharpScript.Game.Module.AdventureGuide;

public class RoleTeachingData
{
	public RoleDataBase RoleData;

	public RoleInfo RoleInfo;

	public RoleTeachingTab Config;

	public bool IsComplete;

	public RoleTeachingData(RoleDataBase roleData, in RoleTeachingTab config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RoleData = roleData;
		RoleInfo = roleData.GetRoleConfig();
		Config = config;
	}
}
