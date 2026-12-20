using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace UnrealEngine;

public abstract class UnrealScriptDelegate : UnrealProxyObject
{
	protected unsafe delegate void CallbackType(nint Handle, byte* Parameters);

	private static readonly List<CallbackType> Registered;

	protected UnrealScriptDelegate()
	{
	}

	protected UnrealScriptDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	protected UnrealScriptDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	protected static int RegisterDelegate(CallbackType Callback)
	{
		Registered.Add(Callback);
		return Registered.Count - 1;
	}

	private unsafe static void OnNativeCallback_RuntimeInvoke2(nint Handle, int Delegate, byte* Parameters)
	{
		Registered[Delegate](Handle, Parameters);
	}

	private static void FreeHandle(nint Handle)
	{
		GCHandle.FromIntPtr(Handle).Free();
	}

	public abstract void DynamicBind(Delegate Callback);

	static UnrealScriptDelegate()
	{
		int num = 1;
		List<CallbackType> list = new List<CallbackType>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<CallbackType> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = null;
		Registered = list;
	}
}
