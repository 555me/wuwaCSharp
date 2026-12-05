namespace Aki.TDConfigMgr.Action;

public class IDisableModulePlayerOperation_SetValue
{
	public EPlayerOperationType Type;

	public IMoveOperationType? MoveOption;

	public ISkillOperationType? SkillOption;

	public ICameraOperationType? CameraOption;

	public IUiOperationType? UiOption;

	public ISceneInteractionOperationType? SceneInteractionOption;

	public IPlayerAiControlBase? PlayerAiOption;
}
