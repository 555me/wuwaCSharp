using UnrealEngine.Extension;

namespace UnrealEngine;

public abstract class TArrayBase : UnrealProxyObject, IClearable
{
	protected TArrayBase()
	{
	}

	protected TArrayBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	protected TArrayBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public abstract void Clear();
}
