namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public interface ITotalTopUpPickRoleRewardItemData
{
	int Index { get; set; }

	int RoleId { get; set; }

	int RoleChain { get; set; }

	bool RoleOwned { get; set; }

	int ItemId { get; set; }

	int ItemCount { get; set; }

	bool CanClaim { get; set; }
}
