#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class UnrealObject : IUnrealObject
{
	internal nint _NativePtr;

	public nint NativePtr
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			SharpherealAssert.NativePtrAssert(_NativePtr);
			return _NativePtr;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public nint GetNativePtr_Unchecked()
	{
		return _NativePtr;
	}

	protected UnrealObject()
	{
	}

	protected UnrealObject(nint NativePtr)
	{
		SharpherealAssert.NativePtrAssert(NativePtr);
		_NativePtr = NativePtr;
	}

	public virtual bool IsValid()
	{
		return _NativePtr != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED")]
	public void FastCheckIsValid()
	{
		if (_NativePtr == 0)
		{
			throw new InvalidUObjectOwnerException();
		}
	}
}
