namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IActionContextType_Union : byte
{
	NONE,
	IActionContextType,
	IEntityActionContext,
	IFlowActionContext,
	ILevelPlayActionContext,
	ICommonBtActionContext,
	IQuestActionContext,
	IGmActionContext,
	IToolEditorActionContext,
	ICsvActionContext
}
