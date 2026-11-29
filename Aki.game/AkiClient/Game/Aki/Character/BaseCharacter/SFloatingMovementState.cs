using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SFloatingMovementState.SFloatingMovementState")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFloatingMovementState : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SFloatingMovementState.SFloatingMovementState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Mode;

	internal static int __PropertyOffset_MovementTagList;

	private FGameplayTagContainer? _MovementTagList;

	internal static int __PropertyOffset_BannedMovementTagList;

	private FGameplayTagContainer? _BannedMovementTagList;

	internal static int __PropertyOffset_MoveTagList;

	private FGameplayTagContainer? _MoveTagList;

	internal static int __PropertyOffset_StandTagList;

	private FGameplayTagContainer? _StandTagList;

	public unsafe TEnumAsByte<EFloatingMovementType> Mode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EFloatingMovementType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mode), value);
		}
	}

	public FGameplayTagContainer MovementTagList
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _MovementTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_MovementTagList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_MovementTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MovementTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer BannedMovementTagList
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _BannedMovementTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_BannedMovementTagList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_BannedMovementTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BannedMovementTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer MoveTagList
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _MoveTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_MoveTagList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_MoveTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MoveTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer StandTagList
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _StandTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_StandTagList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_StandTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_StandTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SFloatingMovementState.SFloatingMovementState", ref _ScriptStructPtr));
	}

	public SFloatingMovementState()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFloatingMovementState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFloatingMovementState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatingMovementState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatingMovementState(Pointer, MemoryOwner);
	}
}
