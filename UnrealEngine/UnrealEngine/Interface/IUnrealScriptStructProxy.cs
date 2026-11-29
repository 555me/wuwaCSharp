namespace UnrealEngine.Interface;

public interface IUnrealScriptStructProxy : IUnrealScriptStruct, IUnrealObject
{
	static abstract IUnrealScriptStructProxy CreateFromPointer(nint Pointer);

	static abstract IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner);
}
