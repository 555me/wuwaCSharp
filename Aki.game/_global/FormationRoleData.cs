public class FormationRoleData
{
	public readonly int Position;

	public readonly int ConfigId;

	public readonly int RoleSkinId;

	public readonly int PlayerId;

	public readonly int Level;

	public readonly int MultiSkillBranchIndex;

	public readonly FormationRoleEquip? Equip;

	public string? PlayerName;

	public string? ThirdPartyOnlineId;

	public int? OnlineIndex;

	public FormationRoleData(int position, int configId, int roleSkinId, int level, int playerId, int multiSkillBranchIndex, FormationRoleEquip? equip = null)
	{
		Position = position;
		ConfigId = configId;
		RoleSkinId = roleSkinId;
		PlayerId = playerId;
		Level = level;
		MultiSkillBranchIndex = multiSkillBranchIndex;
		Equip = equip;
	}
}
