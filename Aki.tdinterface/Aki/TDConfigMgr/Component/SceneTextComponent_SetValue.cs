using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class SceneTextComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public string DisplayState;

	public PosAndRot? RelativeTransform;

	public ISceneTextTypeBase TextConfig;
}
