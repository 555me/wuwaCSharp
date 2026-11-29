using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SFollowMoveInfo.SFollowMoveInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFollowMoveInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SFollowMoveInfo.SFollowMoveInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FollowTargetType;

	internal static int __PropertyOffset_EntityIdBlackboardKey;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_MaxMoveSpeed;

	internal static int __PropertyOffset_KeepDistanceMin;

	internal static int __PropertyOffset_DistanceMin;

	internal static int __PropertyOffset_DistanceMaxSpeed;

	internal static int __PropertyOffset_DistanceMax;

	internal static int __PropertyOffset_DistanceForceMove;

	public unsafe TEnumAsByte<EFollowTargetType> FollowTargetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFollowTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTargetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTargetType), value);
		}
	}

	public unsafe string EntityIdBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityIdBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityIdBlackboardKey), value);
		}
	}

	public unsafe FVector Offset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset), value);
		}
	}

	public unsafe int MaxMoveSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxMoveSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxMoveSpeed) = value;
		}
	}

	public unsafe bool KeepDistanceMin
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepDistanceMin);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepDistanceMin) = value;
		}
	}

	public unsafe int DistanceMin
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMin);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMin) = value;
		}
	}

	public unsafe int DistanceMaxSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMaxSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMaxSpeed) = value;
		}
	}

	public unsafe int DistanceMax
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMax);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceMax) = value;
		}
	}

	public unsafe int DistanceForceMove
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceForceMove);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceForceMove) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SFollowMoveInfo.SFollowMoveInfo", ref _ScriptStructPtr));
	}

	public SFollowMoveInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFollowMoveInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFollowMoveInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFollowMoveInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFollowMoveInfo(Pointer, MemoryOwner);
	}
}
