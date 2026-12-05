using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVariable.KuroVariableFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroVariableFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroVariable.KuroVariableFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroVariableFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroVariableFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool SetStringValue(string Key, string Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		bool result = __SetStringValue_Internal(in Key2, in Value2);
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&Value2);
		return result;
	}

	public unsafe static bool SetObject(string Key, UObject? Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __SetObject_Internal(in Key2, Value?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool SetIntValue(string Key, int Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __SetIntValue_Internal(in Key2, Value);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool SetFloatValue(string Key, float Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __SetFloatValue_Internal(in Key2, Value);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool SetBoolValue(string Key, bool Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __SetBoolValue_Internal(in Key2, Value);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool RemoveStringValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __RemoveStringValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool RemoveObject(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __RemoveObject_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool RemoveIntValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __RemoveIntValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool RemoveFloatValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __RemoveFloatValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool RemoveBoolValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __RemoveBoolValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool HasStringValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasStringValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool HasObject(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasObject_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool HasIntValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasIntValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool HasFloatValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasFloatValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool HasBoolValue(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasBoolValue_Internal(in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static bool GetStringValue(string Key, ref string Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		bool result = __GetStringValue_Internal(in Key2, ref Value2);
		FString.NativeDestruct(&Key2);
		Value = FString.ToString(in Value2);
		FString.NativeDestruct(&Value2);
		return result;
	}

	public unsafe static bool GetObject(string Key, ref UObject? Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		nint Value2 = Value?.NativePtr ?? IntPtr.Zero;
		bool result = __GetObject_Internal(in Key2, ref Value2);
		FString.NativeDestruct(&Key2);
		Value = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(Value2);
		return result;
	}

	public unsafe static bool GetIntValue(string Key, ref int Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		fixed (int* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetIntValue_Internal(in Key2, ref Value);
			FString.NativeDestruct(&Key2);
			return result;
		}
	}

	public unsafe static bool GetFloatValue(string Key, ref float Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		fixed (float* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetFloatValue_Internal(in Key2, ref Value);
			FString.NativeDestruct(&Key2);
			return result;
		}
	}

	public unsafe static bool GetBoolValue(string Key, ref bool Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		fixed (bool* ptr = &Value)
		{
			void* ptr2 = ptr;
			bool result = __GetBoolValue_Internal(in Key2, ref Value);
			FString.NativeDestruct(&Key2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetStringValue_Internal(in FString Key, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetObject_Internal(in FString Key, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetIntValue_Internal(in FString Key, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetFloatValue_Internal(in FString Key, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoolValue_Internal(in FString Key, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveStringValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveObject_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveIntValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveFloatValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveBoolValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasStringValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasObject_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasIntValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasFloatValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasBoolValue_Internal(in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetStringValue_Internal(in FString Key, ref FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetObject_Internal(in FString Key, ref nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIntValue_Internal(in FString Key, ref int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFloatValue_Internal(in FString Key, ref float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetBoolValue_Internal(in FString Key, ref bool Value);

	static UKuroVariableFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVariable.KuroVariableFunctionLibrary");
	}

	protected UKuroVariableFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
