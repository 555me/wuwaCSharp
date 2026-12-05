using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting_FollowTarget.SMovieCameraConfigItem_SequenceSetting_FollowTarget")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovieCameraConfigItem_SequenceSetting_FollowTarget : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting_FollowTarget.SMovieCameraConfigItem_SequenceSetting_FollowTarget";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsFollowTarget;

	internal static int __PropertyOffset_FollowType;

	internal static int __PropertyOffset_FollowSpeed;

	internal static int __PropertyOffset_PitchFollowSpeed;

	internal static int __PropertyOffset_AngleFollowSpeed;

	public unsafe bool IsFollowTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollowTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollowTarget) = value;
		}
	}

	public unsafe TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType> FollowType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovieCameraSequenceSettingFollowTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowType), value);
		}
	}

	public unsafe float FollowSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSpeed) = value;
		}
	}

	public unsafe float PitchFollowSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchFollowSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchFollowSpeed) = value;
		}
	}

	public unsafe float AngleFollowSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleFollowSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleFollowSpeed) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_SequenceSetting_FollowTarget.SMovieCameraConfigItem_SequenceSetting_FollowTarget", ref _ScriptStructPtr));
	}

	public SMovieCameraConfigItem_SequenceSetting_FollowTarget()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovieCameraConfigItem_SequenceSetting_FollowTarget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovieCameraConfigItem_SequenceSetting_FollowTarget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_SequenceSetting_FollowTarget(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_SequenceSetting_FollowTarget(Pointer, MemoryOwner);
	}
}
