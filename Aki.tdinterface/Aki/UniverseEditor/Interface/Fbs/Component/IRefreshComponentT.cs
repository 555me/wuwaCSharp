namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshComponentT
{
	public bool Disabled { get; set; }

	public TRefreshRuleUnion RefreshRule { get; set; }

	public bool IsDisableRefreshAfterDroppingReward { get; set; }

	public bool IsResetOnDungeonRestart { get; set; }

	public byte NullMask { get; set; }

	public IRefreshComponentT()
	{
		Disabled = false;
		RefreshRule = null;
		IsDisableRefreshAfterDroppingReward = false;
		IsResetOnDungeonRestart = false;
		NullMask = 0;
	}
}
