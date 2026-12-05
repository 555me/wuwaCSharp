using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroRecordCharacter")]
[UnrealStructLayout(1144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1144)]
public class AKuroRecordCharacter : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroRecordCharacter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MainScene;

	internal static int __PropertyOffset_SubMesh0;

	internal static int __PropertyOffset_SubMesh1;

	internal static int __PropertyOffset_SubMesh2;

	internal static int __PropertyOffset_SubMesh3;

	internal static int __PropertyOffset_SubMesh4;

	internal static int __PropertyOffset_SubMesh5;

	internal static int __PropertyOffset_SubMesh6;

	internal static int __PropertyOffset_SubMesh7;

	internal static int __PropertyOffset_SubMesh8;

	internal static int __PropertyOffset_SubMesh9;

	internal static int __PropertyOffset_SubMesh10;

	internal static int __PropertyOffset_SubMesh11;

	public unsafe USceneComponent? MainScene
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_MainScene));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MainScene), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh0), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh1), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh2), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh3), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh4
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh4));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh4), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh5
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh5));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh5), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh6
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh6));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh6), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh7
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh7));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh7), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh8
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh8));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh8), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh9
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh9));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh9), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh10
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh10));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh10), value);
		}
	}

	public unsafe USkeletalMeshComponent? SubMesh11
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SubMesh11));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubMesh11), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroRecordCharacter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroRecordCharacter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AKuroRecordCharacter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroRecordCharacter");
	}

	protected AKuroRecordCharacter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
