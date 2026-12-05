using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public class UE
{
	public static T NewObject<T>(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags) where T : UnrealUObject, IUnrealUObject
	{
		return BuiltinUtils.CreateUObjectByNativePointer_Internal(BuiltinUtils.AllocNativeUObject(T.StaticClass().NativePtr, Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags)) as T;
	}
}
