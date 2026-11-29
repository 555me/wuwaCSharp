namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISingleBtnQteT
{
	public EQteType Type { get; set; }

	public int QteId { get; set; }

	public IQteCallbackT SuccessCallback { get; set; }

	public IQteCallbackT FailureCallback { get; set; }

	public ISingleBtnQteT()
	{
		Type = EQteType.SingleBtn;
		QteId = 0;
		SuccessCallback = null;
		FailureCallback = null;
	}
}
