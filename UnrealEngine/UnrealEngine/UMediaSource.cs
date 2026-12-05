using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MediaAssets.MediaSource")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class UMediaSource : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MediaAssets.MediaSource";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public bool Validate()
	{
		return __Validate_Internal(NativePtr);
	}

	public unsafe void SetMediaOptionString(in FName Key, string Value)
	{
		FString Value2 = FString.AllocTemp(Value);
		fixed (FName* ptr = &Key)
		{
			void* ptr2 = ptr;
			__SetMediaOptionString_Internal(NativePtr, in Key, in Value2);
			FString.NativeDestruct(&Value2);
		}
	}

	public unsafe void SetMediaOptionInt64(in FName Key, long Value)
	{
		fixed (FName* ptr = &Key)
		{
			void* ptr2 = ptr;
			__SetMediaOptionInt64_Internal(NativePtr, in Key, Value);
		}
	}

	public unsafe void SetMediaOptionFloat(in FName Key, float Value)
	{
		fixed (FName* ptr = &Key)
		{
			void* ptr2 = ptr;
			__SetMediaOptionFloat_Internal(NativePtr, in Key, Value);
		}
	}

	public unsafe void SetMediaOptionBool(in FName Key, bool Value)
	{
		fixed (FName* ptr = &Key)
		{
			void* ptr2 = ptr;
			__SetMediaOptionBool_Internal(NativePtr, in Key, Value);
		}
	}

	public unsafe string GetUrl()
	{
		return FString.ToStringAndDeleteNativePtr(__GetUrl_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Validate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaOptionString_Internal(nint @this, in FName Key, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaOptionInt64_Internal(nint @this, in FName Key, long Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaOptionFloat_Internal(nint @this, in FName Key, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaOptionBool_Internal(nint @this, in FName Key, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUrl_Internal(nint @this);

	static UMediaSource()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MediaAssets.MediaSource");
	}

	protected UMediaSource()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMediaSource(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
