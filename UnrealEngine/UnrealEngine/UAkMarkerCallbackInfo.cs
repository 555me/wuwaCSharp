using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMarkerCallbackInfo")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UAkMarkerCallbackInfo : UAkEventCallbackInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkMarkerCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Identifier;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_Label;

	public unsafe int Identifier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Identifier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Identifier) = value;
		}
	}

	public unsafe int Position
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public unsafe string Label
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Label));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Label), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkMarkerCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkMarkerCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkMarkerCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkMarkerCallbackInfo");
	}

	protected UAkMarkerCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
