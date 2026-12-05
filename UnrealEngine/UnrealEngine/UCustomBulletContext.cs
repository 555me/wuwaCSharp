using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.CustomBulletContext")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UCustomBulletContext : UObject, IUnrealUObject, IUnrealObject, IBulletContext, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IBulletContext;

	public new const string __ObjectPath = "/Script/KuroBullet.CustomBulletContext";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OwnerActor;

	internal static int __PropertyOffset_TargetActor;

	internal static int __PropertyOffset_TargetSocket;

	internal static int __PropertyOffset_TargetLocation;

	internal static int __PropertyOffset_BulletDataTable;

	internal static int __PropertyOffset_Camp;

	internal static int __PropertyOffset_OwnerEntityId;

	public unsafe AActor? OwnerActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_OwnerActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwnerActor), value);
		}
	}

	public unsafe AActor? TargetActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_TargetActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetActor), value);
		}
	}

	public unsafe FName TargetSocket
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_TargetSocket);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_TargetSocket) = value;
		}
	}

	public unsafe FVectorDouble TargetLocation
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_TargetLocation);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_TargetLocation) = value;
		}
	}

	public unsafe UDataTable? BulletDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_BulletDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BulletDataTable), value);
		}
	}

	public unsafe int Camp
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Camp);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Camp) = value;
		}
	}

	public unsafe int OwnerEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OwnerEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OwnerEntityId) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IBulletContext.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletContext;
	}

	public UCustomBulletContext()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCustomBulletContext(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UCustomBulletContext()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.CustomBulletContext");
	}

	protected UCustomBulletContext(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
