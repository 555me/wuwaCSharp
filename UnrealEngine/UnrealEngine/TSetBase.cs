using UnrealEngine.Extension;

namespace UnrealEngine;

public abstract class TSetBase : UnrealProxyObject, IClearable
{
	protected TSetBase()
	{
	}

	protected TSetBase(nint NativeScriptSetPtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativeScriptSetPtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public abstract void Clear();
}
