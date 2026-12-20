using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.AkiJitTraceSettings")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UAkiJitTraceSettings : UDeveloperSettings, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Sharphereal.AkiJitTraceSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEnableAutoTrace;

	internal static int __PropertyOffset_Index;

	internal static int __PropertyOffset_DeltaTime;

	internal static int __PropertyOffset_FlushTimeInterval;

	internal static int __PropertyOffset_UploadURL;

	internal static int __PropertyOffset_AppId;

	public unsafe bool bEnableAutoTrace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAutoTrace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAutoTrace) = value;
		}
	}

	public unsafe int Index
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Index);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Index) = value;
		}
	}

	public unsafe int DeltaTime
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DeltaTime);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DeltaTime) = value;
		}
	}

	public unsafe int FlushTimeInterval
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FlushTimeInterval);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FlushTimeInterval) = value;
		}
	}

	public unsafe string UploadURL
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_UploadURL));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_UploadURL), value);
		}
	}

	public unsafe string AppId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AppId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AppId), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkiJitTraceSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkiJitTraceSettings(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkiJitTraceSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.AkiJitTraceSettings");
	}

	protected UAkiJitTraceSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
