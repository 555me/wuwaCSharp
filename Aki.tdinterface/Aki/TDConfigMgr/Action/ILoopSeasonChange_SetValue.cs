namespace Aki.TDConfigMgr.Action;

public class ILoopSeasonChange_SetValue
{
	public EClientSetSeasonStateType Type;

	public bool EnableLoop;

	public ISeasonLoopConfig SpringConfig;

	public ISeasonLoopConfig SummerConfig;

	public ISeasonLoopConfig AutumnConfig;

	public ISeasonLoopConfig WinterConfig;
}
