using System;

namespace UnrealEngine.Bulitin.Utils;

public static class TypeUtils
{
	public static object CreateTArray(Type InnerType, nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
	{
		return Activator.CreateInstance(typeof(TArray<>).MakeGenericType(InnerType), NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove);
	}

	public static object CreateTSet(Type InnerType, nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
	{
		return Activator.CreateInstance(typeof(TSet<>).MakeGenericType(InnerType), NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove);
	}

	public static object CreateTMap(Type KeyInnerType, Type ValueInnerType, nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
	{
		return Activator.CreateInstance(typeof(TMap<, >).MakeGenericType(KeyInnerType, ValueInnerType), NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove);
	}
}
