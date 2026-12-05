using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIArtText")]
[UnrealStructLayout(2384, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2384)]
public class UUIArtText : UUIBatchGeometryRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIArtText";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ArtTextData;

	internal static int __PropertyOffset_Text;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_Space;

	internal static int __PropertyOffset_IsWidthControlledByText;

	public unsafe ULGUIArtTextData? ArtTextData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIArtTextData>((void**)(NativePtr + __PropertyOffset_ArtTextData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ArtTextData), value);
		}
	}

	public unsafe string Text
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Text));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Text), value);
		}
	}

	public unsafe float Size
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe FVector2D Space
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Space);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Space) = value;
		}
	}

	public unsafe bool IsWidthControlledByText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsWidthControlledByText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsWidthControlledByText) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIArtText()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIArtText(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetText(string NewText)
	{
		FString NewText2 = FString.AllocTemp(NewText);
		__SetText_Internal(NativePtr, in NewText2);
		FString.NativeDestruct(&NewText2);
	}

	public void SetSpace(FVector2D NewSpace)
	{
		__SetSpace_Internal(NativePtr, NewSpace);
	}

	public void SetSize(float NewSize)
	{
		__SetSize_Internal(NativePtr, NewSize);
	}

	public void SetIsWidthControlledByText(bool NewValue)
	{
		__SetIsWidthControlledByText_Internal(NativePtr, NewValue);
	}

	public void SetArtTextData(ULGUIArtTextData? NewArtTextData)
	{
		__SetArtTextData_Internal(NativePtr, NewArtTextData?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe string GetText()
	{
		return FString.ToStringAndDeleteNativePtr(__GetText_Internal(NativePtr));
	}

	public FVector2D GetSpace()
	{
		return __GetSpace_Internal(NativePtr);
	}

	public float GetSize()
	{
		return __GetSize_Internal(NativePtr);
	}

	public float GetIsWidthControlledByText()
	{
		return __GetIsWidthControlledByText_Internal(NativePtr);
	}

	public ULGUIArtTextData? GetArtTextData()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIArtTextData>(__GetArtTextData_Internal(NativePtr));
	}

	public bool CheckTextValid()
	{
		return __CheckTextValid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetText_Internal(nint @this, in FString NewText);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpace_Internal(nint @this, FVector2D NewSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSize_Internal(nint @this, float NewSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsWidthControlledByText_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetArtTextData_Internal(nint @this, nint NewArtTextData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetSpace_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetIsWidthControlledByText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetArtTextData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckTextValid_Internal(nint @this);

	static UUIArtText()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIArtText");
	}

	protected UUIArtText(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
