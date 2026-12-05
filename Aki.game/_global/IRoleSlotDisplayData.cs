using System;

public class IRoleSlotDisplayData
{
	public class WeeklyRogueData
	{
		public bool IsRecommendRole;
	}

	public class TowerCostData
	{
		public int CurrentCost;

		public int NeedCost;

		public bool IsHaveChallenge;
	}

	public class SkillBranchData
	{
		public bool IsMulti;

		public bool IsSelf;

		public bool IsHiddenByInstSubType;

		public int ActiveBranchIndex;
	}

	public class PrepareData
	{
		public bool IsRoleConflict;

		public bool ShouldSuppressByGameplay;

		public Nullable PlayerUiState;

		public bool IsHost;
	}

	public int ConfigId;

	public int SkinId;

	public int Level;

	public string Name = "";

	public int OnlineIndex;

	public int PlayerId;

	public string ThirdPartyOnlineId = "";

	public bool CanUseSpecialTrialRole;

	public bool IsDead;

	public bool IsTrialRole;

	public bool IsSelf;

	public bool IsMultiContext;

	public bool IsThirdPartyVisible;

	public WeeklyRogueData? WeeklyRogue;

	public TowerCostData? TowerCost;

	public SkillBranchData? SkillBranch;

	public PrepareData? Prepare;

	public FormationRoleEquip? Equip;
}
