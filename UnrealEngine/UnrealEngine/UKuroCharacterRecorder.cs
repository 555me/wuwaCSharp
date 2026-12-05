using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroCharacterRecorder")]
[UnrealStructLayout(496, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UKuroCharacterRecorder : UKuroTrackRecorder, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroCharacterRecorder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseClone;

	internal static int __PropertyOffset_bRecordSkeletalMeshAnimSeq;

	internal static int __PropertyOffset_bComponentPossessable;

	internal static int __PropertyOffset_bActorPossessable;

	internal static int __PropertyOffset_BaseBlueprint;

	public unsafe bool bUseClone
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseClone);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseClone) = value;
		}
	}

	public unsafe bool bRecordSkeletalMeshAnimSeq
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRecordSkeletalMeshAnimSeq);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRecordSkeletalMeshAnimSeq) = value;
		}
	}

	public unsafe bool bComponentPossessable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bComponentPossessable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bComponentPossessable) = value;
		}
	}

	public unsafe bool bActorPossessable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bActorPossessable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bActorPossessable) = value;
		}
	}

	public unsafe UObject? BaseBlueprint
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_BaseBlueprint));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BaseBlueprint), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCharacterRecorder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharacterRecorder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroCharacterRecorder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroCharacterRecorder");
	}

	protected UKuroCharacterRecorder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
