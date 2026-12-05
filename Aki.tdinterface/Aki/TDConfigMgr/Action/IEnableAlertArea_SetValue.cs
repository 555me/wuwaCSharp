namespace Aki.TDConfigMgr.Action;

public class IEnableAlertArea_SetValue
{
	public EAlertSystemOption Type;

	public int AreaId;

	public bool IsEnable;

	public IDisableAlertAreaCondition? AutoDisableCondition;
}
