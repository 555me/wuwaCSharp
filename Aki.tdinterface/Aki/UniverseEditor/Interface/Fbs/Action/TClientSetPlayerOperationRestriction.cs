namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TClientSetPlayerOperationRestriction : byte
{
	NONE,
	IClientDisableAllPlayerOperation,
	IClientDisableModulePlayerOperation,
	IClientEnableAllPlayerOperation
}
