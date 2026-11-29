using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAmbientSoundActor")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class AKuroAmbientSoundActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAmbientSoundActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AmbientSoundComponent;

	public unsafe UKuroAmbientSoundComponent? AmbientSoundComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroAmbientSoundComponent>((void**)(NativePtr + __PropertyOffset_AmbientSoundComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AmbientSoundComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroAmbientSoundActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroAmbientSoundActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AKuroAmbientSoundActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAmbientSoundActor");
	}

	protected AKuroAmbientSoundActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
