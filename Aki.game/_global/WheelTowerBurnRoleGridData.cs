using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class WheelTowerBurnRoleGridData
{
	private RoleDataBase? _role;

	private bool _isRecommend;

	private bool _isHighlight;

	private bool _isLock;

	private bool _isUnRecommend;

	private MediumItemGridCostComponentData? _showCostData;

	private EWheelTowerRoleBurnState _burnState;

	public RoleDataBase? GetRole()
	{
		return _role;
	}

	public EWheelTowerRoleBurnState GetBurnState()
	{
		return _burnState;
	}

	public void SetBurnState(EWheelTowerRoleBurnState burnState)
	{
		_burnState = burnState;
	}

	public MediumItemGridCostComponentData? GetShowCostData()
	{
		return _showCostData;
	}

	public bool GetIsRecommend()
	{
		return _isRecommend;
	}

	public bool GetIsHighlight()
	{
		return _isHighlight;
	}

	public bool GetIsLock()
	{
		return _isLock;
	}

	public bool GetIsUnRecommend()
	{
		return _isUnRecommend;
	}

	public static WheelTowerBurnRoleGridData PhraseBurnRole(RoleDataBase role, EWheelTowerRoleBurnState burnState)
	{
		return new WheelTowerBurnRoleGridData
		{
			_role = role,
			_burnState = burnState
		};
	}

	public static WheelTowerBurnRoleGridData Phrase(RoleDataBase role, bool isRecommend, bool isHighlight, bool isLock = false, bool isUnRecommend = false, MediumItemGridCostComponentData? showCostData = null, EWheelTowerRoleBurnState burnState = EWheelTowerRoleBurnState.Burnable)
	{
		return new WheelTowerBurnRoleGridData
		{
			_role = role,
			_isRecommend = isRecommend,
			_isHighlight = isHighlight,
			_isLock = isLock,
			_isUnRecommend = isUnRecommend,
			_showCostData = showCostData,
			_burnState = burnState
		};
	}
}
