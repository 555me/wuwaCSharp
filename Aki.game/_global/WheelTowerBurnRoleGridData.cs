using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class WheelTowerBurnRoleGridData
{
	private RoleDataBase? Role;

	private bool IsRecommend;

	private bool IsHighlight;

	private bool IsLock;

	private bool IsUnRecommend;

	private MediumItemGridCostComponentData? ShowCostData;

	private EWheelTowerRoleBurnState BurnState;

	public RoleDataBase? GetRole()
	{
		return Role;
	}

	public EWheelTowerRoleBurnState GetBurnState()
	{
		return BurnState;
	}

	public void SetBurnState(EWheelTowerRoleBurnState burnState)
	{
		BurnState = burnState;
	}

	public MediumItemGridCostComponentData? GetShowCostData()
	{
		return ShowCostData;
	}

	public bool GetIsRecommend()
	{
		return IsRecommend;
	}

	public bool GetIsHighlight()
	{
		return IsHighlight;
	}

	public bool GetIsLock()
	{
		return IsLock;
	}

	public bool GetIsUnRecommend()
	{
		return IsUnRecommend;
	}

	public static WheelTowerBurnRoleGridData PhraseBurnRole(RoleDataBase role, EWheelTowerRoleBurnState burnState)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData = new WheelTowerBurnRoleGridData
		{
			Role = role,
			BurnState = burnState
		};
		int roleEnergy = WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(role.GetDataId());
		wheelTowerBurnRoleGridData.ShowCostData = new MediumItemGridCostComponentData
		{
			Cost = roleEnergy,
			Color = ((roleEnergy > 0) ? TowerData.highColor.Value : TowerData.redColor.Value)
		};
		return wheelTowerBurnRoleGridData;
	}

	public static WheelTowerBurnRoleGridData Phrase(RoleDataBase role, bool isRecommend, bool isHighlight, bool isLock = false, bool isUnRecommend = false, MediumItemGridCostComponentData? showCostData = null, EWheelTowerRoleBurnState burnState = EWheelTowerRoleBurnState.Burnable)
	{
		return new WheelTowerBurnRoleGridData
		{
			Role = role,
			IsRecommend = isRecommend,
			IsHighlight = isHighlight,
			IsLock = isLock,
			IsUnRecommend = isUnRecommend,
			ShowCostData = showCostData,
			BurnState = burnState
		};
	}
}
