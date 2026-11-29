namespace Aki.TDConfigMgr.Component;

public class ISingleBtnQte_SetValue
{
	public EQteType Type;

	public int QteId;

	public IQteCallback SuccessCallback;

	public IQteCallback FailureCallback;
}
