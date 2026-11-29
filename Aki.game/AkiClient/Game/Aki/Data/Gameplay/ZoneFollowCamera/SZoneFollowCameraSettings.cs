using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.ZoneFollowCamera;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/ZoneFollowCamera/SZoneFollowCameraSettings.SZoneFollowCameraSettings")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SZoneFollowCameraSettings : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/ZoneFollowCamera/SZoneFollowCameraSettings.SZoneFollowCameraSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LerpSpeed;

	internal static int __PropertyOffset_CameraFov;

	internal static int __PropertyOffset_ZoneConfigs;

	private TArray<SZoneFollowCameraZoneSetting>? _ZoneConfigs;

	internal static int __PropertyOffset_DefaultCameraOffset;

	internal static int __PropertyOffset_DefaultCameraRotation;

	public unsafe float LerpSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpSpeed) = value;
		}
	}

	public unsafe float CameraFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFov) = value;
		}
	}

	public TArray<SZoneFollowCameraZoneSetting> ZoneConfigs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ZoneConfigs ?? (_ZoneConfigs = new TArray<SZoneFollowCameraZoneSetting>(((UnrealObject)this).NativePtr + __PropertyOffset_ZoneConfigs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SZoneFollowCameraZoneSetting>(ZoneConfigs, value);
		}
	}

	public unsafe FVector DefaultCameraOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCameraOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCameraOffset), value);
		}
	}

	public unsafe FRotator DefaultCameraRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCameraRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCameraRotation), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/ZoneFollowCamera/SZoneFollowCameraSettings.SZoneFollowCameraSettings", ref _ScriptStructPtr));
	}

	public SZoneFollowCameraSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SZoneFollowCameraSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SZoneFollowCameraSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SZoneFollowCameraSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SZoneFollowCameraSettings(Pointer, MemoryOwner);
	}
}
