using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;

[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraFightPhotographSettings.SUiCameraFightPhotographSettings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SUiCameraFightPhotographSettings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraFightPhotographSettings.SUiCameraFightPhotographSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Description;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Fov;

	public unsafe string Description
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Description));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Description), value);
		}
	}

	public unsafe FVectorDouble Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Location), value);
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotation), value);
		}
	}

	public unsafe int Fov
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiCameraAnimation/Struct/SUiCameraFightPhotographSettings.SUiCameraFightPhotographSettings", ref _ScriptStructPtr));
	}

	public SUiCameraFightPhotographSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SUiCameraFightPhotographSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SUiCameraFightPhotographSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraFightPhotographSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SUiCameraFightPhotographSettings(Pointer, MemoryOwner);
	}
}
