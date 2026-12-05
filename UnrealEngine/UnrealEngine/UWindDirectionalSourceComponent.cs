using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WindDirectionalSourceComponent")]
[UnrealStructLayout(608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 608)]
public class UWindDirectionalSourceComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.WindDirectionalSourceComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Strength;

	internal static int __PropertyOffset_Speed;

	internal static int __PropertyOffset_MinGustAmount;

	internal static int __PropertyOffset_MaxGustAmount;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_bPointWind;

	internal static byte __PropertyMask_bPointWind;

	public unsafe float Strength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Strength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Strength) = value;
		}
	}

	public unsafe float Speed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	public unsafe float MinGustAmount
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinGustAmount);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinGustAmount) = value;
		}
	}

	public unsafe float MaxGustAmount
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxGustAmount);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxGustAmount) = value;
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe bool bPointWind
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPointWind) & __PropertyMask_bPointWind) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPointWind) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPointWind) & ~__PropertyMask_bPointWind) | (value ? __PropertyMask_bPointWind : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWindDirectionalSourceComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWindDirectionalSourceComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateWindParam(float NewStrength, float NewSpeed, float NewMInGust, float NewMaxGust)
	{
		__UpdateWindParam_Internal(NativePtr, NewStrength, NewSpeed, NewMInGust, NewMaxGust);
	}

	public void SetWindType(EWindSourceType InNewType)
	{
		__SetWindType_Internal(NativePtr, InNewType);
	}

	public void SetStrength(float InNewStrength)
	{
		__SetStrength_Internal(NativePtr, InNewStrength);
	}

	public void SetSpeed(float InNewSpeed)
	{
		__SetSpeed_Internal(NativePtr, InNewSpeed);
	}

	public void SetRadius(float InNewRadius)
	{
		__SetRadius_Internal(NativePtr, InNewRadius);
	}

	public void SetMinimumGustAmount(float InNewMinGust)
	{
		__SetMinimumGustAmount_Internal(NativePtr, InNewMinGust);
	}

	public void SetMaximumGustAmount(float InNewMaxGust)
	{
		__SetMaximumGustAmount_Internal(NativePtr, InNewMaxGust);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateWindParam_Internal(nint @this, float NewStrength, float NewSpeed, float NewMInGust, float NewMaxGust);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWindType_Internal(nint @this, EWindSourceType InNewType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStrength_Internal(nint @this, float InNewStrength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpeed_Internal(nint @this, float InNewSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRadius_Internal(nint @this, float InNewRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinimumGustAmount_Internal(nint @this, float InNewMinGust);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaximumGustAmount_Internal(nint @this, float InNewMaxGust);

	static UWindDirectionalSourceComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WindDirectionalSourceComponent");
	}

	protected UWindDirectionalSourceComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
