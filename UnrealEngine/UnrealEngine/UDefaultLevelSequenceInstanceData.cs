using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.DefaultLevelSequenceInstanceData")]
[UnrealStructLayout(128, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UDefaultLevelSequenceInstanceData : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.DefaultLevelSequenceInstanceData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TransformOriginActor;

	internal static int __PropertyOffset_TransformOrigin;

	internal static int __PropertyOffset_ApplyWorldOrigin;

	public unsafe AActor? TransformOriginActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_TransformOriginActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TransformOriginActor), value);
		}
	}

	public unsafe FTransform TransformOrigin
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_TransformOrigin);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_TransformOrigin) = value;
		}
	}

	public unsafe bool ApplyWorldOrigin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ApplyWorldOrigin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ApplyWorldOrigin) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDefaultLevelSequenceInstanceData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDefaultLevelSequenceInstanceData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UDefaultLevelSequenceInstanceData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.DefaultLevelSequenceInstanceData");
	}

	protected UDefaultLevelSequenceInstanceData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
