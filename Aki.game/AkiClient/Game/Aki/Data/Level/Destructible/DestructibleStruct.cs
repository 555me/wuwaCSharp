using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.Destructible;

[UnrealObjectPath("/Game/Aki/Data/Level/Destructible/DestructibleStruct.DestructibleStruct")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class DestructibleStruct : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Destructible/DestructibleStruct.DestructibleStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_备注;

	internal static int __PropertyOffset_DestructibleAsset;

	internal static int __PropertyOffset_DestructibleDestructionAsset;

	internal static int __PropertyOffset_IsRelativePosition;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_ModelTransform;

	internal static int __PropertyOffset_TraceSpeed;

	internal static int __PropertyOffset_TrackMethod;

	internal static int __PropertyOffset_TrackPredictionFactor;

	internal static int __PropertyOffset_StopTrackTargetDistance;

	internal static int __PropertyOffset_LocalRotationAxis;

	internal static int __PropertyOffset_AngularImpulseRadians;

	internal static int __PropertyOffset_HitBuff;

	internal static int __PropertyOffset_RevertMaximumHP;

	public unsafe string 备注
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_备注));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_备注), value);
		}
	}

	public TSoftObjectPtr<UKuroDestructibleAsset> DestructibleAsset
	{
		get
		{
			return new TSoftObjectPtr<UKuroDestructibleAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_DestructibleAsset, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DestructibleAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UKuroDestructibleDestructionAsset> DestructibleDestructionAsset
	{
		get
		{
			return new TSoftObjectPtr<UKuroDestructibleDestructionAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_DestructibleDestructionAsset, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DestructibleDestructionAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool IsRelativePosition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRelativePosition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRelativePosition) = value;
		}
	}

	public unsafe FVectorDouble Position
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position), value);
		}
	}

	public unsafe FTransform ModelTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelTransform), value);
		}
	}

	public unsafe float TraceSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TraceSpeed) = value;
		}
	}

	public unsafe ETrackMethod TrackMethod
	{
		get
		{
			return (ETrackMethod)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackMethod));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackMethod) = (sbyte)(int)value;
		}
	}

	public unsafe float TrackPredictionFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackPredictionFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrackPredictionFactor) = value;
		}
	}

	public unsafe float StopTrackTargetDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopTrackTargetDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopTrackTargetDistance) = value;
		}
	}

	public unsafe FVector LocalRotationAxis
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalRotationAxis));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalRotationAxis), value);
		}
	}

	public unsafe float AngularImpulseRadians
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngularImpulseRadians);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngularImpulseRadians) = value;
		}
	}

	public unsafe int HitBuff
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitBuff);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitBuff) = value;
		}
	}

	public unsafe int RevertMaximumHP
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertMaximumHP);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RevertMaximumHP) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/Destructible/DestructibleStruct.DestructibleStruct", ref _ScriptStructPtr));
	}

	public DestructibleStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public DestructibleStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public DestructibleStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new DestructibleStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new DestructibleStruct(Pointer, MemoryOwner);
	}
}
