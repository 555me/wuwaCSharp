using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SBornTransform.SBornTransform")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBornTransform : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SBornTransform.SBornTransform";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_OffsetTargetType;

	internal static int __PropertyOffset_RotateType;

	internal static int __PropertyOffset_RotateCameraDistance;

	internal static int __PropertyOffset_RotateInvalidAxis;

	private TArray<TEnumAsByte<ECommonAxis>>? _RotateInvalidAxis;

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

	public unsafe TEnumAsByte<EOffsetTargetType> OffsetTargetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EOffsetTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetTargetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetTargetType), value);
		}
	}

	public unsafe TEnumAsByte<EBornRotateType> RotateType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBornRotateType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateType), value);
		}
	}

	public unsafe int RotateCameraDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateCameraDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateCameraDistance) = value;
		}
	}

	public TArray<TEnumAsByte<ECommonAxis>> RotateInvalidAxis
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RotateInvalidAxis ?? (_RotateInvalidAxis = new TArray<TEnumAsByte<ECommonAxis>>(((UnrealObject)this).NativePtr + __PropertyOffset_RotateInvalidAxis, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<ECommonAxis>>(RotateInvalidAxis, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SBornTransform.SBornTransform", ref _ScriptStructPtr));
	}

	public SBornTransform()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBornTransform(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBornTransform(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBornTransform(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBornTransform(Pointer, MemoryOwner);
	}
}
