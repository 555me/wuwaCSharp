using System;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class UnrealUserDefinedStructProxy : UnrealScriptStructProxy
{
	protected UnrealUserDefinedStructProxy()
	{
		BuiltinUtils.AddRefForUUserDefinedStruct(GetUStructPtr());
	}

	protected UnrealUserDefinedStructProxy(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
		if (IsNativePtrAllocated)
		{
			BuiltinUtils.AddRefForUUserDefinedStruct(GetUStructPtr());
		}
	}

	protected UnrealUserDefinedStructProxy(nint NativePtr, bool bWithMoveConstruct, bool bWithCopyConstructIfCannotMove)
		: base(NativePtr, bWithMoveConstruct, bWithCopyConstructIfCannotMove)
	{
		BuiltinUtils.AddRefForUUserDefinedStruct(GetUStructPtr());
	}

	protected override void OnScriptObjectDestruct()
	{
		if (_NativePtr != IntPtr.Zero && IsNativePtrAllocated)
		{
			BuiltinUtils.DecRefForUUserDefinedStruct(GetUStructPtr());
		}
		base.OnScriptObjectDestruct();
	}
}
