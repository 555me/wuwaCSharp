#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Buff")]
[UnrealStructLayout(432, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 432)]
public class UKSC_DA_Buff : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Buff";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_RefreshTagWhenBuffRefresh;

	internal static int __PropertyOffset_InstantNeedUpdate;

	internal static int __PropertyOffset_BuffTags;

	private FGameplayTagContainer? _BuffTags;

	internal static int __PropertyOffset_BuffAddBuffs;

	private TArray<UKSC_DA_Buff>? _BuffAddBuffs;

	internal static int __PropertyOffset_RemoveChildBuffWhenEnd;

	internal static int __PropertyOffset_BuffFX;

	internal static int __PropertyOffset_BuffFX_Offset;

	internal static int __PropertyOffset_Socket;

	internal static int __PropertyOffset_BuffFX_AttackLocation;

	internal static int __PropertyOffset_BuffFX_AttackRotation;

	internal static int __PropertyOffset_BuffFX_AttackScale;

	internal static int __PropertyOffset_BuffFX_DetachOnEnd;

	internal static int __PropertyOffset_MobileInvisible;

	internal static int __PropertyOffset_BuffFX_Add;

	internal static int __PropertyOffset_BuffFX_Offset_Add;

	internal static int __PropertyOffset_Socket_Add;

	internal static int __PropertyOffset_BuffFX_AttackLocation_Add;

	internal static int __PropertyOffset_BuffFX_AttackRotation_Add;

	internal static int __PropertyOffset_BuffFX_AttackScale_Add;

	internal static int __PropertyOffset_BuffFX_Remove;

	internal static int __PropertyOffset_BuffFX_Offset_Remove;

	internal static int __PropertyOffset_Socket_Remove;

	internal static int __PropertyOffset_BuffFX_AttackLocation_Remove;

	internal static int __PropertyOffset_BuffFX_AttackRotation_Remove;

	internal static int __PropertyOffset_BuffFX_AttackScale_Remove;

	internal static int __PropertyOffset_Material;

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool RefreshTagWhenBuffRefresh
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RefreshTagWhenBuffRefresh);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RefreshTagWhenBuffRefresh) = value;
		}
	}

	public unsafe bool InstantNeedUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_InstantNeedUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_InstantNeedUpdate) = value;
		}
	}

	public FGameplayTagContainer BuffTags
	{
		get
		{
			FastCheckIsValid();
			return _BuffTags ?? (_BuffTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_BuffTags, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_BuffTags, value.NativePtr);
		}
	}

	public TArray<UKSC_DA_Buff> BuffAddBuffs
	{
		get
		{
			FastCheckIsValid();
			return _BuffAddBuffs ?? (_BuffAddBuffs = new TArray<UKSC_DA_Buff>(NativePtr + __PropertyOffset_BuffAddBuffs, this));
		}
		set
		{
			BuffAddBuffs.CopyAssign(value);
		}
	}

	public unsafe bool RemoveChildBuffWhenEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_RemoveChildBuffWhenEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_RemoveChildBuffWhenEnd) = value;
		}
	}

	public unsafe UEffectModelBase? BuffFX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_BuffFX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BuffFX), value);
		}
	}

	public unsafe FTransform BuffFX_Offset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset) = value;
		}
	}

	public unsafe FName Socket
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Socket);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Socket) = value;
		}
	}

	public unsafe bool BuffFX_AttackLocation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation) = value;
		}
	}

	public unsafe bool BuffFX_AttackRotation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation) = value;
		}
	}

	public unsafe bool BuffFX_AttackScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale) = value;
		}
	}

	public unsafe bool BuffFX_DetachOnEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_DetachOnEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_DetachOnEnd) = value;
		}
	}

	public unsafe bool MobileInvisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_MobileInvisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_MobileInvisible) = value;
		}
	}

	public unsafe UEffectModelBase? BuffFX_Add
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_BuffFX_Add));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BuffFX_Add), value);
		}
	}

	public unsafe FTransform BuffFX_Offset_Add
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset_Add);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset_Add) = value;
		}
	}

	public unsafe FName Socket_Add
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Socket_Add);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Socket_Add) = value;
		}
	}

	public unsafe bool BuffFX_AttackLocation_Add
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation_Add);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation_Add) = value;
		}
	}

	public unsafe bool BuffFX_AttackRotation_Add
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation_Add);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation_Add) = value;
		}
	}

	public unsafe bool BuffFX_AttackScale_Add
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale_Add);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale_Add) = value;
		}
	}

	public unsafe UEffectModelBase? BuffFX_Remove
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_BuffFX_Remove));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BuffFX_Remove), value);
		}
	}

	public unsafe FTransform BuffFX_Offset_Remove
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset_Remove);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_BuffFX_Offset_Remove) = value;
		}
	}

	public unsafe FName Socket_Remove
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Socket_Remove);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Socket_Remove) = value;
		}
	}

	public unsafe bool BuffFX_AttackLocation_Remove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation_Remove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackLocation_Remove) = value;
		}
	}

	public unsafe bool BuffFX_AttackRotation_Remove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation_Remove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackRotation_Remove) = value;
		}
	}

	public unsafe bool BuffFX_AttackScale_Remove
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale_Remove);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_BuffFX_AttackScale_Remove) = value;
		}
	}

	public unsafe UKuroMaterialControllerDataAsset? Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerDataAsset>((void**)(NativePtr + __PropertyOffset_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Material), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Buff()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Buff(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Buff()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Buff");
	}

	protected UKSC_DA_Buff(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
