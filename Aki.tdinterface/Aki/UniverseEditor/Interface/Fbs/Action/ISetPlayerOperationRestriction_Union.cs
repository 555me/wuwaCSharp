namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum ISetPlayerOperationRestriction_Union : byte
{
	NONE,
	ISetPlayerOperationRestriction,
	IEnableAllPlayerOperation,
	IDisableAllPlayerOperation,
	IDisableModulePlayerOperation
}
