namespace UnrealEngine;

public static class TWeakObjectPtrExtensions
{
	public static UClassStackOnlyPtr GetClass<T>(this TWeakObjectPtr<T> weakObjectPtr) where T : UClass
	{
		return weakObjectPtr._WeakObjectPtr.GetNativePtr();
	}
}
