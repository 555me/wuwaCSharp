#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroEnviInteractionData")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 240)]
public class FKuroEnviInteractionData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroInteractionEffect.KuroEnviInteractionData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bInWater;

	internal static int __PropertyOffset_bTraceWater;

	internal static int __PropertyOffset_HitWaterLocation;

	internal static int __PropertyOffset_HitWaterNormal;

	internal static int __PropertyOffset_HitPhysicMaterial;

	internal static int __PropertyOffset_HitPhysicMaterialArray;

	private TArray<string>? _HitPhysicMaterialArray;

	internal static int __PropertyOffset_HitTagArray;

	private TArray<string>? _HitTagArray;

	internal static int __PropertyOffset_CapsuleToBlock;

	internal static int __PropertyOffset_CapsuleToWater;

	internal static int __PropertyOffset_WaterDepth;

	internal static int __PropertyOffset_WaterType;

	internal static int __PropertyOffset_bHideOnBush;

	internal static int __PropertyOffset_bHitAudioShrub;

	internal static int __PropertyOffset_AudioShrubFirstMaterialName;

	internal static int __PropertyOffset_AudioShrubStaticMeshComp;

	internal static int __PropertyOffset_TriggerHitPoint;

	internal static int __PropertyOffset_HitBushLUTIndex;

	internal static int __PropertyOffset_HitBushActor;

	internal static int __PropertyOffset_BushIEParam;

	private FKuroBushIEParameter? _BushIEParam;

	internal static int __PropertyOffset_OverlapTriggerMesh;

	internal static int __PropertyOffset_OverlapTriggerParam0;

	internal static int __PropertyOffset_bTouchBlackWave;

	internal static int __PropertyOffset_HitWaterLocationWithOffset;

	public unsafe bool bInWater
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInWater);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInWater) = value;
		}
	}

	public unsafe bool bTraceWater
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTraceWater);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTraceWater) = value;
		}
	}

	public unsafe FVector HitWaterLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HitWaterLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HitWaterLocation) = value;
		}
	}

	public unsafe FVector HitWaterNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HitWaterNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HitWaterNormal) = value;
		}
	}

	public unsafe UPhysicalMaterial? HitPhysicMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_HitPhysicMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HitPhysicMaterial), value);
		}
	}

	public TArray<string> HitPhysicMaterialArray
	{
		get
		{
			FastCheckIsValid();
			return _HitPhysicMaterialArray ?? (_HitPhysicMaterialArray = new TArray<string>(NativePtr + __PropertyOffset_HitPhysicMaterialArray, MemoryOwner ?? this));
		}
		set
		{
			HitPhysicMaterialArray.CopyAssign(value);
		}
	}

	public TArray<string> HitTagArray
	{
		get
		{
			FastCheckIsValid();
			return _HitTagArray ?? (_HitTagArray = new TArray<string>(NativePtr + __PropertyOffset_HitTagArray, MemoryOwner ?? this));
		}
		set
		{
			HitTagArray.CopyAssign(value);
		}
	}

	public unsafe float CapsuleToBlock
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CapsuleToBlock);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CapsuleToBlock) = value;
		}
	}

	public unsafe float CapsuleToWater
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CapsuleToWater);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CapsuleToWater) = value;
		}
	}

	public unsafe float WaterDepth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WaterDepth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WaterDepth) = value;
		}
	}

	public unsafe int WaterType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WaterType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WaterType) = value;
		}
	}

	public unsafe bool bHideOnBush
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHideOnBush);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHideOnBush) = value;
		}
	}

	public unsafe bool bHitAudioShrub
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHitAudioShrub);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHitAudioShrub) = value;
		}
	}

	public unsafe FName AudioShrubFirstMaterialName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AudioShrubFirstMaterialName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AudioShrubFirstMaterialName) = value;
		}
	}

	public unsafe UStaticMeshComponent? AudioShrubStaticMeshComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(NativePtr + __PropertyOffset_AudioShrubStaticMeshComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AudioShrubStaticMeshComp), value);
		}
	}

	public unsafe FVector TriggerHitPoint
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_TriggerHitPoint);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_TriggerHitPoint) = value;
		}
	}

	public unsafe float HitBushLUTIndex
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HitBushLUTIndex);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HitBushLUTIndex) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> HitBushActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_HitBushActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_HitBushActor) = value;
		}
	}

	public FKuroBushIEParameter BushIEParam
	{
		get
		{
			FastCheckIsValid();
			return _BushIEParam ?? (_BushIEParam = new FKuroBushIEParameter(NativePtr + __PropertyOffset_BushIEParam, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBushIEParameter.StaticStruct(), NativePtr + __PropertyOffset_BushIEParam, value.NativePtr);
		}
	}

	public unsafe bool OverlapTriggerMesh
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_OverlapTriggerMesh);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_OverlapTriggerMesh) = value;
		}
	}

	public unsafe FVector OverlapTriggerParam0
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_OverlapTriggerParam0);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_OverlapTriggerParam0) = value;
		}
	}

	public unsafe bool bTouchBlackWave
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTouchBlackWave);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTouchBlackWave) = value;
		}
	}

	public unsafe FVector HitWaterLocationWithOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HitWaterLocationWithOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HitWaterLocationWithOffset) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInteractionEffect.KuroEnviInteractionData", ref _ScriptStructPtr);
	}

	public FKuroEnviInteractionData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEnviInteractionData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEnviInteractionData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEnviInteractionData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEnviInteractionData(Pointer, MemoryOwner);
	}
}
