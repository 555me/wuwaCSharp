#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Entity")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UKSC_DA_Entity : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Entity";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RuntimeClass;

	internal static int __PropertyOffset_EntityClass;

	internal static int __PropertyOffset_Default_Faction;

	internal static int __PropertyOffset_Default_IgnoreFactions;

	private TArray<EKSC_Faction>? _Default_IgnoreFactions;

	internal static int __PropertyOffset_SceneComp;

	internal static int __PropertyOffset_RemoveDelay;

	internal static int __PropertyOffset_AppearDelay;

	internal static int __PropertyOffset_AppearWarningFX;

	internal static int __PropertyOffset_AppearWarningFX_Offset;

	internal static int __PropertyOffset_EnableHeadUI;

	internal static int __PropertyOffset_HeadUiType;

	internal static int __PropertyOffset_HeadUiOffset;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_EnemyUIType;

	internal static int __PropertyOffset_EntityTypeName;

	internal static int __PropertyOffset_EntityType;

	internal static int __PropertyOffset_SocketTransform;

	private TMap<FName, FTransform>? _SocketTransform;

	public unsafe TSubclassOf<AKSC_Entity> RuntimeClass
	{
		get
		{
			return *(TSubclassOf<AKSC_Entity>*)(NativePtr + __PropertyOffset_RuntimeClass);
		}
		set
		{
			*(TSubclassOf<AKSC_Entity>*)(NativePtr + __PropertyOffset_RuntimeClass) = value;
		}
	}

	public unsafe TSubclassOf<AActor> EntityClass
	{
		get
		{
			return *(TSubclassOf<AActor>*)(NativePtr + __PropertyOffset_EntityClass);
		}
		set
		{
			*(TSubclassOf<AActor>*)(NativePtr + __PropertyOffset_EntityClass) = value;
		}
	}

	public unsafe EKSC_Faction Default_Faction
	{
		get
		{
			return *(EKSC_Faction*)(NativePtr + __PropertyOffset_Default_Faction);
		}
		set
		{
			*(EKSC_Faction*)(NativePtr + __PropertyOffset_Default_Faction) = value;
		}
	}

	public TArray<EKSC_Faction> Default_IgnoreFactions
	{
		get
		{
			FastCheckIsValid();
			return _Default_IgnoreFactions ?? (_Default_IgnoreFactions = new TArray<EKSC_Faction>(NativePtr + __PropertyOffset_Default_IgnoreFactions, this));
		}
		set
		{
			Default_IgnoreFactions.CopyAssign(value);
		}
	}

	public unsafe UKSC_DA_SceneComp? SceneComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_SceneComp>((void**)(NativePtr + __PropertyOffset_SceneComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SceneComp), value);
		}
	}

	public unsafe float RemoveDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RemoveDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RemoveDelay) = value;
		}
	}

	public unsafe float AppearDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AppearDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AppearDelay) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> AppearWarningFX
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(NativePtr + __PropertyOffset_AppearWarningFX, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_AppearWarningFX, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe FTransformDouble AppearWarningFX_Offset
	{
		get
		{
			return *(FTransformDouble*)(NativePtr + __PropertyOffset_AppearWarningFX_Offset);
		}
		set
		{
			*(FTransformDouble*)(NativePtr + __PropertyOffset_AppearWarningFX_Offset) = value;
		}
	}

	public unsafe bool EnableHeadUI
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableHeadUI);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableHeadUI) = value;
		}
	}

	public unsafe EKSC_HeadUiType HeadUiType
	{
		get
		{
			return *(EKSC_HeadUiType*)(NativePtr + __PropertyOffset_HeadUiType);
		}
		set
		{
			*(EKSC_HeadUiType*)(NativePtr + __PropertyOffset_HeadUiType) = value;
		}
	}

	public unsafe FVector HeadUiOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HeadUiOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HeadUiOffset) = value;
		}
	}

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
		}
	}

	public unsafe int EnemyUIType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EnemyUIType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EnemyUIType) = value;
		}
	}

	public unsafe FName EntityTypeName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EntityTypeName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EntityTypeName) = value;
		}
	}

	public unsafe EKSC_EntityType EntityType
	{
		get
		{
			return *(EKSC_EntityType*)(NativePtr + __PropertyOffset_EntityType);
		}
		set
		{
			*(EKSC_EntityType*)(NativePtr + __PropertyOffset_EntityType) = value;
		}
	}

	public TMap<FName, FTransform> SocketTransform
	{
		get
		{
			FastCheckIsValid();
			return _SocketTransform ?? (_SocketTransform = new TMap<FName, FTransform>(NativePtr + __PropertyOffset_SocketTransform, this));
		}
		set
		{
			SocketTransform.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Entity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Entity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Entity()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Entity");
	}

	protected UKSC_DA_Entity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
