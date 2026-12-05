using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.SoftObject, PropertiesSize = 48)]
public class FSoftObjectPtr : UnrealProxyObject, IEqualityOperators<FSoftObjectPtr, FSoftObjectPtr, bool>, IEquatable<FSoftObjectPtr>, IUnrealStructProxy<FSoftObjectPtr>
{
	[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 48)]
	internal struct FSoftObjectPtrView
	{
		[FieldOffset(0)]
		internal readonly FWeakObjectPtr WeakObjectPtr;

		[FieldOffset(8)]
		internal readonly int TagAtLastTest;

		[FieldOffset(16)]
		internal readonly FSoftObjectPathStruct SoftObjectPath;
	}

	public const int __Size = 48;

	public const int __Pack = 8;

	private unsafe FSoftObjectPtrView* View => (FSoftObjectPtrView*)_NativePtr;

	public static int Size => 48;

	public static int MinAlignment => 8;

	public override bool AllowMoveAssign => false;

	public override bool AllowCopyAssign => true;

	public FSoftObjectPtr()
	{
	}

	public FSoftObjectPtr(nint OtherNativePtr, bool bWithMoveAssign = false, bool bWithCopyAssignIfCannotMove = true)
		: base(OtherNativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public FSoftObjectPtr(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSoftObjectPtr(UClassStackOnlyPtr Class)
	{
		Set(Class);
	}

	public FSoftObjectPtr(UnrealUObject? Object)
	{
		Set(Object);
	}

	public FSoftObjectPtr(string ObjectPath)
	{
		Set(new FSoftObjectPath(ObjectPath));
	}

	public FSoftObjectPtr(FSoftObjectPath ObjectPath)
	{
		Set(ObjectPath);
	}

	public new bool IsValid()
	{
		if (base.IsValid())
		{
			return Get() != null;
		}
		return false;
	}

	public UnrealUObject? Get()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(GetNativePtr());
	}

	public nint GetNativePtr()
	{
		return Get(_NativePtr);
	}

	public unsafe FSoftObjectPath ToSoftObjectPath()
	{
		return View->SoftObjectPath;
	}

	public string ToAssetPathName()
	{
		FName assetPathName = GetAssetPathName();
		if (!(assetPathName == FName.NAME_None))
		{
			return assetPathName.ToString();
		}
		return string.Empty;
	}

	public unsafe FName GetAssetPathName()
	{
		return View->SoftObjectPath.AssetPathName;
	}

	public string GetAssetFullPath()
	{
		return ToString();
	}

	public unsafe static bool operator ==(FSoftObjectPtr? Left, FSoftObjectPtr? Right)
	{
		if ((object)Left == Right)
		{
			return true;
		}
		if ((object)Left == null || (object)Right == null)
		{
			return false;
		}
		if (Left._NativePtr == Right._NativePtr)
		{
			return true;
		}
		if (Left._NativePtr == IntPtr.Zero || Right._NativePtr == IntPtr.Zero)
		{
			return false;
		}
		FSoftObjectPtrView* view = Left.View;
		FSoftObjectPtrView* view2 = Right.View;
		return view->SoftObjectPath == view2->SoftObjectPath;
	}

	public static bool operator !=(FSoftObjectPtr? Left, FSoftObjectPtr? Right)
	{
		return !(Left == Right);
	}

	public bool Equals(FSoftObjectPtr? Other)
	{
		return this == Other;
	}

	public override bool Equals(object? Obj)
	{
		if (Obj is FSoftObjectPtr other)
		{
			return Equals(other);
		}
		return false;
	}

	public unsafe override string ToString()
	{
		if (_NativePtr == IntPtr.Zero)
		{
			return string.Empty;
		}
		return View->SoftObjectPath.ToString();
	}

	public unsafe override int GetHashCode()
	{
		return View->SoftObjectPath.GetHashCode();
	}

	public void Set(UnrealUObject? UObject)
	{
		SetFromUObject(NativePtr, UObject?.NativePtr ?? IntPtr.Zero);
	}

	public void Set(UClassStackOnlyPtr UClass)
	{
		SetFromUObject(NativePtr, UClass.NativePtr);
	}

	public void Set(FSoftObjectPath ObjectPath)
	{
		SetFromSoftObjectPath(NativePtr, ObjectPath.NativePtr);
	}

	public void Reset()
	{
		Reset(NativePtr);
	}

	public void ResetWeakPtr()
	{
		ResetWeakPtr(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern nint Get(nint Self);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFromUObject(nint Self, nint UObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFromSoftObjectPath(nint Self, nint ObjectPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Reset(nint Self);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void ResetWeakPtr(nint Self);

	public static FSoftObjectPtr Create(nint Src)
	{
		return new FSoftObjectPtr(Src);
	}

	public static FSoftObjectPtr Create(nint Src, UnrealObject? MemoryOwner)
	{
		return new FSoftObjectPtr(Src, MemoryOwner);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeConstruct(nint Pointer, int ArrDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeDestruct(nint Pointer, int ArrDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeCopy(nint Dest, nint Src, int ArrDim = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int NativeFindIndex(nint Pointer, int ArrDim, nint Value);

	protected unsafe override nint AllocNativePtr()
	{
		void* ptr = BuiltinUtils.Malloc((nuint)Size, (uint)MinAlignment);
		NativeConstruct((nint)ptr);
		return (nint)ptr;
	}

	protected unsafe override void DeallocNativePtr()
	{
		NativeDestruct(_NativePtr);
		BuiltinUtils.Free((void*)_NativePtr);
	}

	public override void CopyAssign(nint FromNativePtr)
	{
		NativeCopy(_NativePtr, FromNativePtr);
	}

	public override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		NativeCopy(DestPtr, _NativePtr);
	}
}
