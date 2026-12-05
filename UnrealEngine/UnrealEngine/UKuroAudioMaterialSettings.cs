#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudioMaterial.KuroAudioMaterialSettings")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UKuroAudioMaterialSettings : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudioMaterial.KuroAudioMaterialSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FootstepAudioTextureMap;

	private TMap<TEnumAsByte<EPhysicalSurface>, FName>? _FootstepAudioTextureMap;

	public TMap<TEnumAsByte<EPhysicalSurface>, FName> FootstepAudioTextureMap
	{
		get
		{
			FastCheckIsValid();
			return _FootstepAudioTextureMap ?? (_FootstepAudioTextureMap = new TMap<TEnumAsByte<EPhysicalSurface>, FName>(NativePtr + __PropertyOffset_FootstepAudioTextureMap, this));
		}
		set
		{
			FootstepAudioTextureMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioMaterialSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioMaterialSettings(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FName GetFootstepTextureName(EPhysicalSurface SurfaceType);

	static UKuroAudioMaterialSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudioMaterial.KuroAudioMaterialSettings");
	}

	protected UKuroAudioMaterialSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
