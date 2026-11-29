using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_FightSubCameraSetting.SMovieCameraConfigItem_FightSubCameraSetting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovieCameraConfigItem_FightSubCameraSetting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_FightSubCameraSetting.SMovieCameraConfigItem_FightSubCameraSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FightSubCameraTag;

	internal static int __PropertyOffset_TimeLength;

	public unsafe FGameplayTag FightSubCameraTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightSubCameraTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightSubCameraTag), value);
		}
	}

	public unsafe float TimeLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeLength) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/MovieCamera/SMovieCameraConfigItem_FightSubCameraSetting.SMovieCameraConfigItem_FightSubCameraSetting", ref _ScriptStructPtr));
	}

	public SMovieCameraConfigItem_FightSubCameraSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovieCameraConfigItem_FightSubCameraSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovieCameraConfigItem_FightSubCameraSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_FightSubCameraSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovieCameraConfigItem_FightSubCameraSetting(Pointer, MemoryOwner);
	}
}
