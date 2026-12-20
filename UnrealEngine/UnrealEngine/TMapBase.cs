using UnrealEngine.Extension;

namespace UnrealEngine;

public abstract class TMapBase : UnrealProxyObject, IClearable
{
	protected TMapBase()
	{
	}

	protected TMapBase(nint NativeScriptMapPtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativeScriptMapPtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public abstract void Clear();
}
