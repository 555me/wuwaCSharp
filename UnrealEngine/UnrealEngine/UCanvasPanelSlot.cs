using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.CanvasPanelSlot")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class UCanvasPanelSlot : UPanelSlot, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.CanvasPanelSlot";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAutoSize;

	internal static int __PropertyOffset_ZOrder;

	public unsafe bool bAutoSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoSize) = value;
		}
	}

	public unsafe int ZOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ZOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ZOrder) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCanvasPanelSlot()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCanvasPanelSlot(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetZOrder(int InZOrder)
	{
		__SetZOrder_Internal(NativePtr, InZOrder);
	}

	public void SetSize(FVector2D InSize)
	{
		__SetSize_Internal(NativePtr, InSize);
	}

	public void SetPosition(FVector2D InPosition)
	{
		__SetPosition_Internal(NativePtr, InPosition);
	}

	public void SetOffsets(FMargin InOffset)
	{
		__SetOffsets_Internal(NativePtr, InOffset);
	}

	public void SetMinimum(FVector2D InMinimumAnchors)
	{
		__SetMinimum_Internal(NativePtr, InMinimumAnchors);
	}

	public void SetMaximum(FVector2D InMaximumAnchors)
	{
		__SetMaximum_Internal(NativePtr, InMaximumAnchors);
	}

	public void SetAutoSize(bool InbAutoSize)
	{
		__SetAutoSize_Internal(NativePtr, InbAutoSize);
	}

	public void SetAnchors(FAnchors? InAnchors)
	{
		__SetAnchors_Internal(NativePtr, (InAnchors ?? new FAnchors()).NativePtr);
	}

	public void SetAlignment(FVector2D InAlignment)
	{
		__SetAlignment_Internal(NativePtr, InAlignment);
	}

	public int GetZOrder()
	{
		return __GetZOrder_Internal(NativePtr);
	}

	public FVector2D GetSize()
	{
		return __GetSize_Internal(NativePtr);
	}

	public FVector2D GetPosition()
	{
		return __GetPosition_Internal(NativePtr);
	}

	public FMargin GetOffsets()
	{
		return __GetOffsets_Internal(NativePtr);
	}

	public bool GetAutoSize()
	{
		return __GetAutoSize_Internal(NativePtr);
	}

	public FAnchors GetAnchors()
	{
		return new FAnchors(__GetAnchors_Internal(NativePtr), null);
	}

	public FVector2D GetAlignment()
	{
		return __GetAlignment_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetZOrder_Internal(nint @this, int InZOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSize_Internal(nint @this, FVector2D InSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPosition_Internal(nint @this, FVector2D InPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOffsets_Internal(nint @this, FMargin InOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinimum_Internal(nint @this, FVector2D InMinimumAnchors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaximum_Internal(nint @this, FVector2D InMaximumAnchors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoSize_Internal(nint @this, bool InbAutoSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchors_Internal(nint @this, nint InAnchors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlignment_Internal(nint @this, FVector2D InAlignment);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetZOrder_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetOffsets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAutoSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAnchors_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetAlignment_Internal(nint @this);

	static UCanvasPanelSlot()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.CanvasPanelSlot");
	}

	protected UCanvasPanelSlot(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
