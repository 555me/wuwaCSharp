using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillBehaviorBatchBullet.SSkillBehaviorBatchBullet")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillBehaviorBatchBullet : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillBehaviorBatchBullet.SSkillBehaviorBatchBullet";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	private TArray<string>? _Id;

	internal static int __PropertyOffset_Number;

	internal static int __PropertyOffset_Interval;

	internal static int __PropertyOffset_StopOnSkillEnd;

	internal static int __PropertyOffset_ContinueWithTag;

	internal static int __PropertyOffset_StartMoving;

	public TArray<string> Id
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Id ?? (_Id = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_Id, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(Id, value);
		}
	}

	public unsafe int Number
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Number);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Number) = value;
		}
	}

	public unsafe float Interval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval) = value;
		}
	}

	public unsafe bool StopOnSkillEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopOnSkillEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopOnSkillEnd) = value;
		}
	}

	public unsafe FGameplayTag ContinueWithTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ContinueWithTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ContinueWithTag), value);
		}
	}

	public unsafe TEnumAsByte<EBatchBulletMoveStartMode> StartMoving
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBatchBulletMoveStartMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartMoving));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartMoving), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillBehaviorBatchBullet.SSkillBehaviorBatchBullet", ref _ScriptStructPtr));
	}

	public SSkillBehaviorBatchBullet()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillBehaviorBatchBullet(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillBehaviorBatchBullet(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorBatchBullet(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorBatchBullet(Pointer, MemoryOwner);
	}
}
