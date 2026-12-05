namespace Aki.UniverseEditor.Interface.Fbs.Var;

public enum TVarRef : byte
{
	NONE,
	IConstVarRef,
	IGlobalVarRef,
	IOtherVarRef,
	ISelfVarRef,
	ISystemVarRef
}
