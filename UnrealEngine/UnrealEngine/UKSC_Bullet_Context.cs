using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Bullet_Context")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKSC_Bullet_Context : UObject, IUnrealUObject, IUnrealObject, IBulletContext, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IBulletContext;

	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Bullet_Context";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Owner;

	internal static int __PropertyOffset_SkillTarget;

	internal static int __PropertyOffset_SkillTargetEntityId;

	internal static int __PropertyOffset_SkillTargetLocation;

	internal static int __PropertyOffset_OwnerBulletDataTable;

	public unsafe TWeakObjectPtr<AKSC_Entity> Owner
	{
		get
		{
			return *(TWeakObjectPtr<AKSC_Entity>*)(NativePtr + __PropertyOffset_Owner);
		}
		set
		{
			*(TWeakObjectPtr<AKSC_Entity>*)(NativePtr + __PropertyOffset_Owner) = value;
		}
	}

	public unsafe TWeakObjectPtr<AKSC_Entity> SkillTarget
	{
		get
		{
			return *(TWeakObjectPtr<AKSC_Entity>*)(NativePtr + __PropertyOffset_SkillTarget);
		}
		set
		{
			*(TWeakObjectPtr<AKSC_Entity>*)(NativePtr + __PropertyOffset_SkillTarget) = value;
		}
	}

	public unsafe int SkillTargetEntityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SkillTargetEntityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SkillTargetEntityId) = value;
		}
	}

	public unsafe FVectorDouble SkillTargetLocation
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_SkillTargetLocation);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_SkillTargetLocation) = value;
		}
	}

	public unsafe UDataTable? OwnerBulletDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_OwnerBulletDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwnerBulletDataTable), value);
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

	public UKSC_Bullet_Context()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Bullet_Context(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_Bullet_Context()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Bullet_Context");
	}

	protected UKSC_Bullet_Context(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
