using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Fight.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAttachmentRule.SLockOnFollowShooterAttachmentRule")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SLockOnFollowShooterAttachmentRule : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAttachmentRule.SLockOnFollowShooterAttachmentRule";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Socket;

	internal static int __PropertyOffset_DetachLocationRule;

	internal static int __PropertyOffset_DetachRotationRule;

	internal static int __PropertyOffset_DetachScaleRule;

	internal static int __PropertyOffset_AttachStrategy;

	internal static int __PropertyOffset_AttachLocationRule;

	internal static int __PropertyOffset_AttachRotationRule;

	internal static int __PropertyOffset_AttachScaleRule;

	internal static int __PropertyOffset_AbsoluteLocation;

	internal static int __PropertyOffset_AbsoluteRotation;

	internal static int __PropertyOffset_AbsoluteScale;

	public unsafe FName Socket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Socket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Socket), value);
		}
	}

	public unsafe TEnumAsByte<BPEDetachmentRule> DetachLocationRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEDetachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachLocationRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachLocationRule), value);
		}
	}

	public unsafe TEnumAsByte<BPEDetachmentRule> DetachRotationRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEDetachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachRotationRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachRotationRule), value);
		}
	}

	public unsafe TEnumAsByte<BPEDetachmentRule> DetachScaleRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEDetachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachScaleRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetachScaleRule), value);
		}
	}

	public unsafe TEnumAsByte<BPEFollowShooterAttachStrategy> AttachStrategy
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEFollowShooterAttachStrategy>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachStrategy));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachStrategy), value);
		}
	}

	public unsafe TEnumAsByte<BPEAttachmentRule> AttachLocationRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEAttachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachLocationRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachLocationRule), value);
		}
	}

	public unsafe TEnumAsByte<BPEAttachmentRule> AttachRotationRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEAttachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachRotationRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachRotationRule), value);
		}
	}

	public unsafe TEnumAsByte<BPEAttachmentRule> AttachScaleRule
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPEAttachmentRule>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachScaleRule));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachScaleRule), value);
		}
	}

	public unsafe bool AbsoluteLocation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteLocation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteLocation) = value;
		}
	}

	public unsafe bool AbsoluteRotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteRotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteRotation) = value;
		}
	}

	public unsafe bool AbsoluteScale
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteScale);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AbsoluteScale) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooterAttachmentRule.SLockOnFollowShooterAttachmentRule", ref _ScriptStructPtr));
	}

	public SLockOnFollowShooterAttachmentRule()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SLockOnFollowShooterAttachmentRule(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SLockOnFollowShooterAttachmentRule(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooterAttachmentRule(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooterAttachmentRule(Pointer, MemoryOwner);
	}
}
