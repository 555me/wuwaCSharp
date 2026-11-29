#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.KuroBaseVehicle")]
[UnrealStructLayout(2080, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2080)]
public class AKuroBaseVehicle : ABaseCharacter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __K2_UpdateVehicleCustomMovement_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __K2_OnVehicleMovementModeChanged_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EKuroVehicleMovementMode> PrevMovementMode;

		[FieldOffset(1)]
		public TEnumAsByte<EKuroVehicleMovementMode> NewMovementMode;

		[FieldOffset(2)]
		public byte PrevCustomMode;

		[FieldOffset(3)]
		public byte NewCustomMode;
	}

	public new const string __ObjectPath = "/Script/KuroVehicle.KuroBaseVehicle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VehicleMovementComponent;

	internal static int __PropertyOffset_VehicleMovementModeChangedDelegate;

	private FKuroVehicleMovementModeChangedSignature? _VehicleMovementModeChangedDelegate;

	internal static int __PropertyOffset_OnVehicleMovementUpdated;

	private FKuroVehicleMovementUpdatedSignature? _OnVehicleMovementUpdated;

	public unsafe UKuroVehicleMovementComponent? VehicleMovementComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroVehicleMovementComponent>((void**)(NativePtr + __PropertyOffset_VehicleMovementComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_VehicleMovementComponent), value);
		}
	}

	public FKuroVehicleMovementModeChangedSignature VehicleMovementModeChangedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _VehicleMovementModeChangedDelegate ?? (_VehicleMovementModeChangedDelegate = new FKuroVehicleMovementModeChangedSignature(NativePtr + __PropertyOffset_VehicleMovementModeChangedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_VehicleMovementModeChangedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FKuroVehicleMovementUpdatedSignature OnVehicleMovementUpdated
	{
		get
		{
			FastCheckIsValid();
			return _OnVehicleMovementUpdated ?? (_OnVehicleMovementUpdated = new FKuroVehicleMovementUpdatedSignature(NativePtr + __PropertyOffset_OnVehicleMovementUpdated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnVehicleMovementUpdated, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroBaseVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroBaseVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void K2_UpdateVehicleCustomMovement(float DeltaTime)
	{
		__K2_UpdateVehicleCustomMovement_Internal(NativePtr, DeltaTime);
	}

	public virtual void K2_OnVehicleMovementModeChanged(EKuroVehicleMovementMode PrevMovementMode, EKuroVehicleMovementMode NewMovementMode, byte PrevCustomMode, byte NewCustomMode)
	{
		__K2_OnVehicleMovementModeChanged_Internal(NativePtr, PrevMovementMode, NewMovementMode, PrevCustomMode, NewCustomMode);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_UpdateVehicleCustomMovement_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnVehicleMovementModeChanged_Internal(nint @this, TEnumAsByte<EKuroVehicleMovementMode> PrevMovementMode, TEnumAsByte<EKuroVehicleMovementMode> NewMovementMode, byte PrevCustomMode, byte NewCustomMode);

	static AKuroBaseVehicle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVehicle.KuroBaseVehicle");
	}

	protected AKuroBaseVehicle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
