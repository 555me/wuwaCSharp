using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimationAsset")]
[UnrealStructLayout(248, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 248)]
public abstract class UAnimationAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimationAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Skeleton;

	public unsafe USkeleton? Skeleton
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeleton>((void**)(NativePtr + __PropertyOffset_Skeleton));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Skeleton), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UAnimationAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimationAsset");
	}

	protected UAnimationAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAnimationAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
