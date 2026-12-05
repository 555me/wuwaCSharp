namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IChangeEntityState_Union : byte
{
	NONE,
	IChangeEntityState,
	IChangeEntityStateDirectly,
	IChangeEntityStateBatchDirectly,
	IChangeEntityStateLoop
}
