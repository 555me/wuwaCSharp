namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableModulePlayerOperationT
{
	public EPlayerOperationType Type { get; set; }

	public TMoveOperationUnion MoveOption { get; set; }

	public TSkillOperationUnion SkillOption { get; set; }

	public TCameraOperationUnion CameraOption { get; set; }

	public TUiOperationUnion UiOption { get; set; }

	public TSceneInteractionOperationUnion SceneInteractionOption { get; set; }

	public TPlayerAiControlUnion PlayerAiOption { get; set; }

	public IDisableModulePlayerOperationT()
	{
		Type = EPlayerOperationType.EnableAll;
		MoveOption = null;
		SkillOption = null;
		CameraOption = null;
		UiOption = null;
		SceneInteractionOption = null;
		PlayerAiOption = null;
	}
}
