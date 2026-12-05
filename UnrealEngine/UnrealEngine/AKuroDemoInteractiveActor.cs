using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroDemoInteractiveActor")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class AKuroDemoInteractiveActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroDemoInteractiveActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroDemoInteractiveActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroDemoInteractiveActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool SetStringPropertyValue(FName PropertyName, string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		bool result = __SetStringPropertyValue_Internal(NativePtr, PropertyName, in Value2);
		FString.NativeDestruct(&Value2);
		return result;
	}

	public bool SetIntPropertyValue(FName PropertyName, int Value)
	{
		return __SetIntPropertyValue_Internal(NativePtr, PropertyName, Value);
	}

	public bool SetFloatPropertyValue(FName PropertyName, float Value)
	{
		return __SetFloatPropertyValue_Internal(NativePtr, PropertyName, Value);
	}

	public bool SetBoolPropertyValue(FName PropertyName, bool Value)
	{
		return __SetBoolPropertyValue_Internal(NativePtr, PropertyName, Value);
	}

	public unsafe bool GetStringPropertyValue(FName PropertyName, ref string OutValue)
	{
		FString OutValue2 = FString.AllocTemp(OutValue);
		bool result = __GetStringPropertyValue_Internal(NativePtr, PropertyName, ref OutValue2);
		OutValue = FString.ToString(in OutValue2);
		FString.NativeDestruct(&OutValue2);
		return result;
	}

	public unsafe bool GetPropertyOffsetFromContainer(FName PropertyName, ref int OutOffset)
	{
		fixed (int* ptr = &OutOffset)
		{
			void* ptr2 = ptr;
			return __GetPropertyOffsetFromContainer_Internal(NativePtr, PropertyName, ref OutOffset);
		}
	}

	public unsafe bool GetIntPropertyValue(FName PropertyName, ref int OutValue)
	{
		fixed (int* ptr = &OutValue)
		{
			void* ptr2 = ptr;
			return __GetIntPropertyValue_Internal(NativePtr, PropertyName, ref OutValue);
		}
	}

	public unsafe bool GetFloatPropertyValue(FName PropertyName, ref float OutValue)
	{
		fixed (float* ptr = &OutValue)
		{
			void* ptr2 = ptr;
			return __GetFloatPropertyValue_Internal(NativePtr, PropertyName, ref OutValue);
		}
	}

	public unsafe bool GetBoolPropertyValue(FName PropertyName, ref bool OutValue)
	{
		fixed (bool* ptr = &OutValue)
		{
			void* ptr2 = ptr;
			return __GetBoolPropertyValue_Internal(NativePtr, PropertyName, ref OutValue);
		}
	}

	public bool ExecuteSingleDelegateProperty(FName PropertyName)
	{
		return __ExecuteSingleDelegateProperty_Internal(NativePtr, PropertyName);
	}

	public bool CallFunction(FName FunctionName)
	{
		return __CallFunction_Internal(NativePtr, FunctionName);
	}

	public bool BroadcastMulticastDelegateProperty(FName PropertyName)
	{
		return __BroadcastMulticastDelegateProperty_Internal(NativePtr, PropertyName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetStringPropertyValue_Internal(nint @this, FName PropertyName, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetIntPropertyValue_Internal(nint @this, FName PropertyName, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetFloatPropertyValue_Internal(nint @this, FName PropertyName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoolPropertyValue_Internal(nint @this, FName PropertyName, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetStringPropertyValue_Internal(nint @this, FName PropertyName, ref FString OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPropertyOffsetFromContainer_Internal(nint @this, FName PropertyName, ref int OutOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIntPropertyValue_Internal(nint @this, FName PropertyName, ref int OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFloatPropertyValue_Internal(nint @this, FName PropertyName, ref float OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBoolPropertyValue_Internal(nint @this, FName PropertyName, ref bool OutValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ExecuteSingleDelegateProperty_Internal(nint @this, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CallFunction_Internal(nint @this, FName FunctionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BroadcastMulticastDelegateProperty_Internal(nint @this, FName PropertyName);

	static AKuroDemoInteractiveActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroDemoInteractiveActor");
	}

	protected AKuroDemoInteractiveActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
