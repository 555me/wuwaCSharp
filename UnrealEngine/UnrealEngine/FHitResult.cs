using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.HitResult")]
[UnrealStructLayout(148, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 148)]
public class FHitResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.HitResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bBlockingHit;

	internal static byte __PropertyMask_bBlockingHit;

	internal static int __PropertyOffset_bStartPenetrating;

	internal static byte __PropertyMask_bStartPenetrating;

	internal static int __PropertyOffset_FaceIndex;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_ImpactPoint;

	internal static int __PropertyOffset_Normal;

	internal static int __PropertyOffset_ImpactNormal;

	internal static int __PropertyOffset_TraceStart;

	internal static int __PropertyOffset_TraceEnd;

	internal static int __PropertyOffset_PenetrationDepth;

	internal static int __PropertyOffset_Item;

	internal static int __PropertyOffset_ElementIndex;

	internal static int __PropertyOffset_PhysMaterial;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_Component;

	internal static int __PropertyOffset_BoneName;

	internal static int __PropertyOffset_MyBoneName;

	public unsafe bool bBlockingHit
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBlockingHit) & __PropertyMask_bBlockingHit) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBlockingHit) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBlockingHit) & ~__PropertyMask_bBlockingHit) | (value ? __PropertyMask_bBlockingHit : 0));
		}
	}

	public unsafe bool bStartPenetrating
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStartPenetrating) & __PropertyMask_bStartPenetrating) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStartPenetrating) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStartPenetrating) & ~__PropertyMask_bStartPenetrating) | (value ? __PropertyMask_bStartPenetrating : 0));
		}
	}

	public unsafe int FaceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FaceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FaceIndex) = value;
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe float Distance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe FVector_NetQuantize Location
	{
		get
		{
			return *(FVector_NetQuantize*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector_NetQuantize*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FVector_NetQuantize ImpactPoint
	{
		get
		{
			return *(FVector_NetQuantize*)(NativePtr + __PropertyOffset_ImpactPoint);
		}
		set
		{
			*(FVector_NetQuantize*)(NativePtr + __PropertyOffset_ImpactPoint) = value;
		}
	}

	public unsafe FVector_NetQuantizeNormal Normal
	{
		get
		{
			return *(FVector_NetQuantizeNormal*)(NativePtr + __PropertyOffset_Normal);
		}
		set
		{
			*(FVector_NetQuantizeNormal*)(NativePtr + __PropertyOffset_Normal) = value;
		}
	}

	public unsafe FVector_NetQuantizeNormal ImpactNormal
	{
		get
		{
			return *(FVector_NetQuantizeNormal*)(NativePtr + __PropertyOffset_ImpactNormal);
		}
		set
		{
			*(FVector_NetQuantizeNormal*)(NativePtr + __PropertyOffset_ImpactNormal) = value;
		}
	}

	public unsafe FVector_NetQuantize TraceStart
	{
		get
		{
			return *(FVector_NetQuantize*)(NativePtr + __PropertyOffset_TraceStart);
		}
		set
		{
			*(FVector_NetQuantize*)(NativePtr + __PropertyOffset_TraceStart) = value;
		}
	}

	public unsafe FVector_NetQuantize TraceEnd
	{
		get
		{
			return *(FVector_NetQuantize*)(NativePtr + __PropertyOffset_TraceEnd);
		}
		set
		{
			*(FVector_NetQuantize*)(NativePtr + __PropertyOffset_TraceEnd) = value;
		}
	}

	public unsafe float PenetrationDepth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PenetrationDepth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PenetrationDepth) = value;
		}
	}

	public unsafe int Item
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Item);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Item) = value;
		}
	}

	public unsafe byte ElementIndex
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_ElementIndex);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_ElementIndex) = value;
		}
	}

	public unsafe TWeakObjectPtr<UPhysicalMaterial> PhysMaterial
	{
		get
		{
			return *(TWeakObjectPtr<UPhysicalMaterial>*)(NativePtr + __PropertyOffset_PhysMaterial);
		}
		set
		{
			*(TWeakObjectPtr<UPhysicalMaterial>*)(NativePtr + __PropertyOffset_PhysMaterial) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> Actor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_Actor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_Actor) = value;
		}
	}

	public unsafe TWeakObjectPtr<UPrimitiveComponent> Component
	{
		get
		{
			return *(TWeakObjectPtr<UPrimitiveComponent>*)(NativePtr + __PropertyOffset_Component);
		}
		set
		{
			*(TWeakObjectPtr<UPrimitiveComponent>*)(NativePtr + __PropertyOffset_Component) = value;
		}
	}

	public unsafe FName BoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BoneName) = value;
		}
	}

	public unsafe FName MyBoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_MyBoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_MyBoneName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.HitResult", ref _ScriptStructPtr);
	}

	public FHitResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FHitResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FHitResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FHitResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FHitResult(Pointer, MemoryOwner);
	}
}
