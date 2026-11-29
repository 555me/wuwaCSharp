using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CurveBase")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public abstract class UCurveBase : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CurveBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public unsafe void GetValueRange(ref float MinValue, ref float MaxValue)
	{
		fixed (float* ptr = &MinValue)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &MaxValue)
			{
				void* ptr4 = ptr3;
				__GetValueRange_Internal(NativePtr, ref MinValue, ref MaxValue);
			}
		}
	}

	public unsafe void GetTimeRange(ref float MinTime, ref float MaxTime)
	{
		fixed (float* ptr = &MinTime)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &MaxTime)
			{
				void* ptr4 = ptr3;
				__GetTimeRange_Internal(NativePtr, ref MinTime, ref MaxTime);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetValueRange_Internal(nint @this, ref float MinValue, ref float MaxValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTimeRange_Internal(nint @this, ref float MinTime, ref float MaxTime);

	static UCurveBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CurveBase");
	}

	protected UCurveBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UCurveBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
