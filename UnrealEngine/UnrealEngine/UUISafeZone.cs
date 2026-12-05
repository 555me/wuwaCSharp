#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISafeZone")]
[UnrealStructLayout(568, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 568)]
public class UUISafeZone : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetWidthAndHeightRadio_FunctionParams
	{
		[FieldOffset(0)]
		public float Left;

		[FieldOffset(4)]
		public float Right;

		[FieldOffset(8)]
		public float Top;

		[FieldOffset(12)]
		public float Bottom;
	}

	public new const string __ObjectPath = "/Script/LGUI.UISafeZone";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Padding;

	internal static int __PropertyOffset_DefaultMargin;

	internal static int __PropertyOffset_PadMargin;

	internal static int __PropertyOffset_DefFoldableSquareMargin;

	internal static int __PropertyOffset_CustomDeviceMargins;

	private TMap<string, FMargin>? _CustomDeviceMargins;

	private static nint __SetWidthAndHeightRadio_NativeFunctionPtr;

	private static nint __ForceApplyScreenAdaptation_NativeFunctionPtr;

	public unsafe FMargin Padding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_Padding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_Padding) = value;
		}
	}

	public unsafe FMargin DefaultMargin
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_DefaultMargin);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_DefaultMargin) = value;
		}
	}

	public unsafe FMargin PadMargin
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_PadMargin);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_PadMargin) = value;
		}
	}

	public unsafe FMargin DefFoldableSquareMargin
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_DefFoldableSquareMargin);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_DefFoldableSquareMargin) = value;
		}
	}

	public TMap<string, FMargin> CustomDeviceMargins
	{
		get
		{
			FastCheckIsValid();
			return _CustomDeviceMargins ?? (_CustomDeviceMargins = new TMap<string, FMargin>(NativePtr + __PropertyOffset_CustomDeviceMargins, this));
		}
		set
		{
			CustomDeviceMargins.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISafeZone()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISafeZone(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetWidthAndHeightRadio(float Left = 0f, float Right = 0f, float Top = 0f, float Bottom = 0f)
	{
		__SetWidthAndHeightRadio_FunctionParams* ptr = (__SetWidthAndHeightRadio_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetWidthAndHeightRadio_NativeFunctionPtr, ptr);
		ptr->Left = Left;
		ptr->Right = Right;
		ptr->Top = Top;
		ptr->Bottom = Bottom;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetWidthAndHeightRadio_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void ForceApplyScreenAdaptation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ForceApplyScreenAdaptation_NativeFunctionPtr, null);
	}

	static UUISafeZone()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISafeZone");
	}

	protected UUISafeZone(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
