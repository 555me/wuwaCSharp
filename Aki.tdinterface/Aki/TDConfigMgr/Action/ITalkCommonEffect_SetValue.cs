namespace Aki.TDConfigMgr.Action;

public class ITalkCommonEffect_SetValue
{
	public ETalkEffectType Type;

	public string Path;

	public IAbsolutePos2 Pos2;

	public bool? StartFromLoop;
}
