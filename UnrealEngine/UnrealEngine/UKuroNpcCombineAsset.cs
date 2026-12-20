using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNpcCombineAsset")]
[UnrealStructLayout(264, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 264)]
public class UKuroNpcCombineAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNpcCombineAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bOverrideSkin;

	internal static int __PropertyOffset_SkinColor;

	internal static int __PropertyOffset_SkinSubsurfaceColor;

	public unsafe bool bOverrideSkin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideSkin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideSkin) = value;
		}
	}

	public unsafe FLinearColor SkinColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_SkinColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_SkinColor) = value;
		}
	}

	public unsafe FLinearColor SkinSubsurfaceColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_SkinSubsurfaceColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_SkinSubsurfaceColor) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNpcCombineAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNpcCombineAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroNpcCombineAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNpcCombineAsset");
	}

	protected UKuroNpcCombineAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
