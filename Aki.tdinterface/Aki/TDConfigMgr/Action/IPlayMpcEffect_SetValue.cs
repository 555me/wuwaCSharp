using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IPlayMpcEffect_SetValue
{
	public EEffectType Type;

	public string Path;

	public IBasePos2 Pos2;

	public List<IPostProcessVolumeCenterPosition> Params;
}
