using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_SettingsAdditional.SCameraModifier_SettingsAdditional")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraModifier_SettingsAdditional : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_SettingsAdditional.SCameraModifier_SettingsAdditional";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_IsUseArmLengthFloatCurve;

	internal static int __PropertyOffset_ArmLengthFloatCurve;

	private SFloatCurve? _ArmLengthFloatCurve;

	internal static int __PropertyOffset_IsUseArmRotationFloatCurve;

	internal static int __PropertyOffset_ArmRotationFloatCurve;

	private SFloatCurve? _ArmRotationFloatCurve;

	internal static int __PropertyOffset_IsUseFovFloatCurve;

	internal static int __PropertyOffset_FovFloatCurve;

	private SFloatCurve? _FovFloatCurve;

	internal static int __PropertyOffset_IsModifiedCameraLens;

	internal static int __PropertyOffset_IsUseLensFloatCurve;

	internal static int __PropertyOffset_LensFloatCurve;

	private SFloatCurve? _LensFloatCurve;

	internal static int __PropertyOffset_CameraLens;

	internal static int __PropertyOffset_IsUseCameraOffsetFloatCurve;

	internal static int __PropertyOffset_CameraOffsetFloatCurve;

	private SFloatCurve? _CameraOffsetFloatCurve;

	internal static int __PropertyOffset_IsModifiedArmOffset;

	internal static int __PropertyOffset_ArmOffset;

	internal static int __PropertyOffset_IsUseArmOffsetFloatCurve;

	internal static int __PropertyOffset_ArmOffsetFloatCurve;

	private SFloatCurve? _ArmOffsetFloatCurve;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe bool IsUseArmLengthFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmLengthFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmLengthFloatCurve) = value;
		}
	}

	public SFloatCurve ArmLengthFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ArmLengthFloatCurve ?? (_ArmLengthFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool IsUseArmRotationFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmRotationFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmRotationFloatCurve) = value;
		}
	}

	public SFloatCurve ArmRotationFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ArmRotationFloatCurve ?? (_ArmRotationFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ArmRotationFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool IsUseFovFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseFovFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseFovFloatCurve) = value;
		}
	}

	public SFloatCurve FovFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FovFloatCurve ?? (_FovFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_FovFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FovFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool IsModifiedCameraLens
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraLens);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedCameraLens) = value;
		}
	}

	public unsafe bool IsUseLensFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseLensFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseLensFloatCurve) = value;
		}
	}

	public SFloatCurve LensFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LensFloatCurve ?? (_LensFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_LensFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LensFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe SCameraModifier_Lens CameraLens
	{
		get
		{
			return Unsafe.Read<SCameraModifier_Lens>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLens));
		}
		set
		{
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLens), value);
		}
	}

	public unsafe bool IsUseCameraOffsetFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseCameraOffsetFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseCameraOffsetFloatCurve) = value;
		}
	}

	public SFloatCurve CameraOffsetFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraOffsetFloatCurve ?? (_CameraOffsetFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool IsModifiedArmOffset
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmOffset);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsModifiedArmOffset) = value;
		}
	}

	public unsafe FVector ArmOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffset), value);
		}
	}

	public unsafe bool IsUseArmOffsetFloatCurve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmOffsetFloatCurve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsUseArmOffsetFloatCurve) = value;
		}
	}

	public SFloatCurve ArmOffsetFloatCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ArmOffsetFloatCurve ?? (_ArmOffsetFloatCurve = new SFloatCurve(((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetFloatCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ArmOffsetFloatCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_SettingsAdditional.SCameraModifier_SettingsAdditional", ref _ScriptStructPtr));
	}

	public SCameraModifier_SettingsAdditional()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraModifier_SettingsAdditional(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraModifier_SettingsAdditional(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_SettingsAdditional(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_SettingsAdditional(Pointer, MemoryOwner);
	}
}
