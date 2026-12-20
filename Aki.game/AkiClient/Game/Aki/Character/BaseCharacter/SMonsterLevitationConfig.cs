using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMonsterLevitationConfig.SMonsterLevitationConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMonsterLevitationConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMonsterLevitationConfig.SMonsterLevitationConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PitchPivotBoneName;

	internal static int __PropertyOffset_PitchAdditiveBlendSpaceIndex;

	internal static int __PropertyOffset_PitchLimitMin;

	internal static int __PropertyOffset_PitchLimitMax;

	internal static int __PropertyOffset_PitchCorrectionSpeed;

	public unsafe FName PitchPivotBoneName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchPivotBoneName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchPivotBoneName), value);
		}
	}

	public unsafe int PitchAdditiveBlendSpaceIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchAdditiveBlendSpaceIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchAdditiveBlendSpaceIndex) = value;
		}
	}

	public unsafe float PitchLimitMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchLimitMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchLimitMin) = value;
		}
	}

	public unsafe float PitchLimitMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchLimitMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchLimitMax) = value;
		}
	}

	public unsafe float PitchCorrectionSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionSpeed) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMonsterLevitationConfig.SMonsterLevitationConfig", ref _ScriptStructPtr));
	}

	public SMonsterLevitationConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMonsterLevitationConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMonsterLevitationConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMonsterLevitationConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMonsterLevitationConfig(Pointer, MemoryOwner);
	}
}
