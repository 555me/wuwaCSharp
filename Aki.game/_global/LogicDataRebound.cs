using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataRebound.LogicDataRebound_C")]
public class LogicDataRebound : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataRebound.LogicDataRebound_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BulletRowName;

	private TArray<string>? _BulletRowName;

	private static int __PropertyOffset_EffectRebound;

	private TSoftObjectPtr<UEffectModelBase>? _EffectRebound;

	private static int __PropertyOffset_PositionOffset;

	private static int __PropertyOffset_RotationOffset;

	private static int __PropertyOffset_ScreenShake;

	private TSoftClassPtr<UCameraShakeBase>? _ScreenShake;

	private static int __PropertyOffset_CameraModified;

	private SCounterAttackCamera? _CameraModified;

	private static int __PropertyOffset_ReboundBitMask;

	private static int __PropertyOffset_DestroyOtherBullet;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> BulletRowName
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletRowName ?? (_BulletRowName = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletRowName, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(BulletRowName, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> EffectRebound
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectRebound ?? (_EffectRebound = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectRebound, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_EffectRebound, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector PositionOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator RotationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftClassPtr<UCameraShakeBase> ScreenShake
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ScreenShake ?? (_ScreenShake = new TSoftClassPtr<UCameraShakeBase>(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenShake, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_ScreenShake, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCounterAttackCamera CameraModified
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraModified ?? (_CameraModified = new SCounterAttackCamera(((UnrealObject)this).NativePtr + __PropertyOffset_CameraModified, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackCamera.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraModified, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ReboundBitMask
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReboundBitMask);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReboundBitMask) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DestroyOtherBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOtherBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyOtherBullet) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataRebound.LogicDataRebound_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataRebound()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataRebound(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataRebound(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
