#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkAudioType")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public abstract class UAkAudioType : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkAudioType";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAutoLoad;

	internal static int __PropertyOffset_UserData;

	private TArray<UObject>? _UserData;

	public unsafe bool bAutoLoad
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoLoad);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoLoad) = value;
		}
	}

	public TArray<UObject> UserData
	{
		get
		{
			FastCheckIsValid();
			return _UserData ?? (_UserData = new TArray<UObject>(NativePtr + __PropertyOffset_UserData, this));
		}
		set
		{
			UserData.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UnloadData(bool bAsync = false)
	{
		__UnloadData_Internal(NativePtr, bAsync);
	}

	public void LoadData()
	{
		__LoadData_Internal(NativePtr);
	}

	public int GetWwiseShortID()
	{
		return __GetWwiseShortID_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnloadData_Internal(nint @this, bool bAsync);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetWwiseShortID_Internal(nint @this);

	static UAkAudioType()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkAudioType");
	}

	protected UAkAudioType()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAkAudioType(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
