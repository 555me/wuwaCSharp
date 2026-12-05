namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IClientSetPlayerOperationRestriction_Union : byte
{
	NONE,
	IClientSetPlayerOperationRestriction,
	IClientEnableAllPlayerOperation,
	IClientDisableAllPlayerOperation,
	IClientDisableModulePlayerOperation
}
