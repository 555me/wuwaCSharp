using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionPointMatrix.SBatchBulletPositionPointMatrix")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBatchBulletPositionPointMatrix : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SBatchBulletPositionPointMatrix.SBatchBulletPositionPointMatrix";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PositionOffset;

	private TArray<FVector>? _PositionOffset;

	internal static int __PropertyOffset_CenterKey;

	internal static int __PropertyOffset_RotatorKey;

	internal static int __PropertyOffset_PositionOffsetScale;

	internal static int __PropertyOffset_RotatorOffset;

	internal static int __PropertyOffset_BeginRotator;

	public TArray<FVector> PositionOffset
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PositionOffset ?? (_PositionOffset = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(PositionOffset, value);
		}
	}

	public unsafe string CenterKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterKey), value);
		}
	}

	public unsafe string RotatorKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorKey), value);
		}
	}

	public unsafe float PositionOffsetScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffsetScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffsetScale) = value;
		}
	}

	public unsafe FRotator RotatorOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorOffset), value);
		}
	}

	public unsafe TEnumAsByte<EBatchBulletBeginRotator> BeginRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBatchBulletBeginRotator>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginRotator), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionPointMatrix.SBatchBulletPositionPointMatrix", ref _ScriptStructPtr));
	}

	public SBatchBulletPositionPointMatrix()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBatchBulletPositionPointMatrix(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBatchBulletPositionPointMatrix(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionPointMatrix(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionPointMatrix(Pointer, MemoryOwner);
	}
}
