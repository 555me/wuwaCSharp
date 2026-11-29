public class ReconnectResult
{
	public EReconnectResult Result;

	public EReconnectProcessStep Step = EReconnectProcessStep.Max;

	public int? ErrorCode;

	public bool IsPermittedSilentLogin;

	public ReconnectResult(EReconnectResult result, EReconnectProcessStep step, int? errorCode = null, bool isPermittedSilentLogin = false)
	{
		Result = result;
		Step = step;
		ErrorCode = errorCode;
		IsPermittedSilentLogin = isPermittedSilentLogin;
	}
}
