using CSharpScript.Game.Module.Common.MediumItemGrid;

public class MultiTeamRoleGridData
{
	private RoleDataBase? Role;

	private bool IsRecommend;

	private bool IsHighlight;

	private bool IsLock;

	private bool IsUnRecommend;

	private bool IsDisable;

	private MediumItemGridCostComponentData? ShowCostData;

	private bool UseRoleItemAddtion;

	private bool IsWarning;

	public RoleDataBase? GetRole()
	{
		return Role;
	}

	public MediumItemGridCostComponentData? GetShowCostData()
	{
		return ShowCostData;
	}

	public bool GetUseRoleItemAddtion()
	{
		return UseRoleItemAddtion;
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

	public bool GetIsDisable()
	{
		return IsDisable;
	}

	public bool GetIsUnRecommend()
	{
		return IsUnRecommend;
	}

	public bool GetIsWarning()
	{
		return IsWarning;
	}

	public static MultiTeamRoleGridData Phrase(RoleDataBase role, bool isRecommend, bool isHighlight, bool isLock = false, bool isUnRecommend = false, MediumItemGridCostComponentData? showCostData = null, bool isDisable = false, bool useRoleItemAddtion = false, bool isWarning = false)
	{
		return new MultiTeamRoleGridData
		{
			Role = role,
			IsRecommend = isRecommend,
			IsHighlight = isHighlight,
			IsLock = isLock,
			IsUnRecommend = isUnRecommend,
			ShowCostData = showCostData,
			IsDisable = isDisable,
			UseRoleItemAddtion = useRoleItemAddtion,
			IsWarning = isWarning
		};
	}
}
