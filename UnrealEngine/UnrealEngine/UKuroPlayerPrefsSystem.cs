using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroPlayerPrefsSystem")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroPlayerPrefsSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroPlayerPrefsSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPlayerPrefsSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPlayerPrefsSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetString(string Key, string Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		__SetString_Internal(NativePtr, in Key2, in Value2);
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&Value2);
	}

	public unsafe void SetInt(string Key, int Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		__SetInt_Internal(NativePtr, in Key2, Value);
		FString.NativeDestruct(&Key2);
	}

	public unsafe void SetFloat(string Key, float Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		__SetFloat_Internal(NativePtr, in Key2, Value);
		FString.NativeDestruct(&Key2);
	}

	public void Save()
	{
		__Save_Internal(NativePtr);
	}

	public unsafe bool HasKey(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasKey_Internal(NativePtr, in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe string GetString(string Key, string DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString DefaultValue2 = FString.AllocTemp(DefaultValue);
		string result = FString.ToStringAndDeleteNativePtr(__GetString_Internal(NativePtr, in Key2, in DefaultValue2));
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&DefaultValue2);
		return result;
	}

	public unsafe int GetInt(string Key, int DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		int result = __GetInt_Internal(NativePtr, in Key2, DefaultValue);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe float GetFloat(string Key, float DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		float result = __GetFloat_Internal(NativePtr, in Key2, DefaultValue);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe void DeleteKey(string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		__DeleteKey_Internal(NativePtr, in Key2);
		FString.NativeDestruct(&Key2);
	}

	public void DeleteAll()
	{
		__DeleteAll_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetString_Internal(nint @this, in FString Key, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInt_Internal(nint @this, in FString Key, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloat_Internal(nint @this, in FString Key, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Save_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasKey_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetString_Internal(nint @this, in FString Key, in FString DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetInt_Internal(nint @this, in FString Key, int DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloat_Internal(nint @this, in FString Key, float DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteKey_Internal(nint @this, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteAll_Internal(nint @this);

	static UKuroPlayerPrefsSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroPlayerPrefsSystem");
	}

	protected UKuroPlayerPrefsSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
