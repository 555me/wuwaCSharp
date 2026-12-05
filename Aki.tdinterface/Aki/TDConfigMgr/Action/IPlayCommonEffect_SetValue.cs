namespace Aki.TDConfigMgr.Action;

public class IPlayCommonEffect_SetValue
{
	public EEffectType Type;

	public string Path;

	public IBasePos2 Pos2;

	public float? DestroyTime;

	public bool? PlayEffectEnd;
}
