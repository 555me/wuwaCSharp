namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TChangeEntityState : byte
{
	NONE,
	IChangeEntityStateBatchDirectly,
	IChangeEntityStateDirectly,
	IChangeEntityStateLoop
}
