using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIEffectTextAnimation_RangeSelector")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class UUIEffectTextAnimation_RangeSelector : UUIEffectTextAnimation_Selector, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIEffectTextAnimation_RangeSelector";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_range;

	internal static int __PropertyOffset_flipDirection;

	internal static int __PropertyOffset_start;

	internal static int __PropertyOffset_end;

	internal static int __PropertyOffset_lineByLine;

	public unsafe float range
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_range);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_range) = value;
		}
	}

	public unsafe bool flipDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_flipDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_flipDirection) = value;
		}
	}

	public unsafe float start
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_start);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_start) = value;
		}
	}

	public unsafe float end
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_end);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_end) = value;
		}
	}

	public unsafe bool lineByLine
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_lineByLine);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_lineByLine) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIEffectTextAnimation_RangeSelector()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIEffectTextAnimation_RangeSelector(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetStart(float value)
	{
		__SetStart_Internal(NativePtr, value);
	}

	public void SetRange(float value)
	{
		__SetRange_Internal(NativePtr, value);
	}

	public void SetFlipDirection(bool value)
	{
		__SetFlipDirection_Internal(NativePtr, value);
	}

	public void SetEnd(float value)
	{
		__SetEnd_Internal(NativePtr, value);
	}

	public float GetStart()
	{
		return __GetStart_Internal(NativePtr);
	}

	public float GetRange()
	{
		return __GetRange_Internal(NativePtr);
	}

	public bool GetFlipDirection()
	{
		return __GetFlipDirection_Internal(NativePtr);
	}

	public float GetEnd()
	{
		return __GetEnd_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStart_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRange_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFlipDirection_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnd_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFlipDirection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetEnd_Internal(nint @this);

	static UUIEffectTextAnimation_RangeSelector()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIEffectTextAnimation_RangeSelector");
	}

	protected UUIEffectTextAnimation_RangeSelector(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
