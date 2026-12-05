namespace Aki.TDConfigMgr.Action;

public class IModifyAlertValue_SetValue
{
	public EAlertSystemOption Type;

	public int AreaId;

	public ISetAlertValueType? SetType;

	public IAlertValueSpeedChangeType? ChangeSpeed;
}
