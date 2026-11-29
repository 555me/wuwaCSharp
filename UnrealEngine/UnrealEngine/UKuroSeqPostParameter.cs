using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSeqPostParameter")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroSeqPostParameter : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSeqPostParameter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CharacterBloomIntensity;

	internal static int __PropertyOffset_CharacterBloomThreshold;

	internal static int __PropertyOffset_EnableSeqBloom;

	public unsafe float CharacterBloomIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterBloomIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterBloomIntensity) = value;
		}
	}

	public unsafe float CharacterBloomThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CharacterBloomThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CharacterBloomThreshold) = value;
		}
	}

	public unsafe bool EnableSeqBloom
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableSeqBloom);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableSeqBloom) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSeqPostParameter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSeqPostParameter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroSeqPostParameter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSeqPostParameter");
	}

	protected UKuroSeqPostParameter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
