using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextureRenderTarget")]
[UnrealStructLayout(4144, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4144)]
public abstract class UTextureRenderTarget : UTexture, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TextureRenderTarget";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetGamma;

	public unsafe float TargetGamma
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TargetGamma);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TargetGamma) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UTextureRenderTarget()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TextureRenderTarget");
	}

	protected UTextureRenderTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UTextureRenderTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
