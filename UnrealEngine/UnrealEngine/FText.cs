using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.Text, PropertiesSize = 24)]
public class FText : UnrealProxyObject
{
	public static FText Empty = new FText();

	public override bool AllowMoveAssign => true;

	public override bool AllowCopyAssign => true;

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void* AllocText();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void DeallocText(nint NativePtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeConstruct(nint Src, int Num = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeDestruct(nint Src, int Num = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void NativeCopy(void* Dest, void* Src, int Num = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void NativeMove(void* Dest, void* Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FindIndex(nint Arr, int Num, nint Value);

	protected unsafe override nint AllocNativePtr()
	{
		return (nint)AllocText();
	}

	protected override void DeallocNativePtr()
	{
		DeallocText(_NativePtr);
	}

	public unsafe override void MoveAssign(nint FromNativePtr)
	{
		NativeMove((void*)NativePtr, (void*)FromNativePtr);
	}

	public unsafe override void CopyAssign(nint FromNativePtr)
	{
		NativeCopy((void*)NativePtr, (void*)FromNativePtr);
	}

	public FText()
	{
	}

	public FText(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FText(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public unsafe FText(string? Text)
	{
		if (Text != null && Text.Length != 0)
		{
			fixed (char* ptr = Text)
			{
				FromString(NativePtr, new FCSharpStringView(ptr, Text.Length));
			}
		}
	}

	public override string ToString()
	{
		if (_NativePtr == 0)
		{
			return "(null)";
		}
		return ToString(NativePtr);
	}

	public unsafe void FromString(string? Text)
	{
		if (!string.IsNullOrEmpty(Text))
		{
			fixed (char* ptr = Text)
			{
				FromString(NativePtr, new FCSharpStringView(ptr, Text.Length));
			}
		}
		else
		{
			FromString(NativePtr, default(FCSharpStringView));
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string ToString(nint TextPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void FromString(nint TextPtr, in FCSharpStringView view);

	public unsafe override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		NativeCopy((void*)DestPtr, (void*)NativePtr);
	}

	public static implicit operator FText(string? String)
	{
		if (String == null)
		{
			String = string.Empty;
		}
		return new FText(String);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int EqualTo(nint TextA, nint TextB, ETextComparisonLevel ComparisonLevel = ETextComparisonLevel.Default);

	public static bool operator ==(FText? A, FText? B)
	{
		if ((object)A == B)
		{
			return true;
		}
		if ((object)A == null || (object)B == null)
		{
			return false;
		}
		if (A._NativePtr == B._NativePtr)
		{
			return true;
		}
		if (A._NativePtr == IntPtr.Zero || B._NativePtr == IntPtr.Zero)
		{
			return false;
		}
		return EqualTo(A.NativePtr, B.NativePtr) == 0;
	}

	public static bool operator !=(FText? A, FText? B)
	{
		return !(A == B);
	}

	public override bool Equals(object? Obj)
	{
		if (Obj is FText fText)
		{
			return this == fText;
		}
		return false;
	}
}
